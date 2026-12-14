/*
3. Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.

Note that you must do this in-place without making a copy of the array.

Example 1:

Input: nums = [0,1,0,3,12]

Output: [1,3,12,0,0]

Example 2:

Input: nums = [0]

Output: [0]

*/


// Two pointers, single pass (swap)
// lastNonZeroFoundAt = the slot where the next non-zero should go.
// Swapping each non-zero into that slot pushes zeros toward the back,
// so no cleanup loop is needed.

int[] nums = [ 0, 1, 0, 3, 12 ];
int lastNonZeroFoundAt = 0;
for (int i = 0; i < nums.Length; i++)
{
    if (nums[i] != 0)
    {
        (nums[lastNonZeroFoundAt], nums[i]) = (nums[i], nums[lastNonZeroFoundAt]);

        // Same swap using a temp variable:
        // int temp = nums[i];
        // nums[i] = nums[lastNonZeroFoundAt];
        // nums[lastNonZeroFoundAt] = temp;

        lastNonZeroFoundAt++;
    }
}

Console.WriteLine(string.Join(",", nums));

