using SavingsJar.Models;
using System.Collections.Concurrent;

namespace SavingsJar.Stores;

public class GoalStore
{
    private readonly ConcurrentDictionary<Guid, Goal> _goals = new();

    public GoalStore()
    {
        var id1 = Guid.NewGuid();
        _goals[id1] = new Goal(id1, "New Laptop", 1500m, 450m, DateTime.UtcNow);
        var id2 = Guid.NewGuid();
        _goals[id2] = new Goal(id2, "Emergency Fund", 5000m, 1200m, DateTime.UtcNow);
    }

    public IEnumerable<Goal> GetAll() => _goals.Values;
    public Goal? GetById(Guid id) => _goals.GetValueOrDefault(id);
    public void Add(Goal goal) => _goals[goal.Id] = goal;
    public bool Remove(Guid id) => _goals.TryRemove(id, out _);
    public void Update(Goal goal) => _goals[goal.Id] = goal;
}