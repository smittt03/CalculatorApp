// Main calculator logic — all button click events and computation handled here.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        // ─── State Variables ───────────────────────────────────────────────
        private double _firstOperand = 0;       // Stores the first number
        private double _secondOperand = 0;      // Stores the second number
        private string _operator = string.Empty; // Current operator (+, -, *, /)
        private bool _isOperatorClicked = false; // Tracks if an operator was just clicked
        private bool _isResultDisplayed = false; // Tracks if result was just shown

        // ──────────────────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
        }

        // ─── Number Button Click Handler ───────────────────────────────────
        // Shared by all digit buttons (0–9)
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // If result was just displayed or operator was just clicked,
            // start fresh input instead of appending
            if (_isResultDisplayed || _isOperatorClicked)
            {
                txtDisplay.Text = string.Empty;
                _isOperatorClicked = false;
                _isResultDisplayed = false;
            }

            // Prevent multiple leading zeros (e.g., "007")
            if (txtDisplay.Text == "0")
                txtDisplay.Text = btn.Text;
            else
                txtDisplay.Text += btn.Text;
        }

        // ─── Decimal Button Click Handler ──────────────────────────────────
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (_isOperatorClicked || _isResultDisplayed)
            {
                txtDisplay.Text = "0";
                _isOperatorClicked = false;
                _isResultDisplayed = false;
            }

            // Only add decimal if one doesn't already exist
            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }

        // ─── Operator Button Click Handler ─────────────────────────────────
        // Shared by +, -, *, /
        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // If a previous result exists and a new operator is pressed,
            // allow chaining (e.g., 5 + 3 = 8, then * 2 = 16)
            if (!string.IsNullOrEmpty(_operator) && !_isOperatorClicked)
            {
                CalculateResult();
            }

            _firstOperand = double.Parse(txtDisplay.Text);
            _operator = btn.Text;
            _isOperatorClicked = true;
            _isResultDisplayed = false;
        }

        // ─── Equals Button Click Handler ───────────────────────────────────
        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_operator)) return;

            CalculateResult();
            _operator = string.Empty; // Clear operator after computing result
            _isResultDisplayed = true;
        }

        // ─── Core Calculation Logic ────────────────────────────────────────
        private void CalculateResult()
        {
            if (!double.TryParse(txtDisplay.Text, out _secondOperand))
                return;

            double result = 0;

            try
            {
                switch (_operator)
                {
                    case "+":
                        result = _firstOperand + _secondOperand;
                        break;
                    case "-":
                        result = _firstOperand - _secondOperand;
                        break;
                    case "*":
                    case "×":
                        result = _firstOperand * _secondOperand;
                        break;
                    case "/":
                    case "÷":
                        // Handle division by zero gracefully
                        if (_secondOperand == 0)
                        {
                            txtDisplay.Text = "Error: Div/0";
                            _operator = string.Empty;
                            _isOperatorClicked = false;
                            return;
                        }
                        result = _firstOperand / _secondOperand;
                        break;
                }

                // Format result: remove unnecessary decimals (e.g., 4.0 → 4)
                txtDisplay.Text = result % 1 == 0
                    ? ((long)result).ToString()
                    : result.ToString("G10"); // Up to 10 significant digits

                _firstOperand = result;
            }
            catch (Exception ex)
            {
                txtDisplay.Text = "Error";
                Console.WriteLine($"Calculation error: {ex.Message}");
            }
        }

        // ─── Clear Button (C) ──────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            _firstOperand = 0;
            _secondOperand = 0;
            _operator = string.Empty;
            _isOperatorClicked = false;
            _isResultDisplayed = false;
        }

        // ─── Backspace / Delete Button ─────────────────────────────────────
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            // Don't backspace into an error message or result
            if (_isResultDisplayed || txtDisplay.Text == "Error: Div/0")
            {
                txtDisplay.Text = "0";
                _isResultDisplayed = false;
                return;
            }

            if (txtDisplay.Text.Length > 1)
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            else
                txtDisplay.Text = "0"; // Reset to 0 if only one digit left
        }

        // ─── Negate Button (+/-) ───────────────────────────────────────────
        private void btnNegate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
                txtDisplay.Text = (val * -1).ToString();
        }

        // ─── Percent Button (%) ────────────────────────────────────────────
        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
                txtDisplay.Text = (val / 100).ToString();
        }

        // ─── Keyboard Support ──────────────────────────────────────────────
       protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
      {
         switch (keyData)
         {
             case Keys.D0: case Keys.NumPad0: NumberButton_Click(btn0, EventArgs.Empty); return true;
             case Keys.D1: case Keys.NumPad1: NumberButton_Click(btn1, EventArgs.Empty); return true;
             case Keys.D2: case Keys.NumPad2: NumberButton_Click(btn2, EventArgs.Empty); return true;
             case Keys.D3: case Keys.NumPad3: NumberButton_Click(btn3, EventArgs.Empty); return true;
             case Keys.D4: case Keys.NumPad4: NumberButton_Click(btn4, EventArgs.Empty); return true;
             case Keys.D5: case Keys.NumPad5: NumberButton_Click(btn5, EventArgs.Empty); return true;
             case Keys.D6: case Keys.NumPad6: NumberButton_Click(btn6, EventArgs.Empty); return true;
             case Keys.D7: case Keys.NumPad7: NumberButton_Click(btn7, EventArgs.Empty); return true;
             case Keys.D8: case Keys.NumPad8: NumberButton_Click(btn8, EventArgs.Empty); return true;
             case Keys.D9: case Keys.NumPad9: NumberButton_Click(btn9, EventArgs.Empty); return true;
             case Keys.Add:      OperatorButton_Click(btnAdd, EventArgs.Empty); return true;
             case Keys.Subtract: OperatorButton_Click(btnSubtract, EventArgs.Empty); return true;
             case Keys.Multiply: OperatorButton_Click(btnMultiply, EventArgs.Empty); return true;
             case Keys.Divide:   OperatorButton_Click(btnDivide, EventArgs.Empty); return true;

             // ✅ FIX: Keys.Enter and Keys.Return are both value 13 — only use one
             case Keys.Return:
              btnEquals_Click(btnEquals, EventArgs.Empty); return true;

             case Keys.Back:
              btnBackspace_Click(btnBackspace, EventArgs.Empty); return true;

             case Keys.Escape:
              btnClear_Click(btnClear, EventArgs.Empty); return true;

             case Keys.Decimal:
             case Keys.OemPeriod:
             btnDecimal_Click(btnDecimal, EventArgs.Empty); return true;
            }
           return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}