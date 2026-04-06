// Auto-generated designer code — defines all UI controls and their layout.
// You can either paste this manually or recreate it in the Visual Studio Designer.

namespace CalculatorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ─── Control Declarations ──────────────────────────────────────────
        private System.Windows.Forms.TextBox txtDisplay;

        // Row 0 — Utility buttons
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnNegate;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnDivide;

        // Row 1
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnMultiply;

        // Row 2
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnSubtract;

        // Row 3
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnAdd;

        // Row 4
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.Button btnBackspace;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ─── Color Palette ─────────────────────────────────────────────
            var darkBg     = System.Drawing.Color.FromArgb(30, 30, 30);
            var displayBg  = System.Drawing.Color.FromArgb(20, 20, 20);
            var numBtn     = System.Drawing.Color.FromArgb(55, 55, 55);
            var opBtn      = System.Drawing.Color.FromArgb(255, 159, 10);   // Orange
            var utilBtn    = System.Drawing.Color.FromArgb(80, 80, 80);
            var textColor  = System.Drawing.Color.White;
            var opText     = System.Drawing.Color.White;
            var displayFont = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Regular);
            var btnFont     = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular);
            var btnSize     = new System.Drawing.Size(80, 70);

            // ─── Form Setup ────────────────────────────────────────────────
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(380, 580);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = darkBg;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // ─── Display TextBox ───────────────────────────────────────────
            txtDisplay = new System.Windows.Forms.TextBox
            {
                Text        = "0",
                ReadOnly    = true,
                TextAlign   = System.Windows.Forms.HorizontalAlignment.Right,
                BackColor   = displayBg,
                ForeColor   = textColor,
                Font        = displayFont,
                BorderStyle = System.Windows.Forms.BorderStyle.None,
                Location    = new System.Drawing.Point(10, 15),
                Size        = new System.Drawing.Size(345, 80)
            };

            // ─── Helper: Create Button ─────────────────────────────────────
            System.Windows.Forms.Button MakeButton(
                string text, int x, int y,
                System.Drawing.Color bg, System.Drawing.Color fg,
                System.EventHandler handler,
                int width = 80)
            {
                var btn = new System.Windows.Forms.Button
                {
                    Text      = text,
                    Location  = new System.Drawing.Point(x, y),
                    Size      = new System.Drawing.Size(width, 70),
                    BackColor = bg,
                    ForeColor = fg,
                    Font      = btnFont,
                    FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                    Cursor    = System.Windows.Forms.Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 60, 60);
                btn.Click += handler;

                // Hover effect — lighten on hover
                btn.MouseEnter += (s, e) =>
                    ((System.Windows.Forms.Button)s).BackColor =
                        System.Drawing.Color.FromArgb(
                            Math.Min(bg.R + 30, 255),
                            Math.Min(bg.G + 30, 255),
                            Math.Min(bg.B + 30, 255));
                btn.MouseLeave += (s, e) =>
                    ((System.Windows.Forms.Button)s).BackColor = bg;

                return btn;
            }

            // ─── Row 0: Utility Buttons (y=110) ───────────────────────────
            int y0 = 110;
            btnClear     = MakeButton("C",   10,  y0, utilBtn, textColor, btnClear_Click);
            btnNegate    = MakeButton("+/-", 95,  y0, utilBtn, textColor, btnNegate_Click);
            btnPercent   = MakeButton("%",   180, y0, utilBtn, textColor, btnPercent_Click);
            btnDivide    = MakeButton("÷",   265, y0, opBtn,   opText,    OperatorButton_Click);
            btnDivide.Tag = "/";

            // ─── Row 1: 7 8 9 × (y=190) ───────────────────────────────────
            int y1 = 190;
            btn7         = MakeButton("7",   10,  y1, numBtn, textColor, NumberButton_Click);
            btn8         = MakeButton("8",   95,  y1, numBtn, textColor, NumberButton_Click);
            btn9         = MakeButton("9",   180, y1, numBtn, textColor, NumberButton_Click);
            btnMultiply  = MakeButton("×",   265, y1, opBtn,  opText,    OperatorButton_Click);
            btnMultiply.Tag = "*";

            // ─── Row 2: 4 5 6 − (y=270) ───────────────────────────────────
            int y2 = 270;
            btn4         = MakeButton("4",   10,  y2, numBtn, textColor, NumberButton_Click);
            btn5         = MakeButton("5",   95,  y2, numBtn, textColor, NumberButton_Click);
            btn6         = MakeButton("6",   180, y2, numBtn, textColor, NumberButton_Click);
            btnSubtract  = MakeButton("−",   265, y2, opBtn,  opText,    OperatorButton_Click);
            btnSubtract.Tag = "-";

            // ─── Row 3: 1 2 3 + (y=350) ───────────────────────────────────
            int y3 = 350;
            btn1         = MakeButton("1",   10,  y3, numBtn, textColor, NumberButton_Click);
            btn2         = MakeButton("2",   95,  y3, numBtn, textColor, NumberButton_Click);
            btn3         = MakeButton("3",   180, y3, numBtn, textColor, NumberButton_Click);
            btnAdd       = MakeButton("+",   265, y3, opBtn,  opText,    OperatorButton_Click);
            btnAdd.Tag   = "+";

            // ─── Row 4: 0 (wide) . ⌫ = (y=430) ───────────────────────────
            int y4 = 430;
            btn0         = MakeButton("0",   10,  y4, numBtn, textColor, NumberButton_Click, 165);
            btnDecimal   = MakeButton(".",   180, y4, numBtn, textColor, btnDecimal_Click);
            btnBackspace = MakeButton("⌫",   265, y4, numBtn, textColor, btnBackspace_Click);

            // Row 5 — Equals spans full width (y=510)
            btnEquals    = MakeButton("=",   10,  510, opBtn, opText,   btnEquals_Click, 340);

            // ─── Add all controls to the form ─────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                txtDisplay,
                btnClear, btnNegate, btnPercent, btnDivide,
                btn7, btn8, btn9, btnMultiply,
                btn4, btn5, btn6, btnSubtract,
                btn1, btn2, btn3, btnAdd,
                btn0, btnDecimal, btnBackspace,
                btnEquals
            });

            // ─── Fix operator button text vs operator symbol used in switch ─
            // The Tag property carries the actual operator character
            btnDivide.Click   -= OperatorButton_Click;
            btnMultiply.Click -= OperatorButton_Click;
            btnSubtract.Click -= OperatorButton_Click;
            btnAdd.Click      -= OperatorButton_Click;

            btnDivide.Click   += (s, e) => { var b = (System.Windows.Forms.Button)s; b.Text = "÷"; _operator = "/";  _firstOperand = double.Parse(txtDisplay.Text); _isOperatorClicked = true; };
            btnMultiply.Click += (s, e) => { var b = (System.Windows.Forms.Button)s; b.Text = "×"; _operator = "*";  _firstOperand = double.Parse(txtDisplay.Text); _isOperatorClicked = true; };
            btnSubtract.Click += (s, e) => { var b = (System.Windows.Forms.Button)s; b.Text = "−"; _operator = "-";  _firstOperand = double.Parse(txtDisplay.Text); _isOperatorClicked = true; };
            btnAdd.Click      += (s, e) => { var b = (System.Windows.Forms.Button)s; b.Text = "+"; _operator = "+";  _firstOperand = double.Parse(txtDisplay.Text); _isOperatorClicked = true; };
        }
    }
}