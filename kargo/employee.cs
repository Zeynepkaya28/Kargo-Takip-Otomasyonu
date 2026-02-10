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
using ZXing;
using ZXing.Common;
using QRCoder;


namespace kargo
{
    public partial class employee : DevExpress.XtraEditors.XtraForm
    {
        public employee()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        string connect = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True;\r\n";

        private void ApplyLanguage()
        {

            labeltakipnoolstr.Text = Language.labeltakipnoolstr;
            kargofrmsgrnz.Text = Language.kargofrmsgrnz;
            mailadrsgrnz.Text = Language.mailadrsgrnz;
            tlfnnogrnz.Text = Language.tlfnnogrnz;
            buttonolstr.Text = Language.buttonolstr;
        }
 private void buttonolstr_Click(object sender,EventArgs e) { 
            
            
            if (string.IsNullOrWhiteSpace(textEdit1.Text) ||
                string.IsNullOrWhiteSpace(textEdit2.Text) ||
                string.IsNullOrWhiteSpace(textEdit3.Text) ||
                string.IsNullOrWhiteSpace(textEdit4.Text))
            {
                XtraMessageBox.Show("Lütfen tüm alanları doldurun ",
                                    "Uyarı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    string query = @"INSERT INTO Kargo (takipKodu,KargoFirması , email, TelefonNo)
                             VALUES (@ad, @soyad, @email, @sifre)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@takipKodu", textEdit1.Text.Trim());
                        cmd.Parameters.AddWithValue("@KargoFirması", textEdit2.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", textEdit3.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefonNo", textEdit4.Text.Trim());

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        QROlustur(textEdit1.Text);

                    }
                }

                XtraMessageBox.Show("Çalışan başarıyla eklendi ",
                                    "Başarılı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

              
                textEdit1.Text = "";
                textEdit2.Text = "";
                textEdit3.Text = "";
                textEdit4.Text = "";
            }
            catch (SqlException ex)
            {
                XtraMessageBox.Show("Veritabanı hatası:\n" + ex.Message,
                                    "SQL Hatası",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Beklenmeyen hata:\n" + ex.Message,
                                    "Hata",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
            }
        }
        void QROlustur(string takipKodu)
        {
            QRCodeGenerator qr = new QRCodeGenerator();
            QRCodeData data = qr.CreateQrCode(takipKodu, QRCodeGenerator.ECCLevel.Q);
            QRCode code = new QRCode(data);

            Bitmap qrImage = code.GetGraphic(5);
            pictureEditQR.Image = qrImage;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            employeecourier frm = new employeecourier();
            frm.Show();
        }
    }
}
