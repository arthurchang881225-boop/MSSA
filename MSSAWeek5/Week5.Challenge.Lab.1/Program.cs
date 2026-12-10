/*
1. Given a non-empty array of integers nums, every element appears twice except for one. Find that single one.

Example 1:

Input: nums = [2,2,1]

Output: 1

Example 2:

Input: nums = [4,1,2,1,2]

Output: 4

Example 3:

Input: nums = [1]

Output: 1

*/

Console.Write("Input the size of the array: ");
if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
{
    Console.WriteLine("Please enter a positive whole number for the size.");
    return;
}
int[] nums = new int[size];

Console.WriteLine("Input elements in the array:");
for (int i = 0; i < size; i++)
{
    Console.Write($"element - [{i}] : ");
    nums[i] = int.TryParse(Console.ReadLine(), out int parsedElement) ? parsedElement : 0; // Default to 0 if input is invalid
}

// XOR every element together: pairs cancel out (x ^ x = 0),
// and 0 ^ single = single, so only the unpaired number is left.
int single = 0;
for (int i = 0; i < size; i++)
{
    single ^= nums[i];
}
Console.WriteLine($"The single number is: {single}");


// ============================================================================
// OTHER APPROACHES
// Each one is a drop-in replacement for the XOR block above (from
// "int single = 0;" through the Console.WriteLine). To try one, comment out
// the XOR block and uncomment the approach you want.
// ============================================================================


// ----------------------------------------------------------------------------
// Approach 1: Brute force (count each number)
// For every number, scan the whole array and count how many times it appears.
// The one with a count of 1 is the answer.
// Time: O(n^2), nested loops   Extra memory: O(1)
// ----------------------------------------------------------------------------
// int single = 0;
// for (int i = 0; i < size; i++)
// {
//     int count = 0;
//     for (int j = 0; j < size; j++)
//     {
//         if (nums[j] == nums[i])
//         {
//             count++;
//         }
//     }
//
//     if (count == 1)
//     {
//         single = nums[i];
//         break; // found it, stop looking
//     }
// }
// Console.WriteLine($"The single number is: {single}");


// ----------------------------------------------------------------------------
// Approach 2a: Dictionary (count everything in one pass)
// Go through the array once, keeping a count for each number.
// Then find the entry whose count is 1.
// Time: O(n)   Extra memory: O(n), the dictionary
// ----------------------------------------------------------------------------
// var counts = new Dictionary<int, int>();
// foreach (int n in nums)
// {
//     // GetValueOrDefault returns 0 the first time we see n
//     counts[n] = counts.GetValueOrDefault(n) + 1;
// }
//
// int single = 0;
// foreach (var pair in counts)
// {
//     if (pair.Value == 1)
//     {
//         single = pair.Key;
//         break;
//     }
// }
// Console.WriteLine($"The single number is: {single}");


// ----------------------------------------------------------------------------
// Approach 2b: HashSet (add on first sighting, remove on second)
// A pair gets added and then removed, so only the single number is left.
// HashSet.Add returns false if the item is already there.
// Time: O(n)   Extra memory: O(n), the set
// ----------------------------------------------------------------------------
// var seen = new HashSet<int>();
// foreach (int n in nums)
// {
//     if (!seen.Add(n))   // already in the set, so this is its pair
//     {
//         seen.Remove(n);
//     }
// }
//
// int single = 0;
// foreach (int n in seen) // only one item is left
// {
//     single = n;
// }
// Console.WriteLine($"The single number is: {single}");


// ----------------------------------------------------------------------------
// Approach 3: Sort, then check pairs
// After sorting, pairs sit next to each other: [1,1,2,2,4].
// Step through 2 at a time; the first pair that doesn't match starts with
// the single number. If every pair matches, the single is the last element.
// Time: O(n log n), the sort   Extra memory: O(n), the sorted copy
// (Array.Sort(nums) without a copy would be O(1) but changes the original.)
// ----------------------------------------------------------------------------
// int[] sorted = (int[])nums.Clone(); // copy so the original order is kept
// Array.Sort(sorted);
//
// int single = sorted[sorted.Length - 1]; // default: the last element
// for (int i = 0; i < sorted.Length - 1; i += 2)
// {
//     if (sorted[i] != sorted[i + 1])
//     {
//         single = sorted[i];
//         break;
//     }
// }
// Console.WriteLine($"The single number is: {single}");
