using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class iletisimbilgidegistir : DevExpress.XtraEditors.XtraForm
    {
        public iletisimbilgidegistir()
        {
            InitializeComponent();

            ApplyLanguage();
            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            labladres.Text = Language.labladres;
            lablemail.Text = Language.lablemail;
            labltelefon.Text = Language.labltelefon;
            kaydetButton.Text = Language.kaydetButton;
        }

        private void iletisimbilgidegistir_Load(object sender, EventArgs e)
        {
            IletisimBilgileriniGetir();
        }

        private void IletisimBilgileriniGetir()
        {
            try
            {
                if (string.IsNullOrEmpty(currentCustomer.Email))
                {
                    XtraMessageBox.Show("Email bilgisi yok.");
                    return;
                }

                // Email ve adresi currentCustomer'dan alıyoruz
                textEdit1.Text = currentCustomer.Email;
                textEdit3.Text = string.IsNullOrEmpty(currentCustomer.adres) ? "" : currentCustomer.adres;

                // Telefon bilgisini Kargo tablosundan çekiyoruz
                string connectionString =
                    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True";

                string query = @"
                    SELECT TOP 1 Telefon
                    FROM Kargo
                    WHERE LOWER(LTRIM(RTRIM(email))) = @Email";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Parametreyi ekliyoruz
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = currentCustomer.Email.Trim().ToLower();

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        textEdit2.Text = result.ToString();
                    }
                    else
                    {
                        textEdit2.Text = ""; // Telefon bulunamazsa boş bırak
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void kaydetButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textEdit1.Text))
            {
                XtraMessageBox.Show("Email boş olamaz");
                return;
            }

            try
            {
                string connectionString =
                    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True";

                string query = @"
                    UPDATE Giris
                    SET email = @Email,
                        adres = @Adres
                    WHERE Id = @Id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = textEdit1.Text.Trim();
                    cmd.Parameters.Add("@Adres", SqlDbType.NVarChar).Value = textEdit3.Text.Trim();
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = currentCustomer.Id;

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        // currentCustomer güncelle
                        currentCustomer.Email = textEdit1.Text.Trim();
                        currentCustomer.adres = textEdit3.Text.Trim();

                        XtraMessageBox.Show("Bilgiler başarıyla güncellendi.");
                    }
                    else
                    {
                        XtraMessageBox.Show("Güncelleme başarısız oldu.");
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm customerfr = new CustomerForm();
            customerfr.Show();
            this.Hide();
        }
    }
}

