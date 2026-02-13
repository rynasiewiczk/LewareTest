namespace LewareTest.Data;

using Microsoft.Agents.AI;

public class AgentsResponse(AgentResponse chatResponse, AgentResponse criticResponse, int criticIterations)
{
    public AgentResponse ChatResponse { get; } = chatResponse;
    public AgentResponse CriticResponse{ get; } = criticResponse;
    public int CriticIterations { get; } = criticIterations;
}