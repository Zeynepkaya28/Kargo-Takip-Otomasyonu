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
    public partial class profileInfo : DevExpress.XtraEditors.XtraForm
    {
        public profileInfo()
        {
            InitializeComponent();
        }
      
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            profilBilgi prf = new profilBilgi();
            prf.Show();
            this.Hide();
        }

        private void profileInfo_Load(object sender, EventArgs e)
        {
           
                textEdit1.Text = currentCustomer.Username;
                textEdit2.Text = currentCustomer.Sifre;
            
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textEdit2_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}