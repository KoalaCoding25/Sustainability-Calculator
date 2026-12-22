namespace Sustainability_Calculator
{
    partial class Page5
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
            this.genWasteLabel = new System.Windows.Forms.Label();
            this.genWasteInput = new System.Windows.Forms.TextBox();
            this.recWasteLabel = new System.Windows.Forms.Label();
            this.recWasteInput = new System.Windows.Forms.TextBox();
            this.page5Next = new System.Windows.Forms.Button();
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
            // genWasteLabel
            // 
            this.genWasteLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genWasteLabel.ForeColor = System.Drawing.Color.White;
            this.genWasteLabel.Location = new System.Drawing.Point(339, 118);
            this.genWasteLabel.Name = "genWasteLabel";
            this.genWasteLabel.Size = new System.Drawing.Size(536, 64);
            this.genWasteLabel.TabIndex = 1;
            this.genWasteLabel.Text = "Please enter the amount of general waste your household produces each week (in kg" +
    ")";
            // 
            // genWasteInput
            // 
            this.genWasteInput.Location = new System.Drawing.Point(344, 201);
            this.genWasteInput.Name = "genWasteInput";
            this.genWasteInput.Size = new System.Drawing.Size(531, 22);
            this.genWasteInput.TabIndex = 2;
            // 
            // recWasteLabel
            // 
            this.recWasteLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.recWasteLabel.ForeColor = System.Drawing.Color.White;
            this.recWasteLabel.Location = new System.Drawing.Point(341, 289);
            this.recWasteLabel.Name = "recWasteLabel";
            this.recWasteLabel.Size = new System.Drawing.Size(550, 70);
            this.recWasteLabel.TabIndex = 3;
            this.recWasteLabel.Text = "Please enter the amount of recycling waste your household produces each week (in " +
    "kg)";
            // 
            // recWasteInput
            // 
            this.recWasteInput.Location = new System.Drawing.Point(346, 373);
            this.recWasteInput.Name = "recWasteInput";
            this.recWasteInput.Size = new System.Drawing.Size(529, 22);
            this.recWasteInput.TabIndex = 4;
            // 
            // page5Next
            // 
            this.page5Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.page5Next.Location = new System.Drawing.Point(569, 480);
            this.page5Next.Name = "page5Next";
            this.page5Next.Size = new System.Drawing.Size(127, 51);
            this.page5Next.TabIndex = 5;
            this.page5Next.Text = "Next";
            this.page5Next.UseVisualStyleBackColor = true;
            this.page5Next.Click += new System.EventHandler(this.page5Next_Click);
            // 
            // Page5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1193, 631);
            this.Controls.Add(this.page5Next);
            this.Controls.Add(this.recWasteInput);
            this.Controls.Add(this.recWasteLabel);
            this.Controls.Add(this.genWasteInput);
            this.Controls.Add(this.genWasteLabel);
            this.Controls.Add(this.label1);
            this.Name = "Page5";
            this.Text = "Page5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label genWasteLabel;
        private System.Windows.Forms.TextBox genWasteInput;
        private System.Windows.Forms.Label recWasteLabel;
        private System.Windows.Forms.TextBox recWasteInput;
        private System.Windows.Forms.Button page5Next;
    }
}