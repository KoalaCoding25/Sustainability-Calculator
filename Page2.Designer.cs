namespace Sustainability_Calculator
{
    partial class Page2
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
            this.label1 = new System.Windows.Forms.Label();
            this.ElectricityLabel = new System.Windows.Forms.Label();
            this.ElectricityInput = new System.Windows.Forms.TextBox();
            this.GasLabel = new System.Windows.Forms.Label();
            this.GasInput = new System.Windows.Forms.TextBox();
            this.Page2Next = new System.Windows.Forms.Button();
            this.householdLabel = new System.Windows.Forms.Label();
            this.householdInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(335, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(556, 71);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sustainability Calculator";
            // 
            // ElectricityLabel
            // 
            this.ElectricityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ElectricityLabel.ForeColor = System.Drawing.Color.White;
            this.ElectricityLabel.Location = new System.Drawing.Point(463, 236);
            this.ElectricityLabel.Name = "ElectricityLabel";
            this.ElectricityLabel.Size = new System.Drawing.Size(336, 80);
            this.ElectricityLabel.TabIndex = 1;
            this.ElectricityLabel.Text = "Please enter the amount of electricity your household used in the past year in kW" +
    "h";
            // 
            // ElectricityInput
            // 
            this.ElectricityInput.Location = new System.Drawing.Point(468, 331);
            this.ElectricityInput.Name = "ElectricityInput";
            this.ElectricityInput.Size = new System.Drawing.Size(331, 22);
            this.ElectricityInput.TabIndex = 2;
            this.ElectricityInput.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // GasLabel
            // 
            this.GasLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GasLabel.ForeColor = System.Drawing.Color.White;
            this.GasLabel.Location = new System.Drawing.Point(463, 368);
            this.GasLabel.Name = "GasLabel";
            this.GasLabel.Size = new System.Drawing.Size(329, 85);
            this.GasLabel.TabIndex = 3;
            this.GasLabel.Text = "Please enter the amount of gas your household used in the past year in kWh";
            // 
            // GasInput
            // 
            this.GasInput.Location = new System.Drawing.Point(468, 456);
            this.GasInput.Name = "GasInput";
            this.GasInput.Size = new System.Drawing.Size(324, 22);
            this.GasInput.TabIndex = 4;
            // 
            // Page2Next
            // 
            this.Page2Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page2Next.Location = new System.Drawing.Point(572, 541);
            this.Page2Next.Name = "Page2Next";
            this.Page2Next.Size = new System.Drawing.Size(127, 51);
            this.Page2Next.TabIndex = 5;
            this.Page2Next.Text = "Next";
            this.Page2Next.UseVisualStyleBackColor = true;
            this.Page2Next.Click += new System.EventHandler(this.button1_Click);
            // 
            // householdLabel
            // 
            this.householdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.householdLabel.ForeColor = System.Drawing.Color.White;
            this.householdLabel.Location = new System.Drawing.Point(470, 125);
            this.householdLabel.Name = "householdLabel";
            this.householdLabel.Size = new System.Drawing.Size(329, 74);
            this.householdLabel.TabIndex = 6;
            this.householdLabel.Text = "Please enter the number of people in your household";
            // 
            // householdInput
            // 
            this.householdInput.Location = new System.Drawing.Point(475, 190);
            this.householdInput.Name = "householdInput";
            this.householdInput.Size = new System.Drawing.Size(324, 22);
            this.householdInput.TabIndex = 7;
            // 
            // Page2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1193, 631);
            this.Controls.Add(this.householdInput);
            this.Controls.Add(this.householdLabel);
            this.Controls.Add(this.Page2Next);
            this.Controls.Add(this.GasInput);
            this.Controls.Add(this.GasLabel);
            this.Controls.Add(this.ElectricityInput);
            this.Controls.Add(this.ElectricityLabel);
            this.Controls.Add(this.label1);
            this.Name = "Page2";
            this.Text = "Page2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label ElectricityLabel;
        private System.Windows.Forms.TextBox ElectricityInput;
        private System.Windows.Forms.Label GasLabel;
        private System.Windows.Forms.TextBox GasInput;
        private System.Windows.Forms.Button Page2Next;
        private System.Windows.Forms.Label householdLabel;
        private System.Windows.Forms.TextBox householdInput;
    }
}