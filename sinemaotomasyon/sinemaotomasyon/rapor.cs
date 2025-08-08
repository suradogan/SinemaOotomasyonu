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
    public partial class rapor : Form
    {
        public rapor()
        {
            InitializeComponent();
            Gunluk_Kazanc(); // Form yüklenirken günlük kazancı göster
            Aylık_Kazanc();
        }
        OleDbConnection baglanti = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\dogan\\OneDrive\\Masaüstü\\snmvt.mdb");

        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        
        private void label3_Click(object sender, EventArgs e)
        {
           Gunluk_Kazanc();
        }
        
        private void Gunluk_Kazanc()
        {
            try
            {
                baglanti.Open();

                // Bugünün tarihini 'dd.MM.yyyy' formatında al
                string todayDate = DateTime.Now.ToString("dd MMMM yyyy dddd");

                // Sorguyu, kısa metin formatını ve açıkça biçimlendirmeyi kullanacak şekilde ayarla
                string query = "SELECT SUM(Ucret) FROM Satis_Bilgileri WHERE Format(Tarih, 'dd MMMM yyyy dddd') = Format(@TodayDate, 'dd MMMM yyyy dddd')";

                using (OleDbCommand command = new OleDbCommand(query, baglanti))
                {
                    // SQL enjeksiyonunu önlemek ve tarih biçimlerini işlemek için OleDbParameter kullan
                    command.Parameters.Add("@TodayDate", OleDbType.Date).Value = DateTime.Now.Date;

                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        label3.Text = Convert.ToDouble(result).ToString("C2"); // Para birimi olarak görüntüle
                    }
                    else
                    {
                        label3.Text = "0"; // Kayıt yoksa
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void Aylık_Kazanc()
        {
            try
            {
                baglanti.Open();

                // Bu ayın başlangıcını al
                DateTime firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                // Sorguyu, kısa metin formatını ve açıkça biçimlendirmeyi kullanacak şekilde ayarla
                string query = "SELECT SUM(Ucret) FROM Satis_Bilgileri WHERE Tarih2 >= @FirstDayOfMonth";

                using (OleDbCommand command = new OleDbCommand(query, baglanti))
                {
                    // SQL enjeksiyonunu önlemek ve tarih biçimlerini işlemek için OleDbParameter kullan
                    command.Parameters.Add("@FirstDayOfMonth", OleDbType.Date).Value = firstDayOfMonth;

                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        label4.Text = Convert.ToDouble(result).ToString("C2"); // Para birimi olarak görüntüle
                    }
                    else
                    {
                        label4.Text = "0"; // Kayıt yoksa
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
        private void label4_Click(object sender, EventArgs e)
        {
           Aylık_Kazanc();
        }
    }
}
