/*
1. Write a program in C# Sharp to display the individual digits of a given number using recursion.

Test Data :
Input any number : 1234

Expected Output :
The digits in the number 1234 are : 1 2 3 4

*/



Console.Write("Input any number: ");
int number = int.TryParse(Console.ReadLine(), out int parsedNumber) ? parsedNumber : 0; // Default to 0 if input is invalid
Console.Write($"The digits in the number {number} are: ");
if (number == 0)
{
    Console.Write("0");
}
DisplayDigits(number);
Console.WriteLine(); // Move to the next line after displaying digits



void DisplayDigits(int n)
{
    if (n == 0)
    {
        return;
    }
    
    DisplayDigits(n / 10);
    Console.Write(Math.Abs(n % 10) + " ");
}
