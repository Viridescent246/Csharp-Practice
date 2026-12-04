Console.WriteLine("Enter a word.");
string word = Console.ReadLine();

string wordLower= word.ToLower();
char[] reverse= new char[wordLower.Length];
int index=0;
foreach (var letter in wordLower)
{
    reverse[wordLower.Length-1-index] = letter;
    index++;

}
string reversedWord = new string(reverse);
if (wordLower == reversedWord)
{
    Console.WriteLine($"{word} is a palindrome");

}
else
{
    Console.WriteLine($"{word} is not a palindrome");
}
