/*
4. Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.

Test Data :
Input a string : RADAR

Expected Output :
The string is Palindrome.

*/


Console.Write("Input a string: ");
string inputString = Console.ReadLine() ?? ""; // Handle null input by providing a default empty string
PalindromeCheck(inputString);

void PalindromeCheck(string str)
{
    if (IsPalindrome(str, 0, str.Length - 1))
    {
        Console.WriteLine("The string is Palindrome.");
    }
    else
    {
        Console.WriteLine("The string is not Palindrome.");
    }
}


bool IsPalindrome(string str, int left, int right)
{
    if (left >= right)
    {
        return true; // Base case: if left index is greater than or equal to right index, the string is a palindrome
    }
    if (str[left] != str[right])
    {
        return false; // If characters at left and right indices do not match, it's not a palindrome
    }
    return IsPalindrome(str, left + 1, right - 1); // Recursive call
}