using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace sinemaotomasyon
{
    public partial class salonekle : Form
    {
        public salonekle()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void salonekle_Load(object sender, EventArgs e)
        {

        }

        private void salonekle_FormClosing(object sender, FormClosingEventArgs e)
        {
            anaekran anaekran = new anaekran();
            anaekran.ShowDialog();
        }
        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\dogan\OneDrive\Masaüstü\snmvt.mdb");
           

        private void saloneklebuton_Click(object sender, EventArgs e)
        {
           
            baglanti.Open();
            OleDbCommand eklekomutu = new OleDbCommand("insert into salonekle (SalonId,SalonAdi) values (@SalonId,@SalonAdi)",baglanti);
            eklekomutu.Parameters.AddWithValue("@SalonId",salonıdtextbox.Text);
            eklekomutu.Parameters.AddWithValue("@SalonAdi",salonaditextbox.Text);
            eklekomutu.ExecuteNonQuery();
            baglanti.Close();
            label1.Text = salonaditextbox.Text + " Başarıyla Eklendi";
            salonıdtextbox.Clear();
            salonaditextbox.Clear();
        }

        private void salonadilabel_Click(object sender, EventArgs e)
        {

        }
    }
}
