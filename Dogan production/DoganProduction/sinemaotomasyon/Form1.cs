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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection("provider=microsoft.jet.oledb.4.0; data source=snmvt.mdb");
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void girisbuton_Click(object sender, EventArgs e)
        {
            using (OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb"))
            {
                try
                {
                    baglanti.Open();

                    OleDbCommand sorgu = new OleDbCommand("select kad, sifre from yoneticigiris where kad=@ad and sifre=@sifre", baglanti);
                    sorgu.Parameters.AddWithValue("@ad", kullaniciaditextbox.Text);
                    sorgu.Parameters.AddWithValue("@sifre", parolatextbox.Text);

                    OleDbDataReader dr;
                    dr = sorgu.ExecuteReader();

                    if (dr.Read())
                    {
                        anaekran form = new anaekran();
                        form.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("YANLIŞ KULLANICI ADI VEYA ŞİFRE GİRDİNİZ.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void kullaniciadilabel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (OleDbConnection baglanti = new OleDbConnection("provider=microsoft.jet.oledb.4.0; data source=snmvt.mdb"))
            {
                try
                {
                    baglanti.Open();

                    OleDbCommand sorgu = new OleDbCommand("select kad, sifre from personelgiris where kad=@ad and sifre=@sifre", baglanti);
                    sorgu.Parameters.AddWithValue("@ad", kullaniciaditextbox.Text);
                    sorgu.Parameters.AddWithValue("@sifre", parolatextbox.Text);

                    OleDbDataReader dr;
                    dr = sorgu.ExecuteReader();

                    if (dr.Read())
                    {
                        anaekran form = new anaekran();
                        form.SatislarButtonVisible = false;
                        form.KullaniciButtonVisible = false;
                        form.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("YANLIŞ KULLANICI ADI VEYA ŞİFRE GİRDİNİZ.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
