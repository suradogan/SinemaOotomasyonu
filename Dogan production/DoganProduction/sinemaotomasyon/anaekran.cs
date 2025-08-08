using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Data.OleDb;

namespace sinemaotomasyon
{
    public partial class anaekran : Form
    {
        public anaekran()
        {
            InitializeComponent();
            

            
        }
        public bool SatislarButtonVisible
        {
            get { return raporlarbutton.Visible; }
            set { raporlarbutton.Visible = value; }

        }
        public bool KullaniciButtonVisible
        {
            get { return kullanicibuton.Visible; }
            set { kullanicibuton.Visible = value; }
        }





        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");

        private void button2_Click(object sender, EventArgs e)
        {
            filmekle formagecis = new filmekle();
            formagecis.Show();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
        int sayac = 0;
        private void FilmveSalonGetir(ComboBox combo, string a1, string a2)
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand(a1, baglanti);
            OleDbDataReader read = komut.ExecuteReader();
            while (read.Read())
            {
                combo.Items.Add(read[a2].ToString());
            }
            baglanti.Close();
        }
        private void FilmAfişiGoster()
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();

            // Modify the SQL query to select the row based on the selected film name
            OleDbCommand komut = new OleDbCommand("SELECT * FROM Film_Bilgileri WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", filmadicombobox.SelectedItem.ToString());

            OleDbDataReader read = komut.ExecuteReader();
            if (read.Read())
            {
                // Assuming 'Resim' is the column name where the image location is stored
                string imagePath = read["Resim"].ToString();

                // Check if the image path is not empty before setting it to pictureBox1
                if (!string.IsNullOrEmpty(imagePath))
                {
                    pictureBox1.ImageLocation = imagePath;
                }
                else
                {
                    // If the image path is empty, clear the pictureBox1
                    pictureBox1.Image = null;
                }
            }
            else
            {
                // If there is no matching record for the selected film, clear the pictureBox1
                pictureBox1.Image = null;
            }

            baglanti.Close();


        }
        private void Combo_DoluKoltukllar()
        {
            koltukiptalcombo.Items.Clear();
            koltukiptalcombo.Text = "";
           
            foreach (Control item in koltukpaneli.Controls)
            {
                if (item is Button)
                {

                    if (item.BackColor == Color.Red)
                    {

                        koltukiptalcombo.Items.Add(item.Text);
                    }
                }
            }
        }
        private void YenidenRenklendir()
        {
            foreach (Control item in koltukpaneli.Controls)
            {
                if (item is Button)
                {
                    item.BackColor = Color.White;
                }
            }
        }
        private void Veritabani_Dolukoltuklar()
        {
            OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            baglanti.Open();

            OleDbCommand sorgu = new OleDbCommand("select *from Satis_Bilgileri where FilmAdi='" + filmadicombobox.SelectedItem + "' and SalonAdi='" + salonadicombobox.Text + "' and Tarih2='" + filmtarihicombobox.SelectedItem + "' and Saat='" + filmseansicombobox.SelectedItem + "' ", baglanti);




            OleDbDataReader read = sorgu.ExecuteReader();
            while (read.Read())
            {
                foreach (Control item in koltukpaneli.Controls)
                {
                    if (item is Button)
                    {
                        if (read["koltukno"].ToString() == item.Text)
                        {

                            item.BackColor = Color.Red;
                        }

                    }

                }
            }

        }

        private void anaekran_Load(object sender, EventArgs e)
        {
            Veritabani_Dolukoltuklar();
            Combo_DoluKoltukllar();
            Boş_Koltuklar();
            FilmveSalonGetir(filmadicombobox, "Select *from Film_Bilgileri", "FilmAdi");
            FilmveSalonGetir(salonadicombobox, "Select *from salonekle", "SalonAdi");


        }


        private void Boş_Koltuklar()
        {
            sayac = 1;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Button btn = new Button();
                    btn.Size = new Size(30, 30);
                    btn.BackColor = Color.White;
                    btn.Location = new Point(j * 30 + 20, i * 30 + 30);
                    btn.Name = sayac.ToString();
                    btn.Text = sayac.ToString();
                    if (j == 5)
                    {
                        continue;
                    }
                    sayac++;
                    this.koltukpaneli.Controls.Add(btn);
                    btn.Click += Btn_Click;


                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.BackColor == Color.White)
            {
                koltuknotextbox.Text = b.Text;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            salonekle formagecis = new salonekle();
            formagecis.Show();
            this.Hide();


        }

        private void seanseklebuton_Click(object sender, EventArgs e)
        {
            seansekle formagecis = new seansekle();
            formagecis.Show();

        }

        private void cıkısbuton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void seanslistelebuton_Click(object sender, EventArgs e)
        {
            seanslistele formagecis = new seanslistele();
            formagecis.Show();


        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void satislarbuton_Click(object sender, EventArgs e)
        {
            satislar formagecis = new satislar();
            formagecis.Show();

        }

        private void filmadicombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilmAfişiGoster();
            if (filmadicombobox.SelectedItem != null && salonadicombobox.SelectedItem != null)
            {
                filmseansicombobox.Items.Clear();
                filmtarihicombobox.Items.Clear();
                salonadicombobox.Text = "";
                filmseansicombobox.Text = "";
                filmtarihicombobox.Text = "";
                foreach (Control item in groupBox3.Controls) if (item is TextBox) item.Text = "";

                Film_TarihiGetir();

                YenidenRenklendir();
                Combo_DoluKoltukllar();


                SalonAdiGetirForFilm();
            }
        }


        private void SalonAdiGetirForFilm()
        {
            salonadicombobox.Text = "";
            salonadicombobox.Items.Clear();

            // Use parameterized query to avoid SQL injection


            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb"))
            {

                connection.Open();
                string query = "select distinct SalonAdi from Seans_Bilgileri where FilmAdi=@FilmAdi";
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi", filmadicombobox.SelectedItem.ToString());

                    using (OleDbDataReader read = command.ExecuteReader())
                    {
                        while (read.Read())
                        {
                            salonadicombobox.Items.Add(read["SalonAdi"].ToString());
                        }
                    }
                }
            }
            // Set the selected salon in salonadicombobox based on the current selection in filmadicombobox
            string selectedFilm = filmadicombobox.SelectedItem.ToString();
            string selectedSalon = GetSalonForFilm(selectedFilm);
            if (!string.IsNullOrEmpty(selectedSalon))
            {
                salonadicombobox.SelectedItem = selectedSalon;
            }
        }



        private string GetSalonForFilm(string filmName)
        {
            string salonName = "";



            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb"))
            {
                connection.Open();
                string query = "select distinct SalonAdi from Seans_Bilgileri where FilmAdi=@FilmAdi";

                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi", filmName);

                    using (OleDbDataReader read = command.ExecuteReader())
                    {
                        if (read.Read())
                        {
                            salonName = read["SalonAdi"].ToString();
                        }
                    }
                }
            }

            return salonName;
        }

        private void Film_TarihiGetir()
        {
            filmtarihicombobox.Text = "";
            filmseansicombobox.Text = "";
            filmtarihicombobox.Items.Clear();
            filmseansicombobox.Items.Clear();

            string query = "SELECT * FROM Seans_Bilgileri WHERE FilmAdi=@FilmAdi AND SalonAdi=@SalonAdi";

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb"))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi", filmadicombobox.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@SalonAdi", salonadicombobox.SelectedItem.ToString());

                    using (OleDbDataReader read = command.ExecuteReader())
                    {
                        while (read.Read())
                        {
                            if (DateTime.Parse(read["Tarih"].ToString()) >= DateTime.Parse(DateTime.Now.ToShortDateString()))
                            {
                                if (!filmtarihicombobox.Items.Contains(read["Tarih"].ToString()))
                                {
                                    filmtarihicombobox.Items.Add(read["Tarih"].ToString());
                                }
                            }
                        }
                    }
                }

                // filmadicombobox ve salonadicombobox seçiliyken SeanslariGetir metodunu çağırın
                if (filmadicombobox.SelectedItem != null && salonadicombobox.SelectedItem != null)
                {
                    SeanslariGetir(filmadicombobox.SelectedItem.ToString(), salonadicombobox.SelectedItem.ToString());
                }
            }
        }
        private void salonadicombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (filmadicombobox.SelectedItem != null && salonadicombobox.SelectedItem != null)
            {
                Film_TarihiGetir();
            }
        }
        private void SeanslariGetir(string filmAdi, string salonAdi)
        {
            // filmseansicombobox'ı temizle
            filmseansicombobox.Items.Clear();

            // SQL sorgusu: Veritabanından Seans_Bilgileri tablosundan belirli bir film ve salon için seansları çek
            string query = "SELECT DISTINCT Seans FROM Seans_Bilgileri WHERE FilmAdi=@FilmAdi AND SalonAdi=@SalonAdi";

            using (OleDbConnection connection = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb"))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FilmAdi", filmAdi);
                    command.Parameters.AddWithValue("@SalonAdi", salonAdi);

                    using (OleDbDataReader read = command.ExecuteReader())
                    {
                        while (read.Read())
                        {
                            // Veritabanından gelen seansları filmseansicombobox'a ekleyin
                            filmseansicombobox.Items.Add(read["Seans"].ToString());
                        }
                    }
                }
            }
        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            YenidenRenklendir();
            Veritabani_Dolukoltuklar();
            Combo_DoluKoltukllar();
        }



        private void filmtarihicombobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
        private void biletiptalbutton_Click(object sender, EventArgs e)
        {
            if (koltukiptalcombo.Text != "")
            {
                try
                {
                    UpdateForm();
                    OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
                    baglanti.Open();

                    // Get the SatisId corresponding to the selected KoltukNo
                    string getSatisIdQuery = "SELECT SatisId FROM Satis_Bilgileri WHERE KoltukNo=@KoltukNo";
                    OleDbCommand getSatisIdCommand = new OleDbCommand(getSatisIdQuery, baglanti);
                    getSatisIdCommand.Parameters.AddWithValue("@KoltukNo", koltukiptalcombo.Text);

                    int satisId;
                    if (int.TryParse(getSatisIdCommand.ExecuteScalar()?.ToString(), out satisId))
                    {
                        // If SatisId is retrieved successfully, proceed with the deletion
                        string deleteQuery = "DELETE FROM Satis_Bilgileri WHERE SatisId=@SatisId";
                        OleDbCommand deleteCommand = new OleDbCommand(deleteQuery, baglanti);
                        deleteCommand.Parameters.AddWithValue("@SatisId", satisId);
                        deleteCommand.ExecuteNonQuery();

                        // After deletion, clear the combo and refresh the seat colors
                        koltukiptalcombo.Text = "";

                        // Eski rengini alması için koltuknotextbox'dan koltuk numarasını al
                        string koltukNo = koltuknotextbox.Text;

                        // Koltuğun eski rengine döndür
                        foreach (Control item in koltukpaneli.Controls)
                        {


                            if (item is Button && item.Text == koltukNo)
                            {
                                item.BackColor = Color.White;
                                
                                break; // Gerekli koltuğu bulduk, döngüden çık
                            }
                        }


                        YenidenRenklendir();
                        Veritabani_Dolukoltuklar();
                        Combo_DoluKoltukllar();

                        // Paneli tekrar çizerek güncel renkleri ekranda göster
                        // koltukpaneli.Invalidate();
                    }
                    else
                    {
                        MessageBox.Show("Uyarı");
                    }

                    baglanti.Close();

                }
                catch (Exception hata)
                {
                    MessageBox.Show("Hata Oluştu!!!" + hata.Message, "Uyarı");
                }
            }
            else
            {
                MessageBox.Show("Koltuk Seçimi Yapmadınız!!!", "Uyarı");
            }
            //if (koltukiptalcombo.Text != "")
            //{
            //    try
            //    {
            //        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
            //        baglanti.Open();

            //        // Delete query to remove the record
            //        string deleteQuery = "DELETE FROM Satis_Bilgileri WHERE SatisId=@SatisId";
            //        OleDbCommand deleteCommand = new OleDbCommand(deleteQuery, baglanti);
            //        deleteCommand.Parameters.AddWithValue("@SatisId", satisIdtextbox.Text);
            //        deleteCommand.ExecuteNonQuery();

            //        baglanti.Close();

            //        YenidenRenklendir();
            //        Veritabani_Dolukoltuklar();
            //        Combo_DoluKoltukllar();
            //    }
            //    catch (Exception hata)
            //    {
            //        MessageBox.Show("Hata Oluştu!!!" + hata.Message, "Uyarı");
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Koltuk Seçimi Yapmadınız!!!", "Uyarı");
            //}
        }
        private void UpdateForm()
    {
        // Formun tüm kontrollerini geçerek güncelleme işlemini yap
        foreach (Control control in Controls)
        {
            control.Refresh();
        }
    }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void satisIdtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void koltuknotextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void adtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucretcombobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void soyadtextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void biletbutton_Click(object sender, EventArgs e)
        {
            try
            {
                OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");
                baglanti.Open();
                OleDbCommand sorgu = new OleDbCommand("INSERT INTO Satis_Bilgileri (SatisId, KoltukNo, SalonAdi, FilmAdi, Tarih, Tarih2, Saat, Ad, Soyad, Ucret) VALUES (@SatisId,@KoltukNo,@SalonAdi, @FilmAdi, @Tarih, @Tarih2, @Saat, @Ad, @Soyad, @Ucret)", baglanti);
                sorgu.Parameters.AddWithValue("@SatısId", satisIdtextbox.Text);
                sorgu.Parameters.AddWithValue("@KoltukNo", koltuknotextbox.Text);
                sorgu.Parameters.AddWithValue("@SalonAdi", salonadicombobox.Text);  // Burada SalonAdi sütununa değeri ekleyin
                sorgu.Parameters.AddWithValue("@FilmAdi", filmadicombobox.Text);
                sorgu.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("dd MMMM yyyy dddd"));
                sorgu.Parameters.AddWithValue("@Tarih2", filmtarihicombobox.Text);
                sorgu.Parameters.AddWithValue("@Saat", filmseansicombobox.Text);
                sorgu.Parameters.AddWithValue("@Ad", adtextbox.Text);
                sorgu.Parameters.AddWithValue("@Soyad", soyadtextbox.Text);
                sorgu.Parameters.AddWithValue("@Ucret", ucretcombobox.Text);

                sorgu.ExecuteNonQuery();

                if (koltuknotextbox.Text != "")
                {
                    // Satış yapılıyor
                    // ...
                    olusturuluyor frm = new olusturuluyor();
                    frm.Show();
                    // rengini değiştir
                    foreach (Control item in koltukpaneli.Controls)
                    {
                        if (item is Button && item.Text == koltuknotextbox.Text)
                        {
                            // Koltuğu kırmızıya dönüştür
                            item.BackColor = Color.Red;
                            break; // Gerekli koltuğu bulduk, döngüden çık
                        }
                    }

                    // Diğer işlemler...
                    foreach (Control item in groupBox3.Controls) if (item is TextBox) item.Text = "";
                    Veritabani_Dolukoltuklar();
                    Combo_DoluKoltukllar();
                }
                else
                {
                    MessageBox.Show("Koltuk Seçimi Yapmadınız!!!", "Uyarı");
                }

                baglanti.Close();
                Veritabani_Dolukoltuklar();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata Oluştu!! " + hata.Message, "Uyarı");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
          rapor formagecis = new rapor();
            formagecis.Show();
        }

        private void koltukiptalcombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void kullanicibuton_Click(object sender, EventArgs e)
        {
            kullaniciislemleri frm = new kullaniciislemleri();
            frm.Show();
        }

        
    }
}

  