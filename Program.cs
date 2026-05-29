using Newtonsoft.Json;
using System;
using System.IO;

public class User
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        string filePath = "user.json";
        // Read JSON data from file
        string jsonResponse = File.ReadAllText(filePath);

        // Convert JSON data into User object
        User user = JsonConvert.DeserializeObject<User>(jsonResponse);
        // Display user information 
        Console.WriteLine("USER DATA");
        Console.WriteLine($"Name: {user.Name}");
        Console.WriteLine($"Age: {user.Age}");
        Console.WriteLine($"City: {user.City}");
    }
}