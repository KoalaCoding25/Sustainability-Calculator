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
    public partial class Page5 : Form
    {
        double genWasteValue;
        double recWasteValue;
        double wasteValue;

        double recRate;
        public int houseOcc { get; set; }
        public double houseEmmisions { get; set; }
        public double transportEmmisions { get; set; }
        public int dietValue { get; set; }
        public Page5()
        {
            InitializeComponent();
        }

        private void page5Next_Click(object sender, EventArgs e)
        {
            validateGenWaste();
        }

        private void validateGenWaste()
        {
            if (double.TryParse(genWasteInput.Text, out genWasteValue))
            {
                genWasteValue = genWasteValue * 52;
                validateRecWaste();
            }
            else
            { MessageBox.Show("Please enter a valid volume of general waste"); }
        }

        private void validateRecWaste()
        {
            if (double.TryParse(recWasteInput.Text, out recWasteValue))
            {
                recWasteValue = recWasteValue * 52;
                recRate = genWasteValue / recWasteValue;
                Page6 sixthPage = new Page6();
                sixthPage.houseOcc = houseOcc;
                sixthPage.houseEmmisions = houseEmmisions;
                sixthPage.transportEmmisions = transportEmmisions;
                sixthPage.dietValue = dietValue;
                sixthPage.recRate = recRate;
                sixthPage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please enter a valid volume of recycling waste");
            }
        }
    }
}
