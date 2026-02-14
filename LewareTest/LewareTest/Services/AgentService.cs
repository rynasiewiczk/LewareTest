namespace LewareTest.Services;

using Azure.AI.OpenAI;
using Data;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using OpenAI;
using ChatMessage = Microsoft.Extensions.AI.ChatMessage;

public class AgentService
{
    private const int CriticIterations = 3;
    private const string CriticApprovalKey = "approved";

    private readonly ILogger<AgentService> _logger;
    private readonly AIAgent _chatAgent;
    private readonly AIAgent _chatCriticAgent;

    public AgentService(IConfiguration configuration, ILogger<AgentService> logger, ProjectDbContext dbContext)
    {
        _logger = logger;
        var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT environment variable is required");
        var key = Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY") ?? throw new InvalidOperationException("AZURE_OPENAI_API_KEY environment variable is required");
        var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT") ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT environment variable is required");

        _chatAgent = new AzureOpenAIClient(
                new Uri(endpoint),
                new System.ClientModel.ApiKeyCredential(key))
            .GetChatClient(deploymentName)
            .AsAIAgent(
                instructions:
                "You are an assistant in *PetWorld* - an online market with products for house pets. \" " +
                "You can help customers find the right product, and you provide answers to questions related to pets and products in the store. +" +
                "Products available for purchase are listed in Products set in the DB. ",
                tools:[AIFunctionFactory.Create(new SqlTools(dbContext).GetAllProducts)]
            );

            _chatCriticAgent = new AzureOpenAIClient(
                    new Uri(endpoint),
                    new System.ClientModel.ApiKeyCredential(key))
                .GetChatClient(deploymentName)
                .AsAIAgent(
                    instructions:
                    "Your job is to evaluate responses provided by the chat agent having to requests sent by the user." +
                    "The chat agent provides aid for finding and explaining pet products, your job is to verify if the answer contains useful information." +
                    "When agent is asked about a product, it should provide information about the product or tell that product was not recognized." +
                    "When a product appears in an answer you have to validate if it's matches an existing product from a database." +
                    "Your evaluation can be one of these two options:" +
                    $"1. 'true' when you approve the answer - the text should be '{CriticApprovalKey}';" +
                    "2. 'false' with feedback message when you DO NOT approve the answer - the text should provide a feedback message explaining why the answer is not correct.",
                    tools:[AIFunctionFactory.Create(new SqlTools(dbContext).GetAllProducts)]
                );
    }

    public async Task<AgentsResponse> SendRequestAsync(string message)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            AgentResponse chatResponse = null!;
            AgentResponse criticResponse = null!;

            for (int i = 0; i < CriticIterations; i++)
            {
                chatResponse = await _chatAgent.RunAsync(message, cancellationToken: cts.Token);
                criticResponse = await _chatCriticAgent.RunAsync(chatResponse.Text, cancellationToken: cts.Token);
                if (IsCriticAnswerApproval(criticResponse))
                {
                    var agentsResponse = new AgentsResponse(chatResponse, criticResponse, i);
                    return agentsResponse;
                }
            }

            return new AgentsResponse(chatResponse, criticResponse, CriticIterations);
        }
        catch (Exception e)
        {
            _logger.LogError(e, message);
            var chatFailResponse = new AgentResponse(new ChatMessage(new ChatRole("agent"), e.Message));
            var failResponses = new AgentsResponse(chatFailResponse, chatFailResponse, CriticIterations);
            return failResponses;
        }
    }

    private bool IsCriticAnswerApproval(AgentResponse response) => response.Text.Contains(CriticApprovalKey, StringComparison.InvariantCultureIgnoreCase);
}