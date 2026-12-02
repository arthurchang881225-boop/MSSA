/*
3. Write a function that reverses a string. The input string is given as an array of characters s.

You must do this by modifying the input array in-place. (Problem 344 in leetcode)

Example 1:

Input: s = ["h","e","l","l","o"]

Output: ["o","l","l","e","h"]

Example 2:

Input: s = ["H","a","n","n","a","h"]

Output: ["h","a","n","n","a","H"]

*/

Console.WriteLine("Input:");
char[] input = Console.ReadLine().ToCharArray();


ReverseString(input);
Console.WriteLine($"Output: {new string (input)}");

static void ReverseString (char[] s)
{
  int left = 0;
  int right = s.Length - 1;
  while (left < right)
  {
    char temp = s[left];
    s[left] = s[right];
    s[right] = temp;
    left++;
    right--;
  }
}

// Concise alternative: for loop with two variables + tuple swap
// static void ReverseString(char[] s)
// {
//   for (int left = 0, right = s.Length - 1; left < right; left++, right--)
//     (s[left], s[right]) = (s[right], s[left]);
// }
