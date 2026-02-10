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
using kargo;


namespace kargo
{
    public partial class LoginPage : DevExpress.XtraEditors.XtraForm
    {
        public LoginPage()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }




        private void ApplyLanguage()
        {
            CustomerLogin.Text = Language.CustomerLogin;
            EmployeeButton.Text = Language.EmployeeButton;
            label1.Text = Language.Label1;
            Logbutton1.Text = Language.LogButton1;
            label2.Text = Language.Label2;
            SignUpButton.Text = Language.SignUpButton;
            txtBox1.Text = Language.txtBox1;
            txtBox2.Text = Language.txtBox2;
        }
        private string selectedUserType = "";



        private void EmployeeButton_Click(object sender, EventArgs e)
        {
            selectedUserType = "Employee";
        }

        private void CustomerLogin_Click(object sender, EventArgs e)
        {
            selectedUserType = "Customer";
        }

        private void SignUpButton_Click(object sender, EventArgs e)
        {
            SignUpPages signUpPages = new SignUpPages();
            signUpPages.Show();
            this.Hide();


        }


        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }


        private void Logbutton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBox1.Text) || string.IsNullOrWhiteSpace(txtBox2.Text))
            {
                XtraMessageBox.Show("Kullanıcı adı ve şifre giriniz");
                return;
            }

            if (string.IsNullOrEmpty(selectedUserType))
            {
                XtraMessageBox.Show("Lütfen kullanıcı tipini seçiniz");
                return;
            }

            string tableName = selectedUserType == "Employee"
                ? "EmployeeCourier"
                : "Giris";

            string query = $@"
        SELECT *
        FROM {tableName}
        WHERE Kullanici_adi = @username
        AND Sifre = @password";


            using (SqlConnection conn = new SqlConnection(
                   @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True"))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = txtBox1.Text.Trim();
                        cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = txtBox2.Text.Trim();

                        conn.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                XtraMessageBox.Show("Kullanıcı adı veya şifre hatalı");
                                return;
                            }

                            if (selectedUserType == "Employee")
                            {
                                employeecourier frm = new employeecourier();
                                frm.Show();
                                this.Hide();
                            }
                            else
                            {
                                int id = Convert.ToInt32(dr["Id"]);
                                string username = dr["Kullanici_adi"].ToString();

                                if (dr["email"] == DBNull.Value || string.IsNullOrWhiteSpace(dr["email"].ToString()))
                                {
                                    XtraMessageBox.Show("Bu kullanıcıya ait email bulunamadı.");
                                    return;
                                }

                                string email = dr["email"] == DBNull.Value ? "" : dr["email"].ToString();
                                string password = dr["Sifre"].ToString();
                                string adres = dr["adres"] == DBNull.Value ? "" : dr["adres"].ToString();
                              


                                currentCustomer.Set(id, username, email, password,adres);


                                CustomerForm frm = new CustomerForm();
                                frm.Show();
                                this.Hide();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        private void LoginPage_Load(object sender, EventArgs e)
        {

        }
    }
}