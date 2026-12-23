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
    public partial class Page3 : Form
    {
        double carValue;
        double busValue;
        double transportEmisions;

        public int houseOcc { get; set; }

        public double houseEmmisions { get; set; }

        public Page3()
        {
            InitializeComponent();
        }

        private void Page3_Load(object sender, EventArgs e)
        {

        }

        private void Page3Next_Click(object sender, EventArgs e)
        {
            validateCar();
        }

        private void validateCar()
        {
            
                if (double.TryParse(carInput.Text, out carValue))
                {
                    carValue = carValue * 0.16591;
                    validateBus();
                }
                else
                { MessageBox.Show("Please enter a valid distance traveled by car"); }
           
        }

        private void validateBus()
        {
            if (double.TryParse(busInput.Text, out busValue))
            {
                busValue = busValue * 0.10151;
                transportEmisions = carValue + busValue;
                Page4 fourthPage = new Page4();
                fourthPage.houseOcc = houseOcc;
                fourthPage.houseEmmisions = houseEmmisions;
                fourthPage.transportEmmisions = transportEmisions;
                fourthPage.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please enter a valid distance travled by bus");
            }
        }
    }
}
