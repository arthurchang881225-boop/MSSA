namespace Calculator;

public partial class Form1 : Form
{
    // Typed as the INTERFACE: the form only knows "something that can calculate"
    private readonly ICalculator _calculator = new Math();

    public Form1()
    {
        InitializeComponent();

        // Each button passes the matching interface method to Calculate
        btnAdd.Click += (_, _) => Calculate(_calculator.Add);
        btnSubtract.Click += (_, _) => Calculate(_calculator.Subtract);
        btnMultiply.Click += (_, _) => Calculate(_calculator.Multiply);
        btnDivide.Click += (_, _) => Calculate(_calculator.Divide);
        btnClear.Click += (_, _) => ClearAll();
    }

    // One method handles all four buttons; "operation" is whichever method was passed in
    private void Calculate(Func<decimal, decimal, decimal> operation)
    {
        if (!decimal.TryParse(txtNumber1.Text, out var first) ||
            !decimal.TryParse(txtNumber2.Text, out var second))
        {
            MessageBox.Show("Please enter two valid numbers.", "Invalid input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            decimal result = operation(first, second);
            txtResult.Text = result.ToString("0.##########");   // drops trailing zeros
        }
        catch (DivideByZeroException)
        {
            MessageBox.Show("You can't divide by zero.", "Math error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (OverflowException)
        {
            MessageBox.Show("That number is too large.", "Math error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearAll()
    {
        txtNumber1.Clear();
        txtNumber2.Clear();
        txtResult.Clear();
        txtNumber1.Focus();
    }
}