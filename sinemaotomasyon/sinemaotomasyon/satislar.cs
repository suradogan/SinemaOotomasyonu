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
    public partial class satislar : Form
    {
        public satislar()
        {
            InitializeComponent();
        }
        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
        private void listele()
        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adtr = new OleDbDataAdapter("select * from Satis_Bilgileri", baglanti);
            adtr.Fill(tablo);
            dataGridView1.DataSource = tablo;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            listele();


        }

        private void satislar_Load(object sender, EventArgs e)
        {
            

            // Display the total sales amount when the form is loaded
            ToplamUcretHesapla();
            listele();

            baglanti.Close();

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("Select * From Satis_Bilgileri where Tarih=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", dateTimePicker1.Text);
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ToplamUcretHesapla();

        }
        //public int UcretHesapla()
        //{
        //    int toplam;
        //    baglanti.Open();
        //    OleDbCommand sorgu = new OleDbCommand("");
        //    return toplam;
        //}


        private void ToplamUcretHesapla()
        {
            int ucrettoplami = 0;

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                // Check if the "Ucret" cell value is not DBNull and not null
                if (dataGridView1.Rows[i].Cells["Ucret"].Value != null && dataGridView1.Rows[i].Cells["Ucret"].Value != DBNull.Value)
                {
                    // Try to convert the value to an integer
                    if (int.TryParse(dataGridView1.Rows[i].Cells["Ucret"].Value.ToString(), out int ucret))
                    {
                        ucrettoplami += ucret;
                    }
                    else
                    {
                        // Handle the case where the conversion fails
                        MessageBox.Show("Invalid Ucret value at row " + (i + 1), "Error");
                    }
                }
            }

            // Update label text with the calculated total amount
            label1.Text = "Toplam Satış=" + ucrettoplami.ToString() + "TL";


            //int ucrettoplami = 0;
            //// Loop through dataGridView1 rows and calculate the sum of "Ucret" for the selected date
            //for (int i = 0; i < dataGridView1.Rows.Count; i++)
            //{
            //    // Check if the row has cells and the "Tarih2" cell value is not null
            //    if (dataGridView1.Rows[i].Cells["Tarih2"].Value != null)
            //    {
            //        // Check if the row date matches the selected date
            //        if (dataGridView1.Rows[i].Cells["Tarih2"].Value.ToString() == dateTimePicker1.Text)
            //        {
            //            // Check if the "ucret" cell value is not null
            //            if (dataGridView1.Rows[i].Cells["Ucret"].Value != null)
            //            {
            //                ucrettoplami += Convert.ToInt32(dataGridView1.Rows[i].Cells["Ucret"].Value);
            //            }
            //        }
            //    }
            //}

            //// Update label text with the calculated total amount
            //label1.Text = "Toplam Satış=" + ucrettoplami.ToString() + "TL";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
             
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
