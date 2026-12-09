/*
2. You are climbing a staircase. It takes n steps to reach the top.

Each time you can either climb 1 or 2 steps. In how many distinct ways can you climb to the top?

Example 1:

Input: n = 2

Output: 2

Explanation: There are two ways to climb to the top.
1. 1 step + 1 step
2. 2 steps

Example 2:

Input: n = 3

Output: 3

Explanation: There are three ways to climb to the top.
1. 1 step + 1 step + 1 step
2. 1 step + 2 steps
3. 2 steps + 1 step

*/


Console.Write("Enter the number of steps to reach the top: ");
string input = Console.ReadLine() ?? ""; // Handle null input by providing a default empty string
if (int.TryParse(input, out int n))
{
    Console.WriteLine($"Number of distinct ways to climb to the top: {Ways(n)}");
}

int Ways(int n)
{
    if (n <= 1)
    {
        return 1; // Base case: If there's 0 or 1 step, there's only one way to climb
    }
    return Ways(n - 1) + Ways(n - 2); // Recursive case: sum of ways to climb n-1 and n-2 steps
}

/*
// Approach 2: recursion + memoization - O(n) time, O(n) memory
// Same recursion, but each answer is stored the first time it's calculated
// and looked up after that, so Ways(k) is never calculated twice.
// Uses long so answers up to n = 91 fit without overflowing.
long Ways(int n)
{
    if (n <= 1)
    {
        return 1; // Same base case as above; also avoids creating an array of negative size
    }

    long[] memo = new long[n + 1]; // memo[k] = ways to reach step k (0 means "not calculated yet")
    return Climb(n);

    long Climb(int k)
    {
        if (k <= 1)
        {
            return 1;
        }
        if (memo[k] != 0)
        {
            return memo[k]; // Already calculated: reuse it
        }
        memo[k] = Climb(k - 1) + Climb(k - 2); // Calculate once and store it
        return memo[k];
    }
}
*/

/*
// Approach 3: loop, building up from the bottom - O(n) time, O(1) memory
// Only the last two answers are needed, so keep two variables instead of an array.
long Ways(int n)
{
    if (n <= 1)
    {
        return 1;
    }

    long prev2 = 1; // ways(0)
    long prev1 = 1; // ways(1)

    for (int step = 2; step <= n; step++)
    {
        long current = prev1 + prev2; // ways(step) = ways(step - 1) + ways(step - 2)
        prev2 = prev1;                // shift prev2 first, before prev1 is overwritten
        prev1 = current;
    }

    return prev1;
}
*/

