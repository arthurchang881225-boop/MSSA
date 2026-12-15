/*
2. Given an integer array nums, return an array answer such that answer[i] is equal to the product of all the elements of nums except nums[i].

The product of any prefix or suffix of nums is guaranteed to fit in a 32-bit integer.

You must write an algorithm that runs in O(n) time and without using the division operation.

Example 1:

Input: nums = [1,2,3,4]

Output: [24,12,8,6]

Example 2:

Input: nums = [-1,1,0,-3,3]

Output: [0,0,9,0,0]

*/
// Brute force approach (O(n^2) time complexity)


//int[] nums = [ 1, 2, 3, 4 ];
//int[] answer = new int[nums.Length];
// for (int i = 0; i < nums.Length; i++)
// {
//     int product = 1;
//     for (int j = 0; j < nums.Length; j++)
//     {
//         if (i != j)
//         {
//             product = product * nums[j];
//         }
//     }
//     answer[i] = product;
// }
// Console.WriteLine(string.Join(",", answer));

// select an index i, then the product of all elements except nums[i] is equal to the product of all elements to the left of i multiplied by the product of all elements to the right of i.
//Prefix and suffix products approach (O(n) time complexity)

int[] nums = [1,2,3,4];
int[] leftProducts = new int[nums.Length];
int[] rightProducts = new int[nums.Length];
for (int i = 0; i < nums.Length; i++)
{
    leftProducts[i] = (i == 0) ? 1 : leftProducts[i - 1] * nums[i - 1];
}
for (int i = nums.Length - 1; i >= 0; i--)
{
    rightProducts[i] = (i == nums.Length - 1) ? 1 : rightProducts[i + 1] * nums[i + 1];
}

int[] answer = new int[nums.Length];
for (int i = 0; i < nums.Length; i++)
{
    answer[i] = leftProducts[i] * rightProducts[i];
}
Console.WriteLine(string.Join(",", answer));