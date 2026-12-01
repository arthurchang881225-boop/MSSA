namespace Calculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnDivide = new Button();
            txtResult = new TextBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtNumber1
            // 
            txtNumber1.Location = new Point(20, 20);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.PlaceholderText = "First number";
            txtNumber1.Size = new Size(280, 23);
            txtNumber1.TabIndex = 0;
            // 
            // txtNumber2
            // 
            txtNumber2.Location = new Point(20, 55);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.PlaceholderText = "Second number";
            txtNumber2.Size = new Size(280, 23);
            txtNumber2.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 14F);
            btnAdd.Location = new Point(20, 95);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(64, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            btnSubtract.Font = new Font("Segoe UI", 14F);
            btnSubtract.Location = new Point(92, 95);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(64, 40);
            btnSubtract.TabIndex = 3;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 14F);
            btnMultiply.Location = new Point(164, 95);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(64, 40);
            btnMultiply.TabIndex = 4;
            btnMultiply.Text = "×";
            btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            btnDivide.Font = new Font("Segoe UI", 14F);
            btnDivide.Location = new Point(236, 95);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(64, 40);
            btnDivide.TabIndex = 5;
            btnDivide.Text = "÷";
            btnDivide.UseVisualStyleBackColor = true;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Segoe UI", 12F);
            txtResult.Location = new Point(20, 150);
            txtResult.Name = "txtResult";
            txtResult.PlaceholderText = "Result";
            txtResult.ReadOnly = true;
            txtResult.Size = new Size(280, 29);
            txtResult.TabIndex = 6;
            txtResult.TabStop = false;
            txtResult.TextAlign = HorizontalAlignment.Right;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(20, 195);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(280, 35);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 250);
            Controls.Add(btnClear);
            Controls.Add(txtResult);
            Controls.Add(btnDivide);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnDivide;
        private TextBox txtResult;
        private Button btnClear;
    }
}