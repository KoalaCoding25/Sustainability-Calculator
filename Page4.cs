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
    public partial class Page4 : Form
    {
        int dietValue;
        public int houseOcc { get; set; }
        public double houseEmmisions { get; set; }
        public double transportEmmisions { get; set; }
        public Page4()
        {
            InitializeComponent();
        }

        private void Page4Next_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dietInput.Text, out dietValue))
            {
                Page5 fithPage = new Page5();
                fithPage.houseOcc = houseOcc;
                fithPage.houseEmmisions = houseEmmisions;
                fithPage.transportEmmisions= transportEmmisions;
                fithPage.dietValue = dietValue;
                fithPage.Show();
                this.Hide();
            }
            else
            { MessageBox.Show("Please enter a valid amount of meals per week"); }
        }
    }
}
