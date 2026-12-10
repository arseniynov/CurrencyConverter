namespace CurrencyConverterWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAmount = new TextBox();
            cmbFrom = new ComboBox();
            cmbTo = new ComboBox();
            btnConvert = new Button();
            btnSwap = new Button();
            lblResult = new Label();
            listHistory = new ListBox();
            SuspendLayout();
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(216, 56);
            txtAmount.Margin = new Padding(3, 2, 3, 2);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(81, 23);
            txtAmount.TabIndex = 0;
            // 
            // cmbFrom
            // 
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(302, 40);
            cmbFrom.Margin = new Padding(3, 2, 3, 2);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(100, 23);
            cmbFrom.TabIndex = 1;
            // 
            // cmbTo
            // 
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(302, 70);
            cmbTo.Margin = new Padding(3, 2, 3, 2);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(100, 23);
            cmbTo.TabIndex = 2;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(361, 95);
            btnConvert.Margin = new Padding(3, 2, 3, 2);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(110, 39);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "Рассчитать";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += button1_Click;
            // 
            // btnSwap
            // 
            btnSwap.Location = new Point(235, 95);
            btnSwap.Margin = new Padding(3, 2, 3, 2);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(110, 39);
            btnSwap.TabIndex = 4;
            btnSwap.Text = "<->";
            btnSwap.UseVisualStyleBackColor = true;
            btnSwap.Click += button1_Click_1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(407, 58);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(87, 15);
            lblResult.TabIndex = 5;
            lblResult.Text = "Результат: 0.00";
            // 
            // listHistory
            // 
            listHistory.FormattingEnabled = true;
            listHistory.Location = new Point(278, 139);
            listHistory.Margin = new Padding(3, 2, 3, 2);
            listHistory.Name = "listHistory";
            listHistory.Size = new Size(150, 139);
            listHistory.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(listHistory);
            Controls.Add(lblResult);
            Controls.Add(btnSwap);
            Controls.Add(btnConvert);
            Controls.Add(cmbTo);
            Controls.Add(cmbFrom);
            Controls.Add(txtAmount);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAmount;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Button btnConvert;
        private Button btnSwap;
        private Label lblResult;
        private ListBox listHistory;
    }
}
