using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sustainability_Calculator
{
    public partial class Page6 : Form
    {
        double houseWaterValue;
        double waterValue;

        public int houseOcc {  get; set; }
        public double houseEmmisions { get; set; }
        public double transportEmmisions { get; set; }
        public int dietValue { get; set; }
        public double recRate { get; set; }
        public Page6()
        {
            InitializeComponent();
        }

        private void Page6Next_Click(object sender, EventArgs e)
        {
            if (double.TryParse(waterInput.Text, out houseWaterValue))
            {
                houseWaterValue = houseWaterValue * 1000;
                waterValue = houseWaterValue / (houseOcc * 365);
                
                Page7 seventhPage = new Page7();
                seventhPage.waterValue = waterValue;
                seventhPage.houseEmmissions = houseEmmisions;
                seventhPage.transportEmmisions = transportEmmisions;
                seventhPage.dietValue = dietValue;
                seventhPage.recRate = recRate;
                seventhPage.Show();
                this.Hide();
            }
            else
            { MessageBox.Show("Please enter a valid volume of water usage for your household"); }
        }
    }
}
