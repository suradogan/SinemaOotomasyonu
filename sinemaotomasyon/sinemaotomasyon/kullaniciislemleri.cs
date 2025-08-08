using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace sinemaotomasyon
{
    public partial class kullaniciislemleri : Form
    {
        public kullaniciislemleri()
        {
            InitializeComponent();
        }
        private string connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb";
        private void VerileriGetir()
        {
            try
            {
                // Veritabanındaki yoneticigiris tablosundan verileri çekmek için sorgu
                string query = "SELECT * FROM yoneticigiris";

                // Veritabanı bağlantısını ve sorguyu kullanarak veri setini doldurun
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // DataGridView'e veri setini atayın
                    dataGridView1.DataSource = dataTable;
                    

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler çekilirken bir hata oluştu: " + ex.Message);
            }
        }
        private void yoneticigiris_Load(object sender, EventArgs e)
        {
            VerileriGetir();
            VerileriGetirPersonel();

        }

        private void eklebutton_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("insert into yoneticigiris (ID,kad,sifre) values (@ID,@kad,@sifre)", baglanti);
            komut.Parameters.AddWithValue("@ID", textBox1.Text);
            komut.Parameters.AddWithValue("@kad", txtkuladi.Text);
            komut.Parameters.AddWithValue("@sifre", txtsifre.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            
            textBox1.Clear();
            txtkuladi.Clear();
            txtsifre.Clear();
            listele();
        }

        

        private void silbutton_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand sil = new OleDbCommand("Delete From yoneticigiris where kad=@p1", baglanti);
            sil.Parameters.AddWithValue("@p1", txtkuladi.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();
            
            textBox1.Clear();
            txtsifre.Clear();
            txtkuladi.Clear();
            listele();

        }
        private void listele()

        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adtr = new OleDbDataAdapter("select * from yoneticigiris", connectionString);
            adtr.Fill(tablo);
            dataGridView1.DataSource = tablo;



        }
        private void listelepersonel()

        {
            DataTable tablo = new DataTable();
            OleDbDataAdapter adtr = new OleDbDataAdapter("select * from personelgiris", connectionString);
            adtr.Fill(tablo);
            dataGridView2.DataSource = tablo;



        }
        private void VerileriGetirPersonel()
        {
            try
            {
                // Veritabanındaki personelgiris tablosundan verileri çekmek için sorgu
                string query = "SELECT * FROM personelgiris";

                // Veritabanı bağlantısını ve sorguyu kullanarak veri setini doldurun
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // DataGridView'e veri setini atayın
                    dataGridView2.DataSource = dataTable;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel verileri çekilirken bir hata oluştu: " + ex.Message);
            }
        }

        private void eklebutton2_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand("insert into personelgiris (Kimlik,kad,sifre) values (@kimlik,@kad,@sifre)", baglanti);
            komut.Parameters.AddWithValue("@kimlik", textBox2.Text);
            komut.Parameters.AddWithValue("@kad", txtkuladi2.Text);
            komut.Parameters.AddWithValue("@sifre", txtsifre2.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();

            textBox2.Clear();
            txtkuladi2.Clear();
            txtsifre2.Clear();
            listelepersonel();
        }

        

        private void silbutton2_Click(object sender, EventArgs e)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand sil = new OleDbCommand("Delete From personelgiris where kad=@p1", baglanti);
            sil.Parameters.AddWithValue("@p1", txtkuladi2.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();

            textBox2.Clear();
            txtsifre2.Clear();
            txtkuladi2.Clear();
            listelepersonel();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // DataGridView hücresine veya satırına tıklandığında çalışacak kod
            if (e.RowIndex >= 0) // Satır seçildiyse
            {
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Seçilen satırdaki verileri TextBox'lara yerleştir
                textBox1.Text = selectedRow.Cells["ID"].Value.ToString();
                txtkuladi.Text = selectedRow.Cells["kad"].Value.ToString();
                txtsifre.Text = selectedRow.Cells["sifre"].Value.ToString();
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Satır seçildiyse
            {
                DataGridViewRow selectedRow = dataGridView2.Rows[e.RowIndex];

                // Seçilen satırdaki verileri TextBox'lara yerleştir
                textBox2.Text = selectedRow.Cells["kimlik"].Value.ToString();
                txtkuladi2.Text = selectedRow.Cells["kad"].Value.ToString();
                txtsifre2.Text = selectedRow.Cells["sifre"].Value.ToString();
            }
        }
    }
}
