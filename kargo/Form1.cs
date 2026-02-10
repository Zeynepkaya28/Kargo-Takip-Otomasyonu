using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.Utils;
using KargoTakip;



namespace kargo
{

 

    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        public Form1()
        {

            InitializeComponent();

            photoList = new ImageList();
            photoList.ImageSize = new Size(24, 24);

            InitializeImageList();
            InitializeCustomLanguageCombo();

            ApplyLanguage();
            LanguageManager.LanguageChanged += ApplyLanguage;



        }
        private void ApplyLanguage()
        {
            LoginButton1.Text = Language.LoginButton1;
            CargoTrackingButton.Text = Language.CargoTrackingButton;
        }

        private void InitializeImageList()
        {
            photoList.Images.Clear();

           
            photoList.Images.Add(Properties.Resources.Turkey);   
            photoList.Images.Add(Properties.Resources.UK);       
            photoList.Images.Add(Properties.Resources.Germany);  
             
        }
      
           private void InitializeCustomLanguageCombo()
        {
            InitializeImageList();

            LanguageComboBox.Properties.SmallImages = photoList;
            LanguageComboBox.Properties.Items.Clear();

            LanguageComboBox.Properties.Items.Add(
                new ImageComboBoxItem("Türkçe", "tr-TR", 0));
            LanguageComboBox.Properties.Items.Add(
                new ImageComboBoxItem("English", "en-US", 1));
            LanguageComboBox.Properties.Items.Add(
                new ImageComboBoxItem("Deutsch", "de-DE", 2));

            LanguageComboBox.SelectedIndex = 0;
        }


        private void LanguageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LanguageComboBox.EditValue == null) return;

            LanguageManager.ChangeLanguage(
                LanguageComboBox.EditValue.ToString()
            );
        }




        private void CargoTrackingButton_Click(object sender, EventArgs e)
        {
            CargoTracking cargoTracking = new CargoTracking();
            cargoTracking.Show();
            this.Hide();
          

        }

        private void LoginButton1_Click(object sender, EventArgs e)
        {

            try
            {
                LoginPage lp = new LoginPage();
                lp.Show();
                this.Hide(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message + "\n\n" + ex.StackTrace,
                    "GERÇEK HATA"
                );
            }
        }

           

    

      
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }

      
    }
}
