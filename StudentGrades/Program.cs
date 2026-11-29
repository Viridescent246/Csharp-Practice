// See https://aka.ms/new-console-template for more information
using System.Runtime.InteropServices;

List<double> grades = new List<double>();

Console.WriteLine("Enter your grade. (enter -1 to end)");
double mark = double.Parse(Console.ReadLine());
while ((mark<0 && mark!=-1) || (mark > 100))
{
    Console.WriteLine("Invalid mark! Enter your grade. (enter -1 to end)");
    mark = double.Parse(Console.ReadLine());
}
    
int count = 0;
double sum = 0;
double largest=mark;
double smallest=mark;

while (mark!=-1)
{
    grades.Add(mark);
    if (grades[count] > largest)
    {
        largest = grades[count];
    }
    if (grades[count] < smallest)
    {
        smallest = grades[count];
    }
    count++;
    sum= sum + mark;

    Console.WriteLine("Enter your grade. (enter -1 to end)");
    mark = double.Parse(Console.ReadLine());
    while ((mark<0 && mark!=-1) || (mark > 100))
    {
        Console.WriteLine("Invalid mark! Enter your grade. (enter -1 to end)");
        mark = double.Parse(Console.ReadLine());
    }
    

}

double average = Math.Round(sum/count, 2);

if (count <= 0)
{
    Console.WriteLine("No grades were entered");
}
else
{
    grades.Sort();
    Console.Write("Grades: ");
    foreach (double g in grades)
    {
        Console.Write($"{g} ");
    }
    Console.WriteLine($"\nNumber of grades: {count}\nAverage: {average}\nHighest: {largest}\nLowest: {smallest}");
}
