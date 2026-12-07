/*
1. Given an integer x, return true if x is a palindrome, and false otherwise.

Example 1:

Input: x = 121

Output: true

Explanation: 121 reads as 121 from left to right and from right to left.

Example 2:

Input: x = -121

Output: false

Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.

*/


int[] tests = { 121, -121, 10, 0, 7, 1221, 12321, 123 };

foreach (int x in tests)
{
    Console.WriteLine($"x = {x} -> {IsPalindrome(x)}");
}

// Option B: math only, reverse half of the number (no string conversion, no overflow)
static bool IsPalindrome(int x)
{
    // Negatives are never palindromes; numbers ending in 0 can't be (except 0 itself)
    if (x < 0 || (x % 10 == 0 && x != 0))
    {
        return false;
    }

    int reversedHalf = 0;

    // Peel digits off the end of x and push them onto reversedHalf
    // until we've processed half the digits
    while (x > reversedHalf)
    {
        reversedHalf = reversedHalf * 10 + x % 10;
        x = x / 10;
    }

    // Even digit count: halves match exactly (1221 -> 12 and 12)
    // Odd digit count: drop the middle digit from reversedHalf (12321 -> 12 and 123)
    return x == reversedHalf || x == reversedHalf / 10;
}

/*
// Option A: convert to a string and compare characters from both ends
static bool IsPalindrome(int x)
{
    string s = x.ToString();   // -121 becomes "-121", so negatives fail naturally

    int left = 0;
    int right = s.Length - 1;

    while (left < right)
    {
        if (s[left] != s[right])
        {
            return false;
        }
        left++;
        right--;
    }

    return true;
}
*/


