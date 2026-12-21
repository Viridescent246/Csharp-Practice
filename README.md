# C# Practice

Small console programs I've written while learning C#, from first loops to classes. Each folder is its own project, and the commit history follows my progress day by day.

## Start here

| Project | What it does |
|---|---|
| [GradeReport](GradeReport/Program.cs) | Reads student marks from a CSV file, skips invalid rows, and prints a table with averages and the top student |
| [BankAccountRecall](BankAccountRecall/Program.cs) | A bank account class with a protected balance, a validated owner name, and deposits and withdrawals that report success or failure |
| [RecallPhoneBook](RecallPhoneBook/Program.cs) | A menu-driven phone book for adding, updating, finding and deleting contacts |

GradeReport prints:

```
Name		Math    English    Science    Average
Ana              85          90        78        84.3
Tom              70          65        80        71.7
Raul             92          88        95        91.7
Maya            100         100       100       100.0
Leo              45          40        48        44.3
Zara             78          82        74        78.0

Class Average: 78.3
Top student: Maya (100.0)
```

## All projects

Folders starting with `Recall` are earlier exercises that I rebuilt from memory to check I'd really learned them.

| Topic | Projects |
|---|---|
| Variables, input and conditions | [VariableTypes](VariableTypes/Program.cs), [Calculator](Calculator/Program.cs), [GradeCalculator](GradeCalculator/Program.cs) |
| Loops | [Loops](Loops/Program.cs), [FirstApp](FirstApp/Program.cs), [FizzBuzz](FizzBuzz/Program.cs), [RecallFizzBuzz](RecallFizzBuzz/Program.cs), [GuessingGame](GuessingGame/Program.cs), [RecallGuess](RecallGuess/Program.cs) |
| Methods | [Methods](Methods/Program.cs), [MethodLoops](MethodLoops/Program.cs), [TemperatureConverter](TemperatureConverter/Program.cs), [PrimeChecker](PrimeChecker/Program.cs), [MenuCalculator](MenuCalculator/Program.cs), [RecallSum](RecallSum/Program.cs) |
| Handling bad input | [SafeInput](SafeInput/Program.cs) |
| Arrays and lists | [Arrays](Arrays/Program.cs), [ReverseArray](ReverseArray/Program.cs), [StudentGrades](StudentGrades/Program.cs), [ShoppingList](ShoppingList/Program.cs) |
| Strings | [Palindrome](Palindrome/Program.cs), [VowelCount](VowelCount/Program.cs), [ReverseWords](ReverseWords/Program.cs), [RecallReverseWords](RecallReverseWords/Program.cs) |
| Dictionaries | [Dictionary](Dictionary/Program.cs), [RecallPhoneBook](RecallPhoneBook/Program.cs) |
| Reading and writing files | [ToDoListApp](ToDoListApp/Program.cs), [GradeReport](GradeReport/Program.cs) |
| Classes and encapsulation | [BankAccount](BankAccount/Program.cs), [BankAccountV2](BankAccountV2/Program.cs), [BankAccountRecall](BankAccountRecall/Program.cs), [Book](Book/Program.cs), [Safe](Safe/Program.cs), [Lamp](Lamp/Program.cs) |
| Static members and `ToString` | [Ticket](Ticket/Program.cs), [Student](Student/Program.cs) |

## Running a project

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). Some of the earlier projects target .NET 8, so they also need the .NET 8 runtime.

```
git clone https://github.com/Viridescent246/Csharp-Practice.git
cd Csharp-Practice/GradeReport
dotnet run
```

Run each project from inside its own folder, because some of them read files from there.
