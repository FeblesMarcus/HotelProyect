using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Marcus_Febles_and_Yavier_Cruz
{
    public partial class Main_Form : Form
    {
        public Main_Form()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //CLoses the form
            this.Close();
        }

        private void btnDirections_Click(object sender, EventArgs e)
        {
            //Opens the Directions form window
            Directions_Form newform = new Directions_Form();

            newform.Show();
        }

        private void btnRoomCharges_Click(object sender, EventArgs e)
        {
            Room_Charges_Form newform = new Room_Charges_Form();

            newform.Show();
        }
    }
}
