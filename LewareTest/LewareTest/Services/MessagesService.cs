namespace LewareTest.Services;

using Components.Data;
using Data;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;

public class MessagesService(ProjectDbContext _dbContext, AgentService _agentService, ILogger<MessagesService> _logger)
{
    public const string UserSource = "User";
    public const string AgentSource = "Agent";

    public async Task SendAgentRequestAsync(string userText)
    {
        _logger.LogInformation("SendAgentRequestAsync called with text: {Text}", userText);

        var userMessage = new Message
        {
            Text = userText,
            Source = UserSource,
            CreatedAt = DateTime.UtcNow,
        };

        _logger.LogInformation("About to call AgentService.SendRequestAsync");
        var agentsResponse = await _agentService.SendRequestAsync(userText);
        _logger.LogInformation("AgentService.SendRequestAsync completed");

        var agentText = agentsResponse.ChatResponse.Text;
        if (agentText.Length > Message.MaxTextLength)
        {
            agentText = $"{agentText[..(Message.MaxTextLength - 3)]}...";
        }

        var agentMessage = new Message
        {
            Text = agentText,
            Source = AgentSource,
            CreatedAt = DateTime.UtcNow,
        };

        var criticReview = new CriticReview
        {
            Feedback = agentsResponse.CriticResponse.Text,
            Iteration = agentsResponse.CriticIterations,
            Message = agentMessage,
        };

        agentMessage.CriticReview = criticReview;

        _dbContext.Add(userMessage);
        _dbContext.Add(agentMessage);
        _dbContext.Add(criticReview);

        await _dbContext.SaveChangesAsync();
    }

    public async IAsyncEnumerable<Message> GetAllMessagesAsync()
    {
        await foreach (var message in _dbContext.Messages
                           .OrderByDescending(c => c.CreatedAt)
                           .Include(m => m.CriticReview)
                           .AsAsyncEnumerable())
        {
            yield return message;
        }
    }
}