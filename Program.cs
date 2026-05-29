using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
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
        // Read JSON data from file
        string json = File.ReadAllText("user_types.json");

        // Convert JSON data into a JSON array
        JArray users = JArray.Parse(json);

        // Loop through all users
        foreach (var user in users)
        {
            Console.WriteLine("----------------");

            // Check the user type and create the correct object
            if (user["Type"].ToString() == "Admin")
            {
                Admin admin = user.ToObject<Admin>();

                Console.WriteLine("Type: Admin");
                Console.WriteLine($"Name: {admin.Name}");
                Console.WriteLine($"Age: {admin.Age}");
                Console.WriteLine($"Admin Level: {admin.AdminLevel}");
            }
            else if (user["Type"].ToString() == "RegularUser")
            {
                RegularUser regularUser = user.ToObject<RegularUser>();

                Console.WriteLine("Type: RegularUser");
                Console.WriteLine($"Name: {regularUser.Name}");
                Console.WriteLine($"Age: {regularUser.Age}");
                Console.WriteLine($"Membership: {regularUser.MembershipType}");
            }
        }
    }
}