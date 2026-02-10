using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class SifreDegistir1 : DevExpress.XtraEditors.XtraForm
    {

        private string generatedCode = "";
        public SifreDegistir1()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            SifreDegistirButton.Text = Language.SifreDegistirButton1;
            labelMailKod.Text = Language.labelMailKod;
            button1.Text = Language.SfrDegistirmeButonu;
        }



        private void Button1_Click(object sender, EventArgs e)
        {
            if (txtKod.Text == generatedCode)
            {
                
                SifreDegistir2 form2 = new SifreDegistir2();
                form2.Show();
                this.Hide();
            }
            else
            {
                XtraMessageBox.Show("Girilen kod yanlış!");
            }
        }


        private void SifreDegistirButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentCustomer.Email))
            {
                XtraMessageBox.Show("Kullanıcı mail bilgisi bulunamadı.");
                return;
            }

            
            Random rnd = new Random();
            generatedCode = rnd.Next(100000, 999999).ToString();

            try
            {
                System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                mail.From = new System.Net.Mail.MailAddress("seninmail@gmail.com");
                mail.To.Add(currentCustomer.Email);
                mail.Subject = "Şifre değişim kodu";
                mail.Body = "Şifre değişim kodunuz: " + generatedCode;

                System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new System.Net.NetworkCredential("seninmail@gmail.com", "smtp");
                smtp.EnableSsl = true;
                smtp.Send(mail);

                XtraMessageBox.Show("Kod mailinize gönderildi!");
            }
            catch (Exception ex)
            {
            
                XtraMessageBox.Show("Mail gönderilemedi: " + ex.ToString());
            }
        }
        

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm customerfr = new CustomerForm();
            customerfr.Show();
            this.Hide();
        }

        private void txtKod_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}