using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sustainability_Calculator
{
    public partial class Page7 : Form
    {
        public double houseEmmissions { get; set; }
        public double transportEmmisions { get; set; }

        public int dietValue { get; set; }

        public double recRate { get; set; }

        public double waterValue { get; set; }
        public Page7()
        {
            InitializeComponent();
        }

        private void Page7_Load(object sender, EventArgs e)
        {
            double energyScore;
            double transportScore;
            double foodScore;
            double recScore;
            double waterScore;
            double ovrScore;

            energyScore = Math.Round((700 / houseEmmissions) * 100, 2);
            if(energyScore > 100)
                energyScore = 100;
            energyLabel.Text = "Your score for energy usage is : " + energyScore;

            transportScore = Math.Round((600 / transportEmmisions) * 100, 2);
            if (transportScore > 100)
                transportScore = 100;
            transportLabel.Text = "Your score for transport usage is : " + transportScore;

            recScore = Math.Round((recRate / 60) * 100, 2);
            if (recScore > 100)
                recScore = 100;
            recLabel.Text = "Your score for recycling rate is : " + recScore;

            foodScore = (10 / dietValue) * 100;
            if (foodScore > 100)
                foodScore = 100;
            foodLabel.Text = "Your score for dietry consumption is : " + foodScore;

            waterScore = Math.Round((120 / waterValue) * 100, 2);
            if (waterScore > 100)
                waterScore = 100;
            waterLabel.Text = "Your score for water usage is : " + waterScore;

            ovrScore = (energyScore + transportScore + recScore + foodScore + waterScore) / 5;
            ovrLabel.Text = "Your overall sustainability score is : " + ovrScore;
        }
    }
}
