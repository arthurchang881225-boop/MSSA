/*
2. Write a program in C# Sharp to count the frequency of each element of an array.

Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43

Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times

*/

Console.Write("Input the number of elements to be stored in the array: ");
int numElements = int.Parse(Console.ReadLine());

int [] arr = new int [numElements];
int [] freq = new int[numElements];

Console.WriteLine($"Input {numElements} elements in the array: ");
for (int i = 0; i < numElements; i++)
{
  Console.Write($"element - {i}:");
  arr[i] = int.Parse(Console.ReadLine());
} 

for(int i = 0; i < numElements; i++)
{
  if (freq[i]== -1)
  {
    continue;
  }

  int count = 1;
  for(int j = i + 1; j < numElements; j++)
  {
    if (arr[j] == arr[i])
    {
      count++;
      freq[j] = -1;
    }
  }
  freq[i] = count;
}

Console.WriteLine("Frequency of all elements of array:");
for (int i = 0; i < numElements; i++)
{
  if (freq[i] != -1)
  Console.WriteLine($"{arr[i]} occurs {freq[i]} times");
}

/*
// LINQ version
Console.Write("Input the number of elements to be stored in the array: ");
int n = int.Parse(Console.ReadLine()!);

int[] arr = new int[n];
Console.WriteLine($"Input {n} elements in the array: ");
for (int i = 0; i < n; i++)
{
  Console.Write($"element - {i}: ");
  arr[i] = int.Parse(Console.ReadLine()!);
}

Console.WriteLine("Frequency of all elements of array:");
foreach (var group in arr.GroupBy(x => x))
  Console.WriteLine($"{group.Key} occurs {group.Count()} times");
*/
