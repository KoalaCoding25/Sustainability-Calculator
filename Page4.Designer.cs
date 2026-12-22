namespace Sustainability_Calculator
{
    partial class Page4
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
            this.dietLabel = new System.Windows.Forms.Label();
            this.dietInput = new System.Windows.Forms.TextBox();
            this.Page4Next = new System.Windows.Forms.Button();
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
            // dietLabel
            // 
            this.dietLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dietLabel.ForeColor = System.Drawing.Color.White;
            this.dietLabel.Location = new System.Drawing.Point(339, 202);
            this.dietLabel.Name = "dietLabel";
            this.dietLabel.Size = new System.Drawing.Size(552, 52);
            this.dietLabel.TabIndex = 1;
            this.dietLabel.Text = "How many meals a week on average do you eat some form of meat";
            // 
            // dietInput
            // 
            this.dietInput.Location = new System.Drawing.Point(344, 294);
            this.dietInput.Name = "dietInput";
            this.dietInput.Size = new System.Drawing.Size(547, 22);
            this.dietInput.TabIndex = 2;
            // 
            // Page4Next
            // 
            this.Page4Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Page4Next.Location = new System.Drawing.Point(556, 445);
            this.Page4Next.Name = "Page4Next";
            this.Page4Next.Size = new System.Drawing.Size(127, 51);
            this.Page4Next.TabIndex = 3;
            this.Page4Next.Text = "Next";
            this.Page4Next.UseVisualStyleBackColor = true;
            this.Page4Next.Click += new System.EventHandler(this.Page4Next_Click);
            // 
            // Page4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1193, 631);
            this.Controls.Add(this.Page4Next);
            this.Controls.Add(this.dietInput);
            this.Controls.Add(this.dietLabel);
            this.Controls.Add(this.label1);
            this.Name = "Page4";
            this.Text = "Page4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label dietLabel;
        private System.Windows.Forms.TextBox dietInput;
        private System.Windows.Forms.Button Page4Next;
    }
}