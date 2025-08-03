using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Logon
{
    public partial class TeladeF : Form
    {
        public TeladeF()
        {
            InitializeComponent();
        }

        private void TeladeF_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            this.BackColor = Color.Red;
            await Task.Delay(500);
            this.BackColor = Color.Green;
            await Task.Delay(500);
            this.BackColor = Color.Blue;
            await Task.Delay(500);
        }

        private void TeladeF_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
