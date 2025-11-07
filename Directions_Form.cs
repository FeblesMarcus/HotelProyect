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
    public partial class Directions_Form : Form
    {
        public Directions_Form()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Closes the form
            this.Close();

        }

        private void btnDirections_Click(object sender, EventArgs e)
        {
            //Shows the text of the directions
            labelDirections.Show();
        }

        private void webView21_Click(object sender, EventArgs e)
        {
        

        }

        private async void Directions_Form_Load(object sender, EventArgs e)
        {
            await webViewMap.EnsureCoreWebView2Async(null);

            //Shows Google Maps
            webViewMap.Source = new Uri("https://www.google.com/maps/@41.688356,-91.4986007,17z");

        }
    }
}
