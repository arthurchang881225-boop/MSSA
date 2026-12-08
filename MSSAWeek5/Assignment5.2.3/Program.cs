/*
3. Write a program in C# Sharp to print numbers from n to 1 using recursion.

Test Data :
How many numbers to print : 10

Expected Output :
10 9 8 7 6 5 4 3 2 1

*/


// TODO: write your solution here

Console.Write("How many numbers to print: ");
int n = int.Parse(Console.ReadLine());
PrintNaturalNumbers(n);
Console.WriteLine(); // Move to the next line after printing all numbers

void PrintNaturalNumbers(int n)
{
    if (n <= 0)
    {
        return; // Base case: if n is less than or equal to 0, return
    }
    Console.Write(n + " "); // Print the current number before the recursive call
    PrintNaturalNumbers(n - 1);
}