/*
3. Write a program in C# Sharp to print all unique elements in an array.

Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 1
element - 1 : 5
element - 2 : 1

Expected Output :
The unique elements found in the array are :
5

*/

Console.Write("Input the number of elements to be stored in the array : ");
int n = int.Parse(Console.ReadLine()!);

int[] arr = new int[n];
Console.WriteLine($"Input {n} elements in the array :");
for (int i = 0; i < n; i++)
{
    Console.Write($"element - {i} : ");
    arr[i] = int.Parse(Console.ReadLine()!);
}

Console.WriteLine("The unique elements found in the array are :");
foreach (int x in arr.Where(item => arr.Count(y => y == item) == 1))
    Console.WriteLine(x);
