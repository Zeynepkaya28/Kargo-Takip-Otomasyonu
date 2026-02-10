using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class SignUpPages : DevExpress.XtraEditors.XtraForm
    {
        public SignUpPages()
        {
            InitializeComponent();
            ApplyLanguage(); 

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        SqlConnection conn = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True");

        private void ApplyLanguage()
        {
           SUlabel2.Text = Language.SUlabel2;
            SUlabel4.Text = Language.SUlabel4;
            SUlabel6.Text = Language.Sulabel6;
            SignUpLabel.Text = Language.SignUpLabel;
            SignUpButton2.Text = Language.SignUpButton2;

        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void SignUpButton2_Click(object sender, EventArgs e)
        {
            string email = label3.Text;
            string Kullanici_adi = label5.Text;
            string sifre = label7.Text;

            if (email=="" || Kullanici_adi == "" || sifre == "")
            {
                MessageBox.Show("Boş alan bırakma");
                return;
            }

            string query = "INSERT INTO kullanici (Kullanici_adi, Sifre ,email) VALUES (@Kullanici_adi, @sifre , @email)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Kullanici_adi", Kullanici_adi);
            cmd.Parameters.AddWithValue("@sifre", sifre);
            cmd.Parameters.AddWithValue("@email", email);


            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Kayıt başarılı");
            label5.Text = "";
            label7.Text = "";
            label3.Text = "";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {

        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            LoginPage frm = new LoginPage();
            frm.Show();
            this.Hide();

        }
    }
}