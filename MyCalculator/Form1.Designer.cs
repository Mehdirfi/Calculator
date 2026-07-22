namespace MyCalculator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlDisplay = new System.Windows.Forms.Panel();
            this.grpKeypad = new System.Windows.Forms.GroupBox();
            this.btnLog = new System.Windows.Forms.Button();
            this.btnLn = new System.Windows.Forms.Button();
            this.btnFactorial = new System.Windows.Forms.Button();
            this.btnSqrt = new System.Windows.Forms.Button();
            this.btnAbs = new System.Windows.Forms.Button();
            this.btnSquare = new System.Windows.Forms.Button();
            this.btnReciprocal = new System.Windows.Forms.Button();
            this.btnPower = new System.Windows.Forms.Button();
            this.btnSign = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnDot = new System.Windows.Forms.Button();
            this.btnEqual = new System.Windows.Forms.Button();
            this.btnPlus = new System.Windows.Forms.Button();
            this.btnMinus = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.grpDisplay = new System.Windows.Forms.GroupBox();
            this.lblline = new System.Windows.Forms.Label();
            this.pnlDisplay.SuspendLayout();
            this.grpKeypad.SuspendLayout();
            this.grpDisplay.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtDisplay
            // 
            this.txtDisplay.BackColor = System.Drawing.Color.White;
            this.txtDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplay.Location = new System.Drawing.Point(0, 0);
            this.txtDisplay.Margin = new System.Windows.Forms.Padding(0);
            this.txtDisplay.Multiline = true;
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDisplay.Size = new System.Drawing.Size(671, 57);
            this.txtDisplay.TabIndex = 0;
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDisplay.TextChanged += new System.EventHandler(this.txtDisplay_TextChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Snow;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(0, 57);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblStatus.Size = new System.Drawing.Size(671, 33);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlDisplay
            // 
            this.pnlDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDisplay.BackColor = System.Drawing.Color.White;
            this.pnlDisplay.Controls.Add(this.txtDisplay);
            this.pnlDisplay.Controls.Add(this.lblStatus);
            this.pnlDisplay.Location = new System.Drawing.Point(0, 38);
            this.pnlDisplay.Name = "pnlDisplay";
            this.pnlDisplay.Size = new System.Drawing.Size(671, 90);
            this.pnlDisplay.TabIndex = 2;
            // 
            // grpKeypad
            // 
            this.grpKeypad.Controls.Add(this.btnLog);
            this.grpKeypad.Controls.Add(this.btnLn);
            this.grpKeypad.Controls.Add(this.btnFactorial);
            this.grpKeypad.Controls.Add(this.btnSqrt);
            this.grpKeypad.Controls.Add(this.btnAbs);
            this.grpKeypad.Controls.Add(this.btnSquare);
            this.grpKeypad.Controls.Add(this.btnReciprocal);
            this.grpKeypad.Controls.Add(this.btnPower);
            this.grpKeypad.Controls.Add(this.btnSign);
            this.grpKeypad.Controls.Add(this.btnClear);
            this.grpKeypad.Controls.Add(this.btn9);
            this.grpKeypad.Controls.Add(this.btn8);
            this.grpKeypad.Controls.Add(this.btn7);
            this.grpKeypad.Controls.Add(this.btn4);
            this.grpKeypad.Controls.Add(this.btn5);
            this.grpKeypad.Controls.Add(this.btn6);
            this.grpKeypad.Controls.Add(this.btn1);
            this.grpKeypad.Controls.Add(this.btn2);
            this.grpKeypad.Controls.Add(this.btn3);
            this.grpKeypad.Controls.Add(this.btn0);
            this.grpKeypad.Controls.Add(this.btnDot);
            this.grpKeypad.Controls.Add(this.btnEqual);
            this.grpKeypad.Controls.Add(this.btnPlus);
            this.grpKeypad.Controls.Add(this.btnMinus);
            this.grpKeypad.Controls.Add(this.btnMultiply);
            this.grpKeypad.Controls.Add(this.btnDivide);
            this.grpKeypad.Controls.Add(this.btnMod);
            this.grpKeypad.Controls.Add(this.btnBackspace);
            this.grpKeypad.Location = new System.Drawing.Point(22, 182);
            this.grpKeypad.Name = "grpKeypad";
            this.grpKeypad.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpKeypad.Size = new System.Drawing.Size(671, 418);
            this.grpKeypad.TabIndex = 3;
            this.grpKeypad.TabStop = false;
            this.grpKeypad.Text = "عملیات :";
            // 
            // btnLog
            // 
            this.btnLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLog.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLog.Location = new System.Drawing.Point(7, 129);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(160, 45);
            this.btnLog.TabIndex = 27;
            this.btnLog.Text = "log";
            this.btnLog.UseVisualStyleBackColor = true;
            // 
            // btnLn
            // 
            this.btnLn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLn.Location = new System.Drawing.Point(7, 78);
            this.btnLn.Name = "btnLn";
            this.btnLn.Size = new System.Drawing.Size(160, 45);
            this.btnLn.TabIndex = 26;
            this.btnLn.Text = "ln";
            this.btnLn.UseVisualStyleBackColor = true;
            // 
            // btnFactorial
            // 
            this.btnFactorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFactorial.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFactorial.Location = new System.Drawing.Point(173, 129);
            this.btnFactorial.Name = "btnFactorial";
            this.btnFactorial.Size = new System.Drawing.Size(160, 45);
            this.btnFactorial.TabIndex = 25;
            this.btnFactorial.Text = "!n";
            this.btnFactorial.UseVisualStyleBackColor = true;
            // 
            // btnSqrt
            // 
            this.btnSqrt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSqrt.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSqrt.Location = new System.Drawing.Point(173, 78);
            this.btnSqrt.Name = "btnSqrt";
            this.btnSqrt.Size = new System.Drawing.Size(160, 45);
            this.btnSqrt.TabIndex = 24;
            this.btnSqrt.Text = "x√";
            this.btnSqrt.UseVisualStyleBackColor = true;
            // 
            // btnAbs
            // 
            this.btnAbs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbs.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbs.Location = new System.Drawing.Point(339, 129);
            this.btnAbs.Name = "btnAbs";
            this.btnAbs.Size = new System.Drawing.Size(160, 45);
            this.btnAbs.TabIndex = 23;
            this.btnAbs.Text = "|x|";
            this.btnAbs.UseVisualStyleBackColor = true;
            // 
            // btnSquare
            // 
            this.btnSquare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSquare.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSquare.Location = new System.Drawing.Point(339, 78);
            this.btnSquare.Name = "btnSquare";
            this.btnSquare.Size = new System.Drawing.Size(160, 45);
            this.btnSquare.TabIndex = 22;
            this.btnSquare.Text = "x²";
            this.btnSquare.UseVisualStyleBackColor = true;
            // 
            // btnReciprocal
            // 
            this.btnReciprocal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReciprocal.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnReciprocal.Location = new System.Drawing.Point(7, 27);
            this.btnReciprocal.Name = "btnReciprocal";
            this.btnReciprocal.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnReciprocal.Size = new System.Drawing.Size(160, 45);
            this.btnReciprocal.TabIndex = 21;
            this.btnReciprocal.Text = "1/x";
            this.btnReciprocal.UseVisualStyleBackColor = true;
            // 
            // btnPower
            // 
            this.btnPower.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPower.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPower.Location = new System.Drawing.Point(173, 27);
            this.btnPower.Name = "btnPower";
            this.btnPower.Size = new System.Drawing.Size(160, 45);
            this.btnPower.TabIndex = 20;
            this.btnPower.Text = "xʸ";
            this.btnPower.UseVisualStyleBackColor = true;
            // 
            // btnSign
            // 
            this.btnSign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSign.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSign.Location = new System.Drawing.Point(339, 27);
            this.btnSign.Name = "btnSign";
            this.btnSign.Size = new System.Drawing.Size(77, 44);
            this.btnSign.TabIndex = 19;
            this.btnSign.Text = "-/+";
            this.btnSign.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(422, 26);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(77, 45);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "C";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn9.Location = new System.Drawing.Point(339, 180);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(160, 45);
            this.btn9.TabIndex = 17;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn8.Location = new System.Drawing.Point(173, 180);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(160, 45);
            this.btn8.TabIndex = 16;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn7.Location = new System.Drawing.Point(7, 180);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(160, 45);
            this.btn7.TabIndex = 15;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn4.Location = new System.Drawing.Point(7, 231);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(160, 45);
            this.btn4.TabIndex = 14;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn5.Location = new System.Drawing.Point(173, 231);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(160, 45);
            this.btn5.TabIndex = 13;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn6.Location = new System.Drawing.Point(338, 231);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(160, 45);
            this.btn6.TabIndex = 12;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            // 
            // btn1
            // 
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn1.Location = new System.Drawing.Point(7, 282);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(160, 45);
            this.btn1.TabIndex = 11;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn2.Location = new System.Drawing.Point(173, 282);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(160, 45);
            this.btn2.TabIndex = 10;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn3.Location = new System.Drawing.Point(339, 282);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(160, 45);
            this.btn3.TabIndex = 9;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn0.Location = new System.Drawing.Point(6, 333);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(326, 70);
            this.btn0.TabIndex = 8;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            // 
            // btnDot
            // 
            this.btnDot.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDot.Location = new System.Drawing.Point(338, 333);
            this.btnDot.Name = "btnDot";
            this.btnDot.Size = new System.Drawing.Size(160, 70);
            this.btnDot.TabIndex = 7;
            this.btnDot.Text = ".";
            this.btnDot.UseVisualStyleBackColor = true;
            // 
            // btnEqual
            // 
            this.btnEqual.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnEqual.FlatAppearance.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.btnEqual.FlatAppearance.BorderSize = 0;
            this.btnEqual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEqual.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEqual.ForeColor = System.Drawing.Color.White;
            this.btnEqual.Location = new System.Drawing.Point(504, 333);
            this.btnEqual.Margin = new System.Windows.Forms.Padding(0);
            this.btnEqual.Name = "btnEqual";
            this.btnEqual.Size = new System.Drawing.Size(160, 70);
            this.btnEqual.TabIndex = 6;
            this.btnEqual.Text = "=";
            this.btnEqual.UseVisualStyleBackColor = false;
            // 
            // btnPlus
            // 
            this.btnPlus.BackColor = System.Drawing.Color.LightBlue;
            this.btnPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlus.Location = new System.Drawing.Point(505, 282);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(160, 45);
            this.btnPlus.TabIndex = 5;
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = false;
            // 
            // btnMinus
            // 
            this.btnMinus.BackColor = System.Drawing.Color.LightBlue;
            this.btnMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinus.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinus.Location = new System.Drawing.Point(505, 231);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(160, 45);
            this.btnMinus.TabIndex = 4;
            this.btnMinus.Text = "-";
            this.btnMinus.UseVisualStyleBackColor = false;
            // 
            // btnMultiply
            // 
            this.btnMultiply.BackColor = System.Drawing.Color.LightBlue;
            this.btnMultiply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMultiply.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMultiply.Location = new System.Drawing.Point(505, 180);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new System.Drawing.Size(160, 45);
            this.btnMultiply.TabIndex = 3;
            this.btnMultiply.Text = "×";
            this.btnMultiply.UseVisualStyleBackColor = false;
            // 
            // btnDivide
            // 
            this.btnDivide.BackColor = System.Drawing.Color.LightBlue;
            this.btnDivide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDivide.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDivide.Location = new System.Drawing.Point(505, 129);
            this.btnDivide.Name = "btnDivide";
            this.btnDivide.Size = new System.Drawing.Size(160, 45);
            this.btnDivide.TabIndex = 2;
            this.btnDivide.Text = "÷";
            this.btnDivide.UseVisualStyleBackColor = false;
            // 
            // btnMod
            // 
            this.btnMod.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMod.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMod.Location = new System.Drawing.Point(505, 78);
            this.btnMod.Name = "btnMod";
            this.btnMod.Size = new System.Drawing.Size(160, 45);
            this.btnMod.TabIndex = 1;
            this.btnMod.Text = "mod";
            this.btnMod.UseVisualStyleBackColor = false;
            // 
            // btnBackspace
            // 
            this.btnBackspace.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnBackspace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackspace.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackspace.Location = new System.Drawing.Point(505, 27);
            this.btnBackspace.Name = "btnBackspace";
            this.btnBackspace.Size = new System.Drawing.Size(160, 45);
            this.btnBackspace.TabIndex = 0;
            this.btnBackspace.Text = "⌫";
            this.btnBackspace.UseVisualStyleBackColor = false;
            // 
            // grpDisplay
            // 
            this.grpDisplay.Controls.Add(this.pnlDisplay);
            this.grpDisplay.Font = new System.Drawing.Font("Segoe UI Light", 11F);
            this.grpDisplay.Location = new System.Drawing.Point(22, 12);
            this.grpDisplay.Name = "grpDisplay";
            this.grpDisplay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDisplay.Size = new System.Drawing.Size(671, 128);
            this.grpDisplay.TabIndex = 4;
            this.grpDisplay.TabStop = false;
            this.grpDisplay.Text = "نمایشگر :";
            // 
            // lblline
            // 
            this.lblline.BackColor = System.Drawing.Color.Gainsboro;
            this.lblline.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblline.Location = new System.Drawing.Point(22, 163);
            this.lblline.Name = "lblline";
            this.lblline.Size = new System.Drawing.Size(671, 1);
            this.lblline.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(722, 607);
            this.Controls.Add(this.lblline);
            this.Controls.Add(this.grpDisplay);
            this.Controls.Add(this.grpKeypad);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MyCalculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlDisplay.ResumeLayout(false);
            this.pnlDisplay.PerformLayout();
            this.grpKeypad.ResumeLayout(false);
            this.grpDisplay.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlDisplay;
        private System.Windows.Forms.GroupBox grpKeypad;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDot;
        private System.Windows.Forms.Button btnEqual;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Button btnMinus;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Button btnLn;
        private System.Windows.Forms.Button btnFactorial;
        private System.Windows.Forms.Button btnSqrt;
        private System.Windows.Forms.Button btnAbs;
        private System.Windows.Forms.Button btnSquare;
        private System.Windows.Forms.Button btnReciprocal;
        private System.Windows.Forms.Button btnPower;
        private System.Windows.Forms.Button btnSign;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.GroupBox grpDisplay;
        private System.Windows.Forms.Label lblline;
    }
}

