
using System;

// SimpleGoal represents a goal that can only be completed once.
public class SimpleGoal : Goal
{
    // This constructor initializes a new simple goal.
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // This constructor restores a simple goal from previously saved data.
    public SimpleGoal(string name, string description, int points, bool isComplete)
        : base(name, description, points, isComplete)
    {
    }

    // This override awards points only when the goal is completed for the first time.
    public override int RecordEvent()
    {
        // Prevent additional points after the goal has been completed.
        if (IsComplete)
        {
            return 0;
        }

        // Mark the goal as completed.
        MarkComplete();

        // Return the points earned for completing the goal.
        return Points;
    }

    // This override displays whether the goal has been completed.
    public override string GetStatus()
    {
        // Display X for completed goals and a blank space for incomplete goals.
        string status = IsComplete ? "[X]" : "[ ]";

        // Return the formatted goal information.
        return $"{status} {Name} ({Description})";
    }

    // This override converts the simple goal into a string for saving.
    public override string GetSaveString()
    {
        // Store the goal type, shared attributes, and completion status.
        return $"Simple|{EncodeText(Name)}|{EncodeText(Description)}|{Points}|{IsComplete}";
    }
}
