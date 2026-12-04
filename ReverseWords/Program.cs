Console.WriteLine("Enter a sentence.");
string sentence = Console.ReadLine();

string[] words = sentence.Split(' ');

Console.WriteLine("Reversed sentence: ");
for (int i=words.Length-1; i>=0; i--)
{
    Console.Write($"{words[i]} ");
}