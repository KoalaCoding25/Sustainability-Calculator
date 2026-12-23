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
        public Page4()
        {
            InitializeComponent();
        }

        private void Page4Next_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dietInput.Text, out dietValue))
            {
                Page7 seventhPage = new Page7();
                seventhPage.dietValue = dietValue;
                Page5 fithPage = new Page5();
                fithPage.Show();
                this.Hide();
            }
            else
            { MessageBox.Show("Please enter a valid amount of meals per week"); }
        }
    }
}
