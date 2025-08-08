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
    public partial class seansekle : Form
    {
        private string connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb";
        public seansekle()
        {
            
            InitializeComponent();
            FillComboBox();
            FillComboBox1();

            
        }

       
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        string seans = "";
        private void RadioButtonseciliyse()
        {
            if (radioButton1.Checked == true) seans = radioButton1.Text;
            else if (radioButton2.Checked == true) seans = radioButton2.Text;
            else if (radioButton3.Checked == true) seans = radioButton3.Text;
            else if (radioButton4.Checked == true) seans = radioButton4.Text;
            else if (radioButton5.Checked == true) seans = radioButton5.Text;
            else if (radioButton6.Checked == true) seans = radioButton6.Text;
            else if (radioButton7.Checked == true) seans = radioButton7.Text;
            else if (radioButton8.Checked == true) seans = radioButton8.Text;
            else if (radioButton9.Checked == true) seans = radioButton9.Text;
            else if (radioButton10.Checked == true) seans = radioButton10.Text;
            else if (radioButton11.Checked == true) seans = radioButton11.Text;
            else if (radioButton12.Checked == true) seans = radioButton12.Text;
            
        }
        


        private void eklebuton_Click(object sender, EventArgs e)
        {
            RadioButtonseciliyse();
        
            {
                RadioButtonseciliyse();
                OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
                baglanti.Open();
                OleDbCommand sorgu = new OleDbCommand("INSERT INTO Seans_Bilgileri (SeansId, FilmAdi, SalonAdi, Tarih,Seans) VALUES (@SeansId, @FilmAdi, @SalonAdi, @Tarih, @Seans)", baglanti);

                sorgu.Parameters.AddWithValue("@SeansId", seansIdtextbox.Text);
                sorgu.Parameters.AddWithValue("@FilmAdi", filmcombobox.Text);
                sorgu.Parameters.AddWithValue("@SalonAdi", saloncombobox.Text);
                sorgu.Parameters.AddWithValue("@Tarih", dateTimePicker1.Text);
                sorgu.Parameters.AddWithValue("@Seans", seans);

                sorgu.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show(seans + " saatlerindeki seans ekleme işlemi başarıyla yapıldı.");
               
              

            }
            saloncombobox.Text = "";
            filmcombobox.Text = "";
            seansIdtextbox.Clear();
            dateTimePicker1.Text = DateTime.Now.ToShortDateString();

          

           


        }
        private void FillComboBox()
        {
            OleDbConnection baglanti = new OleDbConnection(connectionString);
            // Veritabanından verileri çek
            string query = "SELECT * FROM Film_Bilgileri";
            OleDbCommand cmd = new OleDbCommand(query, baglanti);
            baglanti.Open();
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Veritabanından çekilen verileri ComboBox'a ekle

                    string film = reader["FilmAdi"].ToString();

                    // ComboBox'a öğe eklemek için bir veri yapısı kullanabilirsiniz
                    ComboboxItem item = new ComboboxItem(film);
                    filmcombobox.Items.Add(item);
                }
            }
            baglanti.Close();
        }
        private void FillComboBox1()
        {
            OleDbConnection baglanti = new OleDbConnection(connectionString);
            // Veritabanından verileri çek
            string query = "SELECT * FROM salonekle";
            OleDbCommand cmd = new OleDbCommand(query, baglanti);
            baglanti.Open();
            using (OleDbDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Veritabanından çekilen verileri ComboBox'a ekle

                    string film = reader["SalonAdi"].ToString();

                    // ComboBox'a öğe eklemek için bir veri yapısı kullanabilirsiniz
                    ComboboxItem item = new ComboboxItem(film);
                    saloncombobox.Items.Add(item);
                }
            }
            baglanti.Close();
        }

        private void filmcombobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void seansekle_Load(object sender, EventArgs e)
        {
           

        }
    }
    public class ComboboxItem  // veri tabanından comboboxa veri cekme
    {
        public string Text { get; set; }


        public ComboboxItem(string text)
        {
            Text = text;

        }
        public override string ToString()
        {
            return Text;
        }
    }
}
