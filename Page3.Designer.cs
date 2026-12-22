namespace Sustainability_Calculator
{
    partial class Page3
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
            this.carLabel = new System.Windows.Forms.Label();
            this.carInput = new System.Windows.Forms.TextBox();
            this.busLabel = new System.Windows.Forms.Label();
            this.busInput = new System.Windows.Forms.TextBox();
            this.Page3Next = new System.Windows.Forms.Button();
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
            // carLabel
            // 
            this.carLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carLabel.ForeColor = System.Drawing.Color.White;
            this.carLabel.Location = new System.Drawing.Point(339, 120);
            this.carLabel.Name = "carLabel";
            this.carLabel.Size = new System.Drawing.Size(552, 65);
            this.carLabel.TabIndex = 1;
            this.carLabel.Text = "Please enter approximatly how far you travel by car each year (in km)";
            // 
            // carInput
            // 
            this.carInput.Location = new System.Drawing.Point(344, 188);
            this.carInput.Name = "carInput";
            this.carInput.Size = new System.Drawing.Size(547, 22);
            this.carInput.TabIndex = 2;
            // 
            // busLabel
            // 
            this.busLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.busLabel.ForeColor = System.Drawing.Color.White;
            this.busLabel.Location = new System.Drawing.Point(339, 273);
            this.busLabel.Name = "busLabel";
            this.busLabel.Size = new System.Drawing.Size(552, 55);
            this.busLabel.TabIndex = 3;
            this.busLabel.Text = "Please enter approximatly how far you travel by bus each year (in km)";
            // 
            // busInput
            // 
            this.busInput.Location = new System.Drawing.Point(344, 369);
            this.busInput.Name = "busInput";
            this.busInput.Size = new System.Drawing.Size(547, 22);
            this.busInput.TabIndex = 4;
            // 
            // Page3Next
            // 
            this.Page3Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page3Next.Location = new System.Drawing.Point(569, 486);
            this.Page3Next.Name = "Page3Next";
            this.Page3Next.Size = new System.Drawing.Size(127, 51);
            this.Page3Next.TabIndex = 5;
            this.Page3Next.Text = "Next";
            this.Page3Next.UseVisualStyleBackColor = true;
            this.Page3Next.Click += new System.EventHandler(this.Page3Next_Click);
            // 
            // Page3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1193, 631);
            this.Controls.Add(this.Page3Next);
            this.Controls.Add(this.busInput);
            this.Controls.Add(this.busLabel);
            this.Controls.Add(this.carInput);
            this.Controls.Add(this.carLabel);
            this.Controls.Add(this.label1);
            this.Name = "Page3";
            this.Text = "Page3";
            this.Load += new System.EventHandler(this.Page3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label carLabel;
        private System.Windows.Forms.TextBox carInput;
        private System.Windows.Forms.Label busLabel;
        private System.Windows.Forms.TextBox busInput;
        private System.Windows.Forms.Button Page3Next;
    }
}