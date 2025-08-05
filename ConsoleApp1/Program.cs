// See https://aka.ms/new-console-template for more information
String first = "";
String last = "";
String Grade = "";
String id = "";
Console.WriteLine("What is your first name?");
first = Console.ReadLine();
Console.WriteLine("What is your last name?");
last = Console.ReadLine();
Console.WriteLine("What is your grade?");
Grade = Console.ReadLine();
Console.WriteLine("What is your student ID?");
id = Console.ReadLine();
Console.WriteLine($"{last}, {first} Grade: {Grade} Student ID: {id}");