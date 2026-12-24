using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiabetesRiskPrediction
{
    public partial class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
        }

        private void btnBackHelp_Click(object sender, EventArgs e)
        {
            MainForm dashboard = new MainForm();
            dashboard.Show();
            this.Close();
        }
    }
}
