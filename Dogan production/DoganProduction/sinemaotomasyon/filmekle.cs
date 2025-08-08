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
    public partial class filmekle : Form
    {
        public filmekle()
        {
            InitializeComponent();
        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand sorgu = new OleDbCommand("INSERT INTO Film_Bilgileri (FilmId, FilmAdi, Yonetmen, FilmTuru, FilmSuresi, Tarih, Yapimyili , Resim) VALUES (@FilmId, @FilmAdi, @Yonetmen, @FilmTuru, @FilmSuresi, @Tarih, @Yapimyili, @Resim)", baglanti);

            sorgu.Parameters.AddWithValue("@FilmId", filmIdtextbox.Text);
            sorgu.Parameters.AddWithValue("@FilmAdi", filmaditextbox.Text);
            sorgu.Parameters.AddWithValue("@Yonetmen", yonetmentextbox.Text);
            sorgu.Parameters.AddWithValue("@FilmTuru", filmturucombobox.Text);
            sorgu.Parameters.AddWithValue("@FilmSuresi", suretextbox.Text);
            sorgu.Parameters.AddWithValue("@Tarih", dateTimePicker1.Text);
            sorgu.Parameters.AddWithValue("@Yapimyili", yapimyilitextbox.Text);
            sorgu.Parameters.AddWithValue("@Resim", pictureBox1.ImageLocation);
            sorgu.ExecuteNonQuery();

            baglanti.Close();
            ciktiekranlabel.Text = filmaditextbox.Text + " adlı film başarıyla eklendi";
            yapimyilitextbox.Clear();
            yonetmentextbox.Clear();
            suretextbox.Clear();
            filmaditextbox.Clear();
            filmIdtextbox.Clear();
            
            
        }

        private void filmekle_Load(object sender, EventArgs e)
        {

        }

        private void filmadilabel_Click(object sender, EventArgs e)
        {

        }

        private void tarihlabel_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation = openFileDialog1.FileName;
        }
    }
}
