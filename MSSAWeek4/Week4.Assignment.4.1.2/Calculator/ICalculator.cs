using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator;

// The contract: any calculator must have these four methods
public interface ICalculator
{
    decimal Add(decimal a, decimal b);
    decimal Subtract(decimal a, decimal b);
    decimal Multiply(decimal a, decimal b);
    decimal Divide(decimal a, decimal b);
}
