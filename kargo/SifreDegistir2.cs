using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class SifreDegistir2 : DevExpress.XtraEditors.XtraForm
    {
        public SifreDegistir2()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }
        private void ApplyLanguage()
        {
            Home.Text = Language.Home;
            labelYeniSifre.Text = Language.labelYeniSifre;
            SfrDegistirmeButonu.Text = Language.SfrDegistirmeButonu;
        }


        private void SfrDegistirmeButonu_Click(object sender, EventArgs e)
        {
            string yeniSifre = txtYeniSifre.Text;
            string yeniSifreTekrar = txtYeniSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(yeniSifre) || string.IsNullOrWhiteSpace(yeniSifreTekrar))
            {
                XtraMessageBox.Show("Lütfen her iki alanı da doldurun!");
                return;
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                XtraMessageBox.Show("Şifreler uyuşmuyor!");
                return;
            }

            // Veritabanı bağlantısı
            using (SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True"))
            {
                conn.Open();
                SqlCommand cmd;

                // Kullanıcı tipi Employee mi Customer mı? Örneğin Customer
                cmd = new SqlCommand("UPDATE Giris SET Password=@sifre WHERE Email=@email", conn);
                cmd.Parameters.AddWithValue("@sifre", yeniSifre);
                cmd.Parameters.AddWithValue("@email", currentCustomer.Email);

                int satir = cmd.ExecuteNonQuery();

                if (satir > 0)
                {
                    XtraMessageBox.Show("Şifre başarıyla güncellendi!");
                    this.Close(); // Formu kapat
                }
                else
                {
                    XtraMessageBox.Show("Şifre güncellenemedi! Lütfen tekrar deneyin.");
                }
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.Show();
            this.Hide();
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            SifreDegistir1 sfr = new SifreDegistir1();
            sfr.Show();
            this.Hide();
        }

        private void txtYeniSifre_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}