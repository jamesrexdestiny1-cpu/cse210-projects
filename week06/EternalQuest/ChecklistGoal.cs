
using System;

// ChecklistGoal represents a goal that requires multiple completions.
public class ChecklistGoal : Goal
{
    // These private fields store the checklist-specific information.
    private int _targetCount;
    private int _bonusPoints;
    private int _completedCount;

    // This constructor initializes a new checklist goal.
    public ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonusPoints
    ) : base(name, description, points)
    {
        // Store the required number of completions.
        _targetCount = targetCount;

        // Store the additional completion bonus.
        _bonusPoints = bonusPoints;

        // Initialize the completion count to zero.
        _completedCount = 0;
    }

    // This constructor restores a checklist goal from saved data.
    public ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonusPoints,
        int completedCount
    ) : base(name, description, points)
    {
        // Restore the original target count.
        _targetCount = targetCount;

        // Restore the original bonus points.
        _bonusPoints = bonusPoints;

        // Restore the previously recorded progress.
        _completedCount = completedCount;

        // Validate the restored progress.
        if (_completedCount < 0 || _completedCount > _targetCount)
        {
            throw new ArgumentException("Invalid checklist progress.");
        }

        // Mark the goal complete if the target has already been reached.
        if (_completedCount == _targetCount)
        {
            // The goal is now complete.
            MarkComplete();
        }
    }

    // This override records progress and awards the appropriate points.
    public override int RecordEvent()
    {
        // Prevent additional progress after reaching the target.
        if (IsComplete)
        {
            return 0;
        }

        // Increase the number of completed activities.
        _completedCount++;

        // Award the normal points for this activity.
        int earnedPoints = Points;

        // Check whether the required number of completions has been reached.
        if (_completedCount == _targetCount)
        {
            // Mark the checklist goal as complete.
            MarkComplete();

            // Add the completion bonus to the normal points.
            earnedPoints += _bonusPoints;
        }

        // Return the total points earned from this recording.
        return earnedPoints;
    }

    // This override displays checklist progress and completion status.
    public override string GetStatus()
    {
        // Display X when the required number of completions has been reached.
        string status = IsComplete ? "[X]" : "[ ]";

        // Display the goal and its current progress.
        return $"{status} {Name} ({Description}) - Completed {_completedCount}/{_targetCount} times";
    }

    // This override converts the checklist goal into a saved string.
    public override string GetSaveString()
    {
        // Save all attributes, including the current progress.
        return $"Checklist|{EncodeText(Name)}|{EncodeText(Description)}|{Points}|{_targetCount}|{_bonusPoints}|{_completedCount}";
    }
}
