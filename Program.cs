using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

// Base User class
public class User
{
    public string Name { get; set; }
    public int Age { get; set; }
}

// Admin class inherits from User
public class Admin : User
{
    public string AdminLevel { get; set; }
}

// RegularUser class inherits from User
public class RegularUser : User
{
    public string MembershipType { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an Admin object
        Admin admin = new Admin
        {
            Name = "Aleem",
            Age = 22,
            AdminLevel = "Super Admin"
        };

        // Create a RegularUser object
        RegularUser user = new RegularUser
        {
            Name = "John",
            Age = 30,
            MembershipType = "Premium"
        };

        // Display admin information
        Console.WriteLine("ADMIN");
        Console.WriteLine($"{admin.Name} - {admin.AdminLevel}");

        Console.WriteLine();

        // Display regular user information
        Console.WriteLine("REGULAR USER");
        Console.WriteLine($"{user.Name} - {user.MembershipType}");
    }
}