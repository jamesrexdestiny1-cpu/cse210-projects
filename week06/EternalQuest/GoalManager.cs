
using System;
using System.Collections.Generic;
using System.IO;

// GoalManager handles the collection of goals and the user's score.
public class GoalManager
{
    // Private fields protect the goal collection and score.
    private List<Goal> _goals;
    private int _score;

    // This property provides read-only access to the goal collection.
    public IReadOnlyList<Goal> Goals => _goals.AsReadOnly();

    // This property provides access to the current score.
    public int Score => _score;

    // This constructor initializes an empty goal collection and zero score.
    public GoalManager()
    {
        // Create a new list for storing goals.
        _goals = new List<Goal>();

        // Initialize the user's score.
        _score = 0;
    }

    // This method adds a newly created goal to the collection.
    public void AddGoal(Goal goal)
    {
        // Add the supplied goal to the list.
        _goals.Add(goal);
    }

    // This method records an event and updates the user's score.
    public int RecordGoal(int goalIndex)
    {
        // Check whether the supplied index is valid.
        if (goalIndex < 0 || goalIndex >= _goals.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(goalIndex));
        }

        // Use polymorphism to execute the correct recording behavior.
        int earnedPoints = _goals[goalIndex].RecordEvent();

        // Add the earned points to the user's total score.
        _score += earnedPoints;

        // Return the points earned from this event.
        return earnedPoints;
    }

    // This method displays the user's score and quest information.
    public void DisplayScore()
    {
        // Calculate the user's current level.
        int level = (_score / 1000) + 1;

        // Calculate progress toward the next level.
        int progress = _score % 1000;

        // Determine the user's quest rank.
        string rank;

        if (_score >= 5000)
        {
            rank = "Eternal Champion";
        }
        else if (_score >= 3000)
        {
            rank = "Faithful Champion";
        }
        else if (_score >= 1500)
        {
            rank = "Devoted Disciple";
        }
        else if (_score >= 500)
        {
            rank = "Seeker";
        }
        else
        {
            rank = "Novice";
        }

        // Display the score, level, and rank.
        Console.WriteLine("\n========== YOUR ETERNAL QUEST ==========");
        Console.WriteLine($"Total Points: {_score}");
        Console.WriteLine($"Quest Level: {level}");
        Console.WriteLine($"Quest Rank: {rank}");
        Console.WriteLine($"Progress to Next Level: {progress}/1000");

        // Display a simple visual progress indicator.
        int filledBlocks = progress / 50;

        Console.Write("[");

        for (int i = 0; i < 20; i++)
        {
            Console.Write(i < filledBlocks ? "#" : "-");
        }

        Console.WriteLine("]");
        Console.WriteLine("========================================");
    }

    // This method displays every goal and its current status.
    public void DisplayGoals()
    {
        // Check whether the user has created any goals.
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nYou have not created any goals yet.");
            return;
        }

        // Display the heading.
        Console.WriteLine("\n========== YOUR GOALS ==========");

        // Use polymorphism to display each goal's specific status.
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetStatus()}");
        }

        // Display the closing line.
        Console.WriteLine("================================");
    }

    // This method saves the score and all goals to a text file.
    public void SaveGoals(string filename)
    {
        // Create a list of strings to store the saved information.
        List<string> lines = new List<string>();

        // Store the user's score as the first line.
        lines.Add($"SCORE|{_score}");

        // Save each goal using its overridden serialization method.
        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetSaveString());
        }

        // Write all saved information to the specified file.
        File.WriteAllLines(filename, lines);
    }

    // This method loads the score and goals from a previously saved file.
    public bool LoadGoals(string filename)
    {
        // Check whether the specified file exists.
        if (!File.Exists(filename))
        {
            return false;
        }

        // Read all saved lines from the file.
        string[] lines = File.ReadAllLines(filename);

        // Ensure the file contains at least the score information.
        if (lines.Length == 0)
        {
            throw new FormatException("The save file is empty.");
        }

        // Separate the saved score into its fields.
        string[] scoreParts = lines[0].Split('|');

        // Validate the score information.
        if (scoreParts.Length != 2 || scoreParts[0] != "SCORE")
        {
            throw new FormatException("The save file has an invalid score entry.");
        }

        // Restore the score.
        int loadedScore = int.Parse(scoreParts[1]);

        // Reject invalid negative scores.
        if (loadedScore < 0)
        {
            throw new FormatException("The saved score cannot be negative.");
        }

        // Create a temporary collection for the restored goals.
        List<Goal> loadedGoals = new List<Goal>();

        // Reconstruct each saved goal.
        for (int i = 1; i < lines.Length; i++)
        {
            // Ignore empty lines.
            if (!string.IsNullOrWhiteSpace(lines[i]))
            {
                // Use the factory method to restore the appropriate goal type.
                loadedGoals.Add(Goal.CreateFromString(lines[i]));
            }
        }

        // Replace the current goals with the restored goals.
        _goals = loadedGoals;

        // Restore the user's previous score.
        _score = loadedScore;

        // Indicate that loading was successful.
        return true;
    }
}
