/*
1. Write a program in C# Sharp to calculate and print the Electricity bill of a given customer. The
customer id, name and unit consumed by the user should be taken from the keyboard and display the total amount to pay to the customer. The charges are as follows: (you may change the charge sheet values)

  Unit                                          Charge/unit
  upto 199                                      @1.20
  200 and above but less than 400               @1.50
  400 and above but less than 600               @1.80
  600 and above                                 @2.00

If bill exceeds $400 then a surcharge of 15% will be charged.

Test Data :
1001
James
800

Expected Output :
Customer IDNO :1001
Customer Name :James
unit Consumed :800
Amount Charges @$ 2.00 per unit : 1600.00
Surcharge Amount : 240.00
Net Amount Paid By the Customer : 1840.00

*/


Console.WriteLine("Please input your customer ID");
int customerID = int.Parse(Console.ReadLine());

Console.WriteLine("Please input your First Name");
string customerName = Console.ReadLine();

Console.WriteLine("Please input your unit consumption");
int unitConsumed = int.Parse(Console.ReadLine());


double chargePerUnit = 0;

switch(unitConsumed)
{
  case > 0 and < 200:
    chargePerUnit = 1.2;
    break;
  case >= 200 and < 400:
    chargePerUnit = 1.5;
    break;
  case >= 400 and < 600:
    chargePerUnit = 1.8;
    break;
  case >= 600:
    chargePerUnit = 2;
    break;
  default:
    Console.WriteLine("Input error, please input positive unit");
    return;
}


double amountCharges = chargePerUnit*unitConsumed;
double surchargeAmount = amountCharges > 400? amountCharges * .15 : 0;
double totalAmount = amountCharges + surchargeAmount;

Console.WriteLine($"Customer IDNO: {customerID}");
Console.WriteLine($"Customer Name: {customerName}");
Console.WriteLine($"Unit Consumed: {unitConsumed}");
Console.WriteLine($"Amount Charges @$ {chargePerUnit} per unit : {amountCharges :F2}");
Console.WriteLine($"Surcharge Amount: {surchargeAmount :F2}");
Console.WriteLine($"Net Amount Paid By the Customer: {totalAmount :F2}");
