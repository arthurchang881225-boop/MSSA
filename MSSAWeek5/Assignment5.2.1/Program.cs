/*
1. Given a string s consisting of words and spaces, return the length of the last word in the string. A word is a maximal substring consisting of non-space characters only.

Example 1:

Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.

Example 2:

Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4.

*/


Console.Write("Input a string: ");
string inputString = Console.ReadLine();
int lengthOfLastWord = LengthOfLastWord(inputString);
Console.WriteLine($"Output: {lengthOfLastWord}");


int LengthOfLastWord(string s)
  {
  // Trim the string to remove leading and trailing spaces
  s = s.Trim();

  // Split the string by spaces
  string[] words = s.Split(' ');

  // Return the length of the last word
  return words[words.Length - 1].Length;
  }

/*
// Approach B: scan backward from the end - O(k) time, O(1) memory
// Only looks at the trailing spaces and the last word, never the rest of the string
int LengthOfLastWord(string s)
{
    int i = s.Length - 1;

    // Phase 1: skip trailing spaces
    while (i >= 0 && s[i] == ' ')
    {
        i--;
    }

    // Phase 2: count characters until we hit a space or the start of the string
    int length = 0;
    while (i >= 0 && s[i] != ' ')
    {
        length++;
        i--;
    }

    return length;
}
*/
