/*
2. Write a program in C# Sharp to print the first n natural number using recursion.

Test Data :
How many numbers to print : 10

Expected Output :
1 2 3 4 5 6 7 8 9 10

*/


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

    PrintNaturalNumbers(n - 1); // Recursive call with n-1, calls the function again with a decremented value of n, and continues until it reaches the base case (n <= 0). This builds up the call stack, and once the base case is reached, the function starts returning back through the call stack.
    Console.Write(n + " "); // Print the current number after the recursive call

}