using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Prep1 World!");
        // Prompt the user for their first name
        Console.Write("What is your first name? ");
        string first = Console.ReadLine();

        // Prompt the user for their last name
        Console.Write("What is your last name? ");
        string last = Console.ReadLine();

        // Add a blank line for formatting as seen in the examples
        Console.WriteLine();

        // Display the result with precise formatting
        Console.WriteLine($"Your name is {last}, {first} {last}.");
    }
}