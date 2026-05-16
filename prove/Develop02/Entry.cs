using System;

public class Entry
{
    public string _date;
    public string _prompt;
    public string _response;
    public string _mood;

    public Entry(string date, string prompt, string response, string mood)
    {
        _date = date;
        _prompt = prompt;
        _response = response;
        _mood = mood;
    }

    public void Display()
    {
        Console.WriteLine($"\nDate: {_date} - Prompt: {_prompt}");
        Console.WriteLine($"Mood: {_mood}");
        Console.WriteLine($"{_response}");
    }
}