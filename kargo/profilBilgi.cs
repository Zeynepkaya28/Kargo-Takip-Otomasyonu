using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class profilBilgi : DevExpress.XtraEditors.XtraForm
    {
        public profilBilgi()
        {
            InitializeComponent();
            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

       
        private void ApplyLanguage()
        {
            lablKullaniciAdi.Text = Language.lablKullanici;
            label2.Text = Language.lablemail;
            label3.Text = Language.labladres;

        }


        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void profilBilgi_Load(object sender, EventArgs e)
        {
            textEdit1.Text = currentCustomer.Username;
            textEdit2.Text = currentCustomer.Email;
            textEdit3.Text = currentCustomer.adres;
        }

        private void sfrblgi_Click(object sender, EventArgs e)
        {
            profileInfo prflınf = new profileInfo();
            prflınf.Show();
            this.Hide();
        }

        private void textEdit3_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm crm = new CustomerForm();
            crm.Show();
            this.Hide();
        }
    }
}