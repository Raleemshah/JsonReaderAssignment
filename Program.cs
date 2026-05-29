using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

public class User
{
    // User information from the JSON file
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // Path to the JSON file
        string filePath = "user.json";

        // Read all data from the JSON file
        string jsonResponse = File.ReadAllText(filePath);

        // Convert JSON data into a list of User objects
        List<User> users = JsonConvert.DeserializeObject<List<User>>(jsonResponse);

        Console.WriteLine("ALL USERS");

        // Loop through all users and print their information
        foreach (User user in users)
        {
            Console.WriteLine("----------------");
            Console.WriteLine($"Name: {user.Name}");
            Console.WriteLine($"Age: {user.Age}");
            Console.WriteLine($"City: {user.City}");
        }
    }
}