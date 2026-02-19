using System;
using System.IO;
class Program
{
    static void Main()
    {
        string filePath = @"C:\ExampleFile.txt";

        // Create a new file and write text to it
        File.WriteAllText(filePath, "Hello, World!");

        // Read the text from the file
        string text = File.ReadAllText(filePath);
        Console.WriteLine(text);
    }
}