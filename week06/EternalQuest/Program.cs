
using System;

// Program is the entry point of the Eternal Quest application.
class Program
{
    // This method starts the application.
    static void Main(string[] args)
    {
        // Create the goal manager that controls the user's quest.
        GoalManager manager = new GoalManager();

        // Display the welcome message.
        Console.WriteLine("========================================");
        Console.WriteLine("          WELCOME TO ETERNAL QUEST      ");
        Console.WriteLine("========================================");

        // Continue displaying the menu until the user exits.
        bool running = true;

        while (running)
        {
            // Display the user's current score and quest rank.
            manager.DisplayScore();

            // Display the available application options.
            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine("1. Create a New Goal");
            Console.WriteLine("2. Record a Goal Event");
            Console.WriteLine("3. Display My Goals");
            Console.WriteLine("4. Save My Goals");
            Console.WriteLine("5. Load My Goals");
            Console.WriteLine("6. View My Score and Level");
            Console.WriteLine("0. Exit");

            // Request the user's menu selection.
            int choice = ReadInteger("Select an option: ", 0, 6);

            // Execute the selected menu operation.
            switch (choice)
            {
                case 1:
                    CreateGoal(manager);
                    break;

                case 2:
                    RecordGoal(manager);
                    break;

                case 3:
                    manager.DisplayGoals();
                    break;

                case 4:
                    SaveProgress(manager);
                    break;

                case 5:
                    LoadProgress(manager);
                    break;

                case 6:
                    manager.DisplayScore();
                    break;

                case 0:
                    running = false;
                    Console.WriteLine("\nThank you for playing Eternal Quest!");
                    Console.WriteLine("Keep working toward your eternal goals!");
                    break;
            }
        }
    }

    // This method creates a new goal based on the user's selection.
    static void CreateGoal(GoalManager manager)
    {
        // Display the available goal types.
        Console.WriteLine("\nCREATE A NEW GOAL");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        // Request the goal type.
        int type = ReadInteger("Choose a goal type: ", 1, 3);

        // Request the shared goal information.
        string name = ReadText("Enter the goal name: ");
        string description = ReadText("Enter the goal description: ");
        int points = ReadInteger("Enter the points to earn: ", 1, 1000000);

        // Declare a variable to hold the newly created goal.
        Goal newGoal;

        // Create the appropriate goal using the selected type.
        switch (type)
        {
            case 1:
                // Create a simple goal.
                newGoal = new SimpleGoal(name, description, points);
                break;

            case 2:
                // Create an eternal goal.
                newGoal = new EternalGoal(name, description, points);
                break;

            case 3:
                // Request the additional checklist information.
                int target = ReadInteger(
                    "How many times must this goal be completed? ",
                    1,
                    1000000
                );

                // Request the completion bonus.
                int bonus = ReadInteger(
                    "Enter the bonus points for completing the goal: ",
                    0,
                    1000000
                );

                // Create a checklist goal.
                newGoal = new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus
                );
                break;

            default:
                return;
        }

        // Add the newly created goal to the manager.
        manager.AddGoal(newGoal);

        // Confirm successful creation.
        Console.WriteLine("\nYour new goal has been created successfully!");
    }

    // This method allows the user to record an event for a selected goal.
    static void RecordGoal(GoalManager manager)
    {
        // Check whether any goals are available.
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("\nYou have no goals to record yet.");
            return;
        }

        // Display all available goals.
        manager.DisplayGoals();

        // Request the goal number.
        int selection = ReadInteger(
            "\nEnter the number of the goal you accomplished: ",
            1,
            manager.Goals.Count
        );

        // Convert the displayed number into a zero-based list index.
        int index = selection - 1;

        // Store the selected goal.
        Goal selectedGoal = manager.Goals[index];

        // Record the event and receive the points earned.
        int earnedPoints = manager.RecordGoal(index);

        // Display the points earned.
        if (earnedPoints > 0)
        {
            Console.WriteLine($"\nCongratulations! You earned {earnedPoints} points!");
        }
        else
        {
            Console.WriteLine("\nThis goal has already been completed. No additional points were awarded.");
        }

        // Celebrate the completion of simple and checklist goals.
        if (selectedGoal.IsComplete && earnedPoints > 0)
        {
            Console.WriteLine("****************************************");
            Console.WriteLine("       AMAZING! GOAL COMPLETED!         ");
            Console.WriteLine("****************************************");
            Console.WriteLine("You have successfully achieved this goal!");
        }
        else if (earnedPoints > 0)
        {
            Console.WriteLine("Excellent work! Keep moving forward!");
        }

        // Display the updated quest score.
        manager.DisplayScore();
    }

    // This method saves the user's current progress.
    static void SaveProgress(GoalManager manager)
    {
        // Request a filename from the user.
        string filename = ReadText(
            "Enter a filename (or press Enter for eternal_quest.txt): ",
            true
        );

        // Use the default filename when no filename is supplied.
        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = "eternal_quest.txt";
        }

        try
        {
            // Save the user's goals and score.
            manager.SaveGoals(filename);

            // Confirm that saving was successful.
            Console.WriteLine($"\nYour progress has been saved to {filename}.");
        }
        catch (IOException exception)
        {
            // Display an error if the file cannot be saved.
            Console.WriteLine($"Unable to save your progress: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            // Display an error if the application lacks file permissions.
            Console.WriteLine($"Access denied: {exception.Message}");
        }
    }

    // This method restores previously saved progress.
    static void LoadProgress(GoalManager manager)
    {
        // Request the filename containing the saved information.
        string filename = ReadText(
            "Enter the filename (or press Enter for eternal_quest.txt): ",
            true
        );

        // Use the default filename when no filename is supplied.
        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = "eternal_quest.txt";
        }

        try
        {
            // Attempt to restore the user's progress.
            bool loaded = manager.LoadGoals(filename);

            // Display the appropriate result.
            if (loaded)
            {
                Console.WriteLine("\nYour goals and score have been restored successfully!");

                // Display the restored goals.
                manager.DisplayGoals();

                // Display the restored score.
                manager.DisplayScore();
            }
            else
            {
                Console.WriteLine("\nThe specified save file could not be found.");
            }
        }
        catch (Exception exception) when (
            exception is FormatException ||
            exception is ArgumentException ||
            exception is IOException
        )
        {
            // Inform the user when saved information cannot be restored.
            Console.WriteLine($"Unable to load progress: {exception.Message}");
        }
    }

    // This helper method reads and validates integer input.
    static int ReadInteger(string prompt, int minimum, int maximum)
    {
        // Continue requesting input until a valid number is entered.
        while (true)
        {
            // Display the input prompt.
            Console.Write(prompt);

            // Read the user's response.
            string input = Console.ReadLine() ?? "";

            // Check whether the response is a valid integer within the allowed range.
            if (
                int.TryParse(input, out int value) &&
                value >= minimum &&
                value <= maximum
            )
            {
                // Return the validated integer.
                return value;
            }

            // Explain the acceptable input range.
            Console.WriteLine($"Please enter a number between {minimum} and {maximum}.");
        }
    }

    // This helper method reads text input and optionally allows an empty response.
    static string ReadText(string prompt, bool allowEmpty = false)
    {
        // Continue requesting input until acceptable text is provided.
        while (true)
        {
            // Display the input prompt.
            Console.Write(prompt);

            // Read the user's response.
            string input = Console.ReadLine() ?? "";

            // Return the response if it is valid.
            if (allowEmpty || !string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            // Ask the user to enter a valid value.
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }
}

/*
 * CREATIVITY AND EXCEEDING REQUIREMENTS
 *
 * This Eternal Quest application exceeds the core assignment requirements
 * through the following additional features:
 *
 * 1. QUEST LEVELING SYSTEM:
 *    Users advance through quest levels as they accumulate points.
 *    Every 1,000 points advances the user to another level.
 *
 * 2. QUEST RANKING SYSTEM:
 *    Users earn special ranks based on their accumulated points:
 *    Novice, Seeker, Devoted Disciple, Faithful Champion,
 *    and Eternal Champion.
 *
 * 3. VISUAL PROGRESS INDICATOR:
 *    A progress bar displays how close the user is to the next level.
 *
 * 4. ACHIEVEMENT CELEBRATIONS:
 *    The application displays congratulatory messages when users
 *    complete their simple and checklist goals.
 *
 * 5. DUPLICATE COMPLETION PROTECTION:
 *    Simple and checklist goals cannot award points repeatedly after
 *    their completion requirements have been satisfied.
 *
 * 6. ENHANCED DATA PERSISTENCE:
 *    The application preserves the user's score, goal types,
 *    completion states, and checklist progress using text files.
 *
 * These additions make the application more engaging and encourage
 * consistent progress toward meaningful personal and spiritual goals.
 */
