namespace Sustainability_Calculator
{
    partial class Page7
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
            this.energyLabel = new System.Windows.Forms.Label();
            this.transportLabel = new System.Windows.Forms.Label();
            this.foodLabel = new System.Windows.Forms.Label();
            this.recLabel = new System.Windows.Forms.Label();
            this.waterLabel = new System.Windows.Forms.Label();
            this.ovrLabel = new System.Windows.Forms.Label();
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
            // energyLabel
            // 
            this.energyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.energyLabel.ForeColor = System.Drawing.Color.White;
            this.energyLabel.Location = new System.Drawing.Point(339, 128);
            this.energyLabel.Name = "energyLabel";
            this.energyLabel.Size = new System.Drawing.Size(552, 34);
            this.energyLabel.TabIndex = 1;
            this.energyLabel.Text = "Your score for energy usage is : XX";
            // 
            // transportLabel
            // 
            this.transportLabel.AutoSize = true;
            this.transportLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.transportLabel.ForeColor = System.Drawing.Color.White;
            this.transportLabel.Location = new System.Drawing.Point(339, 189);
            this.transportLabel.Name = "transportLabel";
            this.transportLabel.Size = new System.Drawing.Size(336, 25);
            this.transportLabel.TabIndex = 2;
            this.transportLabel.Text = "Your score for transport usage is : XX";
            // 
            // foodLabel
            // 
            this.foodLabel.AutoSize = true;
            this.foodLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foodLabel.ForeColor = System.Drawing.Color.White;
            this.foodLabel.Location = new System.Drawing.Point(339, 253);
            this.foodLabel.Name = "foodLabel";
            this.foodLabel.Size = new System.Drawing.Size(355, 25);
            this.foodLabel.TabIndex = 3;
            this.foodLabel.Text = "Your score for food consumption is : XX";
            // 
            // recLabel
            // 
            this.recLabel.AutoSize = true;
            this.recLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.recLabel.ForeColor = System.Drawing.Color.White;
            this.recLabel.Location = new System.Drawing.Point(341, 318);
            this.recLabel.Name = "recLabel";
            this.recLabel.Size = new System.Drawing.Size(278, 25);
            this.recLabel.TabIndex = 4;
            this.recLabel.Text = "Your score for recycling is : XX";
            // 
            // waterLabel
            // 
            this.waterLabel.AutoSize = true;
            this.waterLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.waterLabel.ForeColor = System.Drawing.Color.White;
            this.waterLabel.Location = new System.Drawing.Point(341, 385);
            this.waterLabel.Name = "waterLabel";
            this.waterLabel.Size = new System.Drawing.Size(307, 25);
            this.waterLabel.TabIndex = 5;
            this.waterLabel.Text = "Your score for water usage is : XX";
            // 
            // ovrLabel
            // 
            this.ovrLabel.AutoSize = true;
            this.ovrLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ovrLabel.ForeColor = System.Drawing.Color.White;
            this.ovrLabel.Location = new System.Drawing.Point(339, 451);
            this.ovrLabel.Name = "ovrLabel";
            this.ovrLabel.Size = new System.Drawing.Size(231, 25);
            this.ovrLabel.TabIndex = 6;
            this.ovrLabel.Text = "Your overall score is : XX";
            // 
            // Page7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1193, 631);
            this.Controls.Add(this.ovrLabel);
            this.Controls.Add(this.waterLabel);
            this.Controls.Add(this.recLabel);
            this.Controls.Add(this.foodLabel);
            this.Controls.Add(this.transportLabel);
            this.Controls.Add(this.energyLabel);
            this.Controls.Add(this.label1);
            this.Name = "Page7";
            this.Text = "Page7";
            this.Load += new System.EventHandler(this.Page7_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label energyLabel;
        private System.Windows.Forms.Label transportLabel;
        private System.Windows.Forms.Label foodLabel;
        private System.Windows.Forms.Label recLabel;
        private System.Windows.Forms.Label waterLabel;
        private System.Windows.Forms.Label ovrLabel;
    }
}