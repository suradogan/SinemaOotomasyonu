using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sinemaotomasyon
{
    public partial class olusturuluyor : Form
    {
        public olusturuluyor()
        {
            InitializeComponent();
            pbar.Value = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void olusturuluyor_Load(object sender, EventArgs e)
        {
            //timer1.Interval = 5000;
            timer1.Start();
        }
        int i = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            pbar.Value += 5;
            pbar.Text = pbar.Value.ToString() +"%";
            if(pbar.Value == 100)
            {
                timer1.Enabled = false;
                this.Hide();
                //anaekran ekran = new anaekran();
                //ekran.Show();
            }
        }

        private void pbar_Click(object sender, EventArgs e)
        {

        }
    }
}
