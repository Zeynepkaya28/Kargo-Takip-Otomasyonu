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
    public partial class employeecourier : DevExpress.XtraEditors.XtraForm
    {
        public employeecourier()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }


        private void ApplyLanguage()
        {
            employeebutton1.Text = Language.employeeButton1;
            courierbutton.Text = Language.courierButton;
        }
        private void employeebutton1_Click(object sender, EventArgs e)
        {
            employee employeeform = new employee();
            employeeform.Show();
            this.Hide();

        }

        private void courierbutton_Click(object sender, EventArgs e)
        {
              courier employeeform = new courier();
            employeeform.Show();
            this.Hide();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            LoginPage frm = new LoginPage();
            frm.Show();
            this.Hide();
        }
    }
}