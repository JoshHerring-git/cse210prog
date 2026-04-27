using System;
using System.IO.MemoryMappedFiles;

class Program
{
    static void Main(string[] args)
    {//does this work?
        string meemo = "me";
        while (meemo == "me")
        {
        Console.Write("Do you want to continue? ");
        meemo = Console.ReadLine();
        }
    }
}