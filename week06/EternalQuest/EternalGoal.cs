
using System;

// EternalGoal represents a goal that can be repeated indefinitely.
public class EternalGoal : Goal
{
    // This constructor initializes a new eternal goal.
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // This override awards points every time the user records the goal.
    public override int RecordEvent()
    {
        // Eternal goals remain incomplete, so every recording earns points.
        return Points;
    }

    // This override displays the eternal goal as an ongoing activity.
    public override string GetStatus()
    {
        // Eternal goals are never marked as completed.
        return $"[ ] {Name} ({Description}) - Ongoing";
    }

    // This override converts the eternal goal into a string for saving.
    public override string GetSaveString()
    {
        // Store the goal type, name, description, and points.
        return $"Eternal|{EncodeText(Name)}|{EncodeText(Description)}|{Points}";
    }
}
