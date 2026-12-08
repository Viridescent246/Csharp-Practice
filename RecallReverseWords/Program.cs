Console.WriteLine("Enter a sentence");
string sentence = Console.ReadLine();
while (string.IsNullOrWhiteSpace(sentence))
{
    Console.WriteLine("Invalid input! Enter a sentence!");
    sentence = Console.ReadLine();
}
string trimmed = sentence.Trim();
string[] words = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
for (int i=words.Length-1; i>=0; i--)
{
    if (i == 0)
    {
        Console.WriteLine(words[i]);
    }
    else
    {
        Console.Write(words[i] + " ");
    }
    
}

