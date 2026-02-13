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
        var endpoint = configuration["AzureOpenAI:Endpoint"];
        var key = configuration["AzureOpenAI:ApiKey"];
        var deploymentName = configuration["AzureOpenAI:DeploymentName"];

        _logger.LogInformation("Azure OpenAI Configuration - Endpoint: {Endpoint}, DeploymentName: {DeploymentName}, HasApiKey: {HasKey}",
            endpoint, deploymentName, !string.IsNullOrEmpty(key));

        if (string.IsNullOrEmpty(endpoint))
            throw new ArgumentNullException(nameof(endpoint), "AzureOpenAI:Endpoint is not configured");
        if (string.IsNullOrEmpty(key))
            throw new ArgumentNullException(nameof(key), "AzureOpenAI:ApiKey is not configured");
        if (string.IsNullOrEmpty(deploymentName))
            throw new ArgumentNullException(nameof(deploymentName), "AzureOpenAI:DeploymentName is not configured");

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
        _logger.LogInformation("SendRequestAsync called with message: {Message}", message);
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            AgentResponse chatResponse = null!;
            AgentResponse criticResponse = null!;

            for (int i = 0; i < CriticIterations; i++)
            {
                _logger.LogInformation("Chat iteration {Iteration} - sending request to chat agent", i);
                chatResponse = await _chatAgent.RunAsync(message, cancellationToken: cts.Token);
                _logger.LogInformation("Chat agent response: {Response}", chatResponse.Text);

                criticResponse = await _chatCriticAgent.RunAsync(chatResponse.Text, cancellationToken: cts.Token);
                _logger.LogInformation("Critic agent response: {Response}", criticResponse.Text);

                if (IsCriticAnswerApproval(criticResponse))
                {
                    _logger.LogInformation("Critic approved response on iteration {Iteration}", i);
                    var agentsResponse = new AgentsResponse(chatResponse, criticResponse, i);
                    return agentsResponse;
                }
            }

            _logger.LogWarning("Critic did not approve response after {Iterations} iterations", CriticIterations);
            return new AgentsResponse(chatResponse, criticResponse, CriticIterations);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in SendRequestAsync for message: {Message}", message);
            var chatFailResponse = new AgentResponse(new ChatMessage(new ChatRole("agent"), e.Message));
            var failResponses = new AgentsResponse(chatFailResponse, chatFailResponse, CriticIterations);
            return failResponses;
        }
    }

    private bool IsCriticAnswerApproval(AgentResponse response) => response.Text.Contains(CriticApprovalKey, StringComparison.InvariantCultureIgnoreCase);
}