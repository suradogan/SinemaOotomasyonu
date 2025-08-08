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
    public partial class seanslistele : Form
    {
        public seanslistele()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
        private void listele()
        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adtr = new OleDbDataAdapter("select * from Seans_Bilgileri", baglanti);
            adtr.Fill(tablo);
            dataGridView1.DataSource = tablo;
        }
        
           
        

        private void button1_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("Select * From Seans_Bilgileri where Tarih=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", dateTimePicker1.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void seanslistele_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("Select * From Seans_Bilgileri where Tarih=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", dateTimePicker1.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listele();

        }
    }
}
