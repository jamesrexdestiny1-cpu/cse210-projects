
using System;
using System.Text;

// The abstract Goal class represents the common structure of every goal.
public abstract class Goal
{
    // Private fields protect the shared goal information through encapsulation.
    private string _name;
    private string _description;
    private int _points;
    private bool _isComplete;

    // These properties provide controlled access to the private fields.
    public string Name => _name;
    public string Description => _description;
    public int Points => _points;
    public bool IsComplete => _isComplete;

    // This constructor initializes the shared attributes of every goal.
    protected Goal(string name, string description, int points, bool isComplete = false)
    {
        _name = name;
        _description = description;
        _points = points;
        _isComplete = isComplete;
    }

    // This method allows derived classes to mark a goal as complete.
    protected void MarkComplete()
    {
        _isComplete = true;
    }

    // This abstract method requires each goal type to define its recording behavior.
    public abstract int RecordEvent();

    // This abstract method requires each goal type to define its display status.
    public abstract string GetStatus();

    // This abstract method requires each goal type to define its saved representation.
    public abstract string GetSaveString();

    // This helper method converts text into Base64 for safe file storage.
    protected static string EncodeText(string value)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
    }

    // This helper method converts saved Base64 text back into normal text.
    private static string DecodeText(string value)
    {
        return Encoding.UTF8.GetString(Convert.FromBase64String(value));
    }

    // This factory method reconstructs the correct goal object from saved data.
    public static Goal CreateFromString(string savedData)
    {
        // Split the saved information into its individual fields.
        string[] parts = savedData.Split('|');

        // Decode the common name and description fields.
        string name = DecodeText(parts[1]);
        string description = DecodeText(parts[2]);

        // Identify the goal type and reconstruct the appropriate object.
        switch (parts[0])
        {
            case "Simple":
                return new SimpleGoal(
                    name,
                    description,
                    int.Parse(parts[3]),
                    bool.Parse(parts[4])
                );

            case "Eternal":
                return new EternalGoal(
                    name,
                    description,
                    int.Parse(parts[3])
                );

            case "Checklist":
                return new ChecklistGoal(
                    name,
                    description,
                    int.Parse(parts[3]),
                    int.Parse(parts[4]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6])
                );

            // Reject unsupported goal types.
            default:
                throw new FormatException("Unknown goal type in saved file.");
        }
    }
}
