using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager 
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        string rank = GetRank(level);
        int pointsInLevel = _score % 500;
        int pointsToNext = 500 - pointsInLevel;

        // Barra de progreso de 10 bloques (cada bloque = 50 puntos)
        int filledBlocks = pointsInLevel / 50;
        string progressBar = new string('█', filledBlocks) + new string('-', 10 - filledBlocks);

        Console.WriteLine($"\n=== Level {level}: {rank} ===");
        Console.WriteLine($"Score: {_score} points | Progress: [{progressBar}] ({pointsToNext} pts to next level)\n");
    }

    private string GetRank(int level)
    {
        if (level == 1) return "Novice";
        if (level == 2) return "Apprentice";
        if (level == 3) return "Adventurer";
        if (level == 4) return "Champion";
        return "Eternal Legend";
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateNewGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Exiting the program.");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
        public void CreateNewGoal()
        {
            Console.WriteLine("The types of Goals are:");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.Write("Which type of goal would you like to create? ");
            string goalType = Console.ReadLine();

            Console.Write("Enter the name of your goal: ");
            string name = Console.ReadLine();
            Console.Write("Enter a short description of your goal: ");
            string description = Console.ReadLine();
            Console.Write("Enter the amount of points associated with this goal: ");
            int points = int.Parse(Console.ReadLine());

            switch (goalType)
            {
                case "1":
                    _goals.Add(new SimpleGoal(name, description, points));
                    break;
                case "2":
                    _goals.Add(new EternalGoal(name, description, points));
                    break;
                case "3":
                    Console.Write("Enter the target number of completions for this goal: ");
                    int targetCount = int.Parse(Console.ReadLine());
                    Console.Write("Enter the bonus points for completing this goal: ");
                    int bonus = int.Parse(Console.ReadLine());
                    _goals.Add(new ChecklistGoal(name, description, points, targetCount, bonus));
                    break;
                default:
                    Console.WriteLine("Invalid goal type. Goal not created.");
                    break;
            }
        }
    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
        Console.Write("Which goal did you accomplish? ");
        int goalIndex = int.Parse(Console.ReadLine()) - 1;

        if (goalIndex >= 0 && goalIndex < _goals.Count)
        {
            int pointsEarned = _goals[goalIndex].RecordEvent();
            int OldLevel = (_score / 500) + 1;
            _score += pointsEarned;
            int NewLevel = (_score / 500) + 1;
            Console.WriteLine($"You have earned {pointsEarned} points!");
            if (NewLevel > OldLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You have reached level {NewLevel} : {GetRank(NewLevel)} !***.");
            }
        }
        else
        {
            Console.WriteLine("Invalid goal selection.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("Enter the filename to save your goals: ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals()
    {
        Console.Write("Enter the filename to load your goals: ");
        string filename = Console.ReadLine();

        if (File.Exists(filename))
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                _score = int.Parse(reader.ReadLine());
                _goals.Clear();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    string goalType = parts[0];
                    string name = parts[1];
                    string description = parts[2];
                    int points = int.Parse(parts[3]);

                    switch (goalType)
                    {
                        case "SimpleGoal":
                            bool isComplete = bool.Parse(parts[4]);
                            SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
                            if (isComplete)
                            {
                                simpleGoal.RecordEvent(); // Mark as complete
                            }
                            _goals.Add(simpleGoal);
                            break;
                        case "EternalGoal":
                            _goals.Add(new EternalGoal(name, description, points));
                            break;
                        case "ChecklistGoal":
                            int bonus = int.Parse(parts[4]);
                            int targetCount = int.Parse(parts[5]);
                            int currentCount = int.Parse(parts[6]);
                            ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, targetCount, bonus, currentCount);
                            _goals.Add(checklistGoal);
                            break;
                        default:
                            Console.WriteLine($"Unknown goal type: {goalType}");
                            break;
                    }
                }
            }
            Console.WriteLine("Goals loaded successfully.");
    }
        else
        {
            Console.WriteLine("File not found.");
        }
    }
}           