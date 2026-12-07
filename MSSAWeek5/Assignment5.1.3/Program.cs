/*
3. Given an integer array nums, return true if any value appears at least twice in the array, and return false if every element is distinct.

Example 1:

Input: nums = [1,2,3,1]

Output: true

Example 2:

Input: nums = [1,2,3,4]

Output: false

Example 3:

Input: nums = [1,1,1,3,3,4,3,2,4,2]

Output: true

*/


// TODO: write your solution here


Console.Write("Input the number of elements to be stored in the array: ");
int numElements = int.Parse(Console.ReadLine());
int[] nums = new int[numElements];

Console.WriteLine("Input the elements of the array:");
for (int i = 0; i < numElements; i++)
{
    nums[i] = int.Parse(Console.ReadLine());
}

bool result = ContainsDuplicate(nums);
Console.WriteLine($"Output: {result}");

bool ContainsDuplicate(int[] nums)
{
    HashSet<int> seen = new HashSet<int>();

    foreach (int num in nums)
    {
        if (seen.Contains(num))
        {
            return true; // Duplicate found
        }
        seen.Add(num);
    }

    return false; // No duplicates found
}

/*
// Option 1b: HashSet with the Add() shortcut
// Add() returns false if the value is already in the set, so one call checks and inserts
bool ContainsDuplicate(int[] nums)
{
    HashSet<int> seen = new HashSet<int>();

    foreach (int num in nums)
    {
        if (!seen.Add(num))
        {
            return true;
        }
    }

    return false;
}
*/

/*
// Option 2: brute force, compare every pair - O(n^2)
bool ContainsDuplicate(int[] nums)
{
    for (int i = 0; i < nums.Length; i++)
    {
        // Start j at i + 1 so we never compare an element with itself
        for (int j = i + 1; j < nums.Length; j++)
        {
            if (nums[i] == nums[j])
            {
                return true;
            }
        }
    }

    return false;
}
*/

/*
// Option 3: sort a copy, then duplicates end up next to each other - O(n log n)
bool ContainsDuplicate(int[] nums)
{
    int[] sorted = (int[])nums.Clone(); // copy so the original array isn't reordered
    Array.Sort(sorted);

    for (int i = 0; i < sorted.Length - 1; i++)
    {
        if (sorted[i] == sorted[i + 1])
        {
            return true;
        }
    }

    return false;
}
*/

/*
// Option 4: one-liner - a HashSet drops duplicates, so a smaller set means something repeated
bool ContainsDuplicate(int[] nums)
{
    return new HashSet<int>(nums).Count < nums.Length;
    // LINQ equivalent: return nums.Distinct().Count() < nums.Length;
}
*/