using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace kargo
{
    public partial class whereismypackage : XtraForm
    {
        SqlConnection conn = new SqlConnection(
        @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=KargoDatabase;
          Integrated Security=True");

        public whereismypackage()
        {
            InitializeComponent();
            ApplyLanguage();
            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            btnSorgula.Text = Language.btnSorgula;
            lblCargoTrackingMessage.Text = Language.lblCargoTrackingMessage;

            labelsahip.Text = Language.labelShp;
            labeltelefon.Text = Language.lblNo;
            labelKonum.Text = Language.labelKonum;
            labeldurum.Text = Language.lblDrm;
            labelTahminiSure.Text = Language.labelSure;
        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTakipKodu.Text))
            {
                XtraMessageBox.Show("Takip kodu giriniz");
                return;
            }

            try
            {
                conn.Open();

              
                using (SqlCommand cmdKargo = new SqlCommand(
                    "SELECT KargoID FROM Kargo WHERE TakipKodu = @takip", conn))
                {
                    cmdKargo.Parameters.Add("@takip", SqlDbType.VarChar)
                        .Value = txtTakipKodu.Text;

                    object sonuc = cmdKargo.ExecuteScalar();

                    if (sonuc == null)
                    {
                        XtraMessageBox.Show("Kargo bulunamadı");
                        return;
                    }

                    int kargoID = Convert.ToInt32(sonuc);

                    string sahip = "-", telefon = "-";

                    using (SqlCommand cmdSahip = new SqlCommand(
                        @"SELECT SahipAdSoyad, Telefon 
                          FROM Kargo 
                          WHERE KargoID = @kargoID", conn))
                    {
                        cmdSahip.Parameters.Add("@kargoID", SqlDbType.Int)
                            .Value = kargoID;

                        using (SqlDataReader drSahip = cmdSahip.ExecuteReader())
                        {
                            if (drSahip.Read())
                            {
                                sahip = drSahip["SahipAdSoyad"] != DBNull.Value
                                    ? drSahip["SahipAdSoyad"].ToString()
                                    : "-";

                                telefon = drSahip["Telefon"] != DBNull.Value
                                    ? drSahip["Telefon"].ToString()
                                    : "-";
                            }
                        }
                    }

                    labelsahip.Text = sahip;
                    labeltelefon.Text = telefon;

             
                    using (SqlCommand cmdSonKonum = new SqlCommand(
                        @"SELECT TOP 1 Enlem, Boylam, Tarih, Aciklama 
                          FROM KargoKonum
                          WHERE KargoID = @kargoID
                          ORDER BY Tarih DESC", conn))
                    {
                        cmdSonKonum.Parameters.Add("@kargoID", SqlDbType.Int)
                            .Value = kargoID;

                        using (SqlDataReader drKonum = cmdSonKonum.ExecuteReader())
                        {
                            if (drKonum.Read())
                            {
                                double enlem = drKonum["Enlem"] != DBNull.Value
                                    ? Convert.ToDouble(drKonum["Enlem"])
                                    : 0;

                                double boylam = drKonum["Boylam"] != DBNull.Value
                                    ? Convert.ToDouble(drKonum["Boylam"])
                                    : 0;

                                labelKonum.Text = drKonum["Aciklama"] != DBNull.Value
                                    ? drKonum["Aciklama"].ToString()
                                    : "Konum açıklaması yok";

                                DateTime sonHareket = drKonum["Tarih"] != DBNull.Value
                                    ? Convert.ToDateTime(drKonum["Tarih"])
                                    : DateTime.Now;

                                labelTahminiSure.Text = TahminiSureHesapla(sonHareket);

                                if (enlem != 0 && boylam != 0)
                                    HaritaGoster(enlem, boylam);
                            }
                            else
                            {
                                labelKonum.Text = "Konum bilgisi yok";
                                labelTahminiSure.Text = "-";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata oluştu:\n" + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        async void HaritaGoster(double enlem, double boylam)
        {
            string url = $"https://www.google.com/maps?q={enlem},{boylam}&z=15";

            await webMap.EnsureCoreWebView2Async();
            webMap.CoreWebView2.Navigate(url);
        }


        string TahminiSureHesapla(DateTime sonHareket)
        {
            double saat = (DateTime.Now - sonHareket).TotalHours;

            if (saat < 2)
                return "1 saat";
            else if (saat < 4)
                return "2 saat";
            else
                return "4+ saat";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm crm = new CustomerForm();
            crm.Show();
            this.Hide();
        }
    }
}
