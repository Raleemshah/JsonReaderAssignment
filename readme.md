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
