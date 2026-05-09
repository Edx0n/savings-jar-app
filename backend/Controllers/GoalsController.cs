using Microsoft.AspNetCore.Mvc;
using SavingsJar.Models;
using SavingsJar.Stores;

namespace SavingsJar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalsController : ControllerBase
{
    private readonly GoalStore _store;
    public GoalsController(GoalStore store) => _store = store;

    [HttpGet]
    public IActionResult GetAll() => Ok(_store.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id) => _store.GetById(id) is { } g ? Ok(g) : NotFound();

    [HttpPost]
    public IActionResult Create(CreateGoalRequest req)
    {
        if (req.TargetAmount <= 0) return BadRequest("Target must be > 0");
        var goal = new Goal(Guid.NewGuid(), req.Name, req.TargetAmount, 0, DateTime.UtcNow);
        _store.Add(goal);
        return CreatedAtAction(nameof(Get), new { id = goal.Id }, goal);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, UpdateGoalRequest req)
    {
        if (_store.GetById(id) is not { } existing) return NotFound();
        _store.Update(existing with { CurrentAmount = req.CurrentAmount });
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id) => _store.Remove(id) ? NoContent() : NotFound();

    [HttpGet("summary")]
    public IActionResult GetSummary()
    {
        var all = _store.GetAll().ToList();
        return Ok(new GoalSummary(all.Count, all.Sum(g => g.CurrentAmount), all.Sum(g => g.TargetAmount)));
    }
}