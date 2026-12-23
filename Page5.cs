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
        public Page5()
        {
            InitializeComponent();
        }

        private void page5Next_Click(object sender, EventArgs e)
        {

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
                recRate = recWasteValue / genWasteValue;
                Page7 seventhPage = new Page7();
                seventhPage.recRate = recRate;
                Page6 sithPage = new Page6();
                sithPage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please enter a valid volume of recycling waste");
            }
        }
    }
}
