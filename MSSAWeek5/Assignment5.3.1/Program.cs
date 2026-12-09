/*
1. You have a long flowerbed in which some of the plots are planted, and some are not. However, flowers cannot be planted in adjacent plots.

Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, and an integer n, return true if n new flowers can be planted in the flowerbed without violating the no-adjacent-flowers rule and false otherwise.

Example 1:

Input: flowerbed = [1,0,0,0,1], n = 1

Output: true

Example 2:

Input: flowerbed = [1,0,0,0,1], n = 2

Output: false

*/

Console.Write("Enter the flowerbed as a comma-separated list of 0s and 1s: ");
string input = Console.ReadLine() ?? ""; // Handle null input by providing a default empty string
int[] flowerbed = input.Split(',').Select(int.Parse).ToArray();

Console.Write("Enter the number of flowers to plant: ");
string nInput = Console.ReadLine() ?? "";
int n = int.Parse(nInput);

Console.WriteLine(CanPlaceFlowers(flowerbed, n));

bool CanPlaceFlowers(int[] flowerbed, int n)
{
  int count = 0;

  for (int i = 0; i < flowerbed.Length; i++)
  {
    bool leftEmpty = (i == 0) || (flowerbed[i - 1] == 0);
    bool rightEmpty = (i == flowerbed.Length - 1) || (flowerbed[i + 1] == 0);

    if (flowerbed[i] == 0 && leftEmpty && rightEmpty)
    {
      flowerbed[i] = 1;
      count++;
    }
  }
  return count >= n;
}
