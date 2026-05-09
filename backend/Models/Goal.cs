namespace SavingsJar.Models;

public record Goal(Guid Id, string Name, decimal TargetAmount, decimal CurrentAmount, DateTime CreatedAt);
public record CreateGoalRequest(string Name, decimal TargetAmount);
public record UpdateGoalRequest(decimal CurrentAmount);
public record GoalSummary(int TotalGoals, decimal TotalSaved, decimal TotalTarget);