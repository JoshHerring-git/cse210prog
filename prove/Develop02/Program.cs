using System;
using System.Collections.Generic;

class Program
{
    // List of prompts available for the journal
    private static List<string> _prompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What is something new you learned or realized today?"
    };

    static void Main(string[] args)
    {

        Journal myJournal = new Journal();
        bool running = true;

        Console.WriteLine("Welcome to your Digital Journal Program!");

        while (running)
        {
            Console.WriteLine("\nPlease choose one of the following choices:");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Load the journal from a file");
            Console.WriteLine("4. Save the journal to a file");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");
            
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":

                    Random random = new Random();
                    int index = random.Next(_prompts.Count);
                    string randomPrompt = _prompts[index];

                    Console.WriteLine($"\nPrompt: {randomPrompt}");
                    Console.Write("> ");
                    string response = Console.ReadLine();

                    Console.Write("How would you describe your mood today? (e.g., Happy, Tired, Productive): ");
                    string mood = Console.ReadLine();

                    string dateText = DateTime.Now.ToShortDateString();

                    Entry newEntry = new Entry(dateText, randomPrompt, response, mood);
                    myJournal.AddEntry(newEntry);
                    break;

                case "2":
                    myJournal.DisplayEntries();
                    break;

                case "3":
                    Console.Write("What is the filename? ");
                    string loadFilename = Console.ReadLine();
                    myJournal.Load(loadFilename);
                    break;

                case "4":
                    Console.Write("What is the filename? ");
                    string saveFilename = Console.ReadLine();
                    myJournal.Save(saveFilename);
                    break;

                case "5":
                    running = false;
                    Console.WriteLine("Goodbye! Thank you for journaling today.");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select a number between 1 and 5.");
                    break;
            }
        }
    }
}