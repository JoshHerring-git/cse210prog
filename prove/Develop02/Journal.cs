using System;
using System.Collections.Generic;
using System.IO;

public class Journal
{

    public List<Entry> _entries = new List<Entry>();

    public void AddEntry(Entry newEntry)
    {
        _entries.Add(newEntry);
        Console.WriteLine("Entry successfully added to your temporary journal list!");
    }

    public void DisplayEntries()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("\nYour journal is currently empty.");
            return;
        }

        Console.WriteLine("\n--- Journal Entries ---");
        foreach (Entry entry in _entries)
        {
            entry.Display();
        }
        Console.WriteLine("-----------------------");
    }

    public void Save(string filename)
    {
        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                foreach (Entry entry in _entries)
                {
                    outputFile.WriteLine($"{entry._date}~|~{entry._prompt}~|~{entry._response}~|~{entry._mood}");
                }
            }
            Console.WriteLine($"Journal successfully saved to '{filename}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while saving: {ex.Message}");
        }
    }

    public void Load(string filename)
    {
        try
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Error: The file '{filename}' does not exist.");
                return;
            }

            _entries.Clear();

            string[] lines = File.ReadAllLines(filename);

            foreach (string line in lines)
            {
                string[] parts = line.Split(new string[] { "~|~" }, StringSplitOptions.None);

                if (parts.Length >= 4)
                {
                    string date = parts[0];
                    string prompt = parts[1];
                    string response = parts[2];
                    string mood = parts[3];

                    Entry loadedEntry = new Entry(date, prompt, response, mood);
                    _entries.Add(loadedEntry);
                }
            }
            Console.WriteLine($"Journal successfully loaded from '{filename}'. loaded {_entries.Count} entries.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while loading: {ex.Message}");
        }
    }
}