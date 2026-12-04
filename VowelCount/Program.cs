Console.WriteLine("Enter a word");
string word = Console.ReadLine();
word = word.ToLower();
int vowelCount=0;

foreach(var letter in word)
{
    if (letter=='a' || letter=='e' || letter=='i' || letter=='o' || letter == 'u')
    {
        vowelCount++;
    }
}

Console.WriteLine($"Number of vowels in {word} is  {vowelCount}");