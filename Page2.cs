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

    public partial class Page2 : Form
    {
        double elecValue;
        double gasValue;
        double houseEmisions;
        int householdNumber;
        public Page2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(householdInput.Text, out householdNumber))
            { validateElec(); }
            else
            { MessageBox.Show("Please enter a valid number of household occupants"); }

        }

        private void validateElec()
        {
            if(double.TryParse(ElectricityInput.Text, out elecValue))
            { 
                elecValue = elecValue * 0.13096;
                validateGas();
            }
            else
            { MessageBox.Show("Please enter a valid electrical usage number"); }
        }

        private void validateGas()
        {
            if(double.TryParse(GasInput.Text, out gasValue))
            { 
                gasValue = gasValue * 0.18231;
                houseEmisions = (gasValue + elecValue)/householdNumber;
                Page6 sixthpage = new Page6();
                sixthpage.houseOcc = householdNumber;
                Page7 seventhPage = new Page7();
                seventhPage.houseEmmissions = houseEmisions;
                Page3 thirdPage = new Page3();
                thirdPage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please enter a valid gas usage number");
            }
        }
    }
}
