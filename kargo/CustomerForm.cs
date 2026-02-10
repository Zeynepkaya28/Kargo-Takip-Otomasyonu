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
using DevExpress.XtraGrid;

namespace kargo
{
    public partial class CustomerForm : DevExpress.XtraEditors.XtraForm
    {

        string connect = @"Data Source=(localdb)\MSSQLLocalDB;
                   Initial Catalog=KargoDatabase;
                   Integrated Security=True;";

        public CustomerForm()
        {
            InitializeComponent();
            ApplyLanguage(); 

            LanguageManager.LanguageChanged += ApplyLanguage;
        }


        private void ApplyLanguage()
        {
            textBox1.Text = Language.textBox1;
            CargoInfoButton.Text = Language.CargoInfoButton;
            accordionControlElement1.Text = Language.accordionControlElement1;
            accordionControlElement2.Text = Language.accordionControlElement2;
            accordionControlElement3.Text = Language.accordionControlElement3;
            accordionControlElement4.Text = Language.accordionControlElement4;
            accordionControlElement5.Text = Language.accordionControlElement5;
            accordionControlElement6.Text = Language.accordionControlElement6;
            accordionControlElement7.Text = Language.accordionControlElement7;
            


        }


        private void accordionControl1_Click(object sender, EventArgs e)
        {
            

        }

        private void accordionControlElement3_Click(object sender, EventArgs e)
        {
            profilBilgi profil = new profilBilgi();
            profil.Show();
            this.Hide();


        }

        private void accordionControlElement2_Click(object sender, EventArgs e)
        {

        }

        private void accordionControlElement5_Click(object sender, EventArgs e)
        {
            iletisimbilgidegistir iletisim = new iletisimbilgidegistir();
            iletisim.Show();
            this.Hide();

        }

        private void accordionControlElement1_Click(object sender, EventArgs e)
        {

        }

      

        private void buttonToggle_Click(object sender, EventArgs e)
        {
            if (ök.Visible)
            {
           
                ök.Visible = false;
                buttonToggle.Text = ">";
            }
            else
            {
                
                ök.Visible = true;
                buttonToggle.Text = "<"; 
            }
        }

      
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
         
        }

        private void CargoInfoButton_Click(object sender, EventArgs e)
        {
            whereismypackage whrmypckg = new whereismypackage();
            whrmypckg.Show();
            this.Hide();
            
        }

        private void accordionControlElement9_Click(object sender, EventArgs e)
        {
            currentCustomer.Clear();
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

       
 }

        private void accordionControlElement6_Click(object sender, EventArgs e)
        {
            gecmiskargolarim gecmiskargo = new gecmiskargolarim();
            gecmiskargo.Show();
            this.Hide();

        }

        private void accordionControlElement7_Click(object sender, EventArgs e)
        {
            PuanForm puanform = new PuanForm();
            puanform.Show();
            this.Hide();
        }

        private void accordionControlElement10_Click(object sender, EventArgs e)
        {
            kargoteslimbilgi krgtslmınf = new kargoteslimbilgi();
            krgtslmınf.Show();
            this.Hide();
        }

        private void accordionControlElement4_Click(object sender, EventArgs e)
        {
            SifreDegistir1 sfrdgstr = new SifreDegistir1();
            sfrdgstr.Show();
            this.Hide();
        }
    }






    }


