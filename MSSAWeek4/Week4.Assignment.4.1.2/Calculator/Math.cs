using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

// Implements every method the ICalculator contract requires
public class Math : ICalculator
{
    public decimal Add(decimal a, decimal b) => a + b;
    public decimal Subtract(decimal a, decimal b) => a - b;
    public decimal Multiply(decimal a, decimal b) => a * b;

    public decimal Divide(decimal a, decimal b) =>
        b == 0 ? throw new DivideByZeroException() : a / b;
}
