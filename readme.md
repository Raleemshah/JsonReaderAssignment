# JSON Assignment

## Version 1 - JSON Reader and Deserialization

### Objective

Read JSON data from a file and deserialize it into a C# object.

### What was implemented

* Installed Newtonsoft.Json package.
* Created user.json file.
* Created User class.
* Read JSON data from file.
* Deserialized JSON into a User object.
* Displayed user information in the console.

### Files Created

* Program.cs
* user.json

### Example Output

Name: John Doe
Age: 30
City: New York
## Version 2 - Multiple Users and Loop

### Objective

Read multiple users from a JSON file and display all records using a loop.

### What was implemented

* Modified user.json to contain multiple user objects.
* Changed deserialization from a single User object to List<User>.
* Added a foreach loop to process all users.
* Displayed each user's information in the console.

### Files Modified

* Program.cs
* user.json

### Example Output

ALL USERS

---

Name: John Doe
Age: 30
City: New York

---

Name: Alice
Age: 25
City: London

---

Name: Bob
Age: 40
City: Paris

### Notes

This version demonstrates working with JSON arrays and looping through collections in C#.
## Version 3 - Inheritance

### Objective

Use inheritance to create specialized user types from a base User class.

### What was implemented

* Created a base User class.
* Created an Admin class that inherits from User.
* Created a RegularUser class that inherits from User.
* Created objects of both derived classes.
* Displayed their information in the console.

### Files Modified

* Program.cs

### Example Output

ADMIN
Aleem - Super Admin

REGULAR USER
John - Premium

### Notes

This version demonstrates inheritance in C#. The Admin and RegularUser classes inherit common properties from the User class while adding their own specialized properties.
## Version 4 - User Types JSON Deserialization

### Objective

Create a JSON file containing different user types and deserialize the data into inherited C# objects.

### What Was Implemented

* Created user_types.json.
* Added Admin and RegularUser data to the JSON file.
* Read data from the JSON file.
* Used inheritance with the User base class.
* Deserialized JSON data into Admin and RegularUser objects.
* Displayed the information in the console.

### Files Created

* user_types.json

### Files Modified

* Program.cs

### Example Output

---

Type: Admin

Name: Aleem

Age: 22

Admin Level: Super Admin

---

Type: RegularUser

Name: John

Age: 30

Membership: Premium

### Notes

This version demonstrates inheritance and JSON deserialization. The Admin and RegularUser classes inherit from the User class and their data is loaded from a JSON file and displayed in the console.
