using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors.ColorPick.Picker;
using Microsoft.Web.WebView2.WinForms;
using kargo;

namespace KargoTakip
{
    public partial class CargoTracking : Form
    {
        SqlConnection conn = new SqlConnection(
        @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=KargoDatabase;
          Integrated Security=True");


        public CargoTracking()
        {
            InitializeComponent();
            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            labelThmnSr.Text = Language.labelSure;
            labelKnm.Text = Language.labelKonum;
            btnSorgula.Text = Language.btnSorgula;
            labelshp.Text = Language.labelShp;
            labeltlphn.Text = Language.labltelefon;
            labeldrm.Text = Language.lblDrm;

        }

        private void btnSorgula_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTakipKodu.Text))
            {
                MessageBox.Show("Takip kodu giriniz");
                return;
            }

            string sql = @"
        SELECT k.Sahip, k.Telefon, k.Durum, kk.Enlem, kk.Boylam, kk.Aciklama, kk.Tarih
        FROM dbo.Kargo k
        LEFT JOIN dbo.KargoKonum kk
            ON k.KargoID = kk.KargoID
        WHERE LTRIM(RTRIM(k.TakipKodu)) = LTRIM(RTRIM(@takipKodu))
        ORDER BY kk.Tarih DESC;
    ";

            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@takipKodu", txtTakipKodu.Text.Trim());

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                // Önce DataTable oluştur, sadece Açıklama ve Tarih sütunları
                DataTable dtGrid = new DataTable();
                dtGrid.Columns.Add("Aciklama", typeof(string));
                dtGrid.Columns.Add("Tarih", typeof(DateTime));

                DataRow firstRow = null;

                while (dr.Read())
                {
                    // Grid için satır ekle
                    dtGrid.Rows.Add(
                        dr["Aciklama"] != DBNull.Value ? dr["Aciklama"].ToString() : "",
                        dr["Tarih"] != DBNull.Value ? Convert.ToDateTime(dr["Tarih"]) : (object)DBNull.Value
                    );

                    // Label için sadece ilk satır
                    if (firstRow == null)
                    {
                        firstRow = dtGrid.Rows[0];
                        label7.Text = dr["Sahip"].ToString();
                        label6.Text = dr["Telefon"].ToString();
                        label5.Text = dr["Durum"].ToString();

                        if (dr["Tarih"] != DBNull.Value)
                            label1.Text = TahminiSureHesapla(Convert.ToDateTime(dr["Tarih"]));
                        else
                            label1.Text = "-";

                        if (dr["Enlem"] != DBNull.Value && dr["Boylam"] != DBNull.Value)
                        {
                            double enlem = Convert.ToDouble(dr["Enlem"]);
                            double boylam = Convert.ToDouble(dr["Boylam"]);
                            labelKnm.Text = dr["Aciklama"].ToString();
                            HaritaGoster(enlem, boylam);
                        }
                        else
                        {
                            label3.Text = "Konum bilgisi yok";
                        }
                    }
                }

                dr.Close();

                // GridControl'e ata
                gridKonum.DataSource = dtGrid;

                // GridView sütun başlıklarını ayarla
                gridViewKonum.PopulateColumns();
                if (gridViewKonum.Columns["Aciklama"] != null)
                    gridViewKonum.Columns["Aciklama"].Caption = "Açıklama";

                if (gridViewKonum.Columns["Tarih"] != null)
                    gridViewKonum.Columns["Tarih"].Caption = "Oluşturma Tarihi";

                if (dtGrid.Rows.Count == 0)
                {
                    MessageBox.Show("Kargo bulunamadı");
                    gridKonum.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }





        void HaritaGoster(double enlem, double boylam)
            {
                if (webMap.CoreWebView2 == null)
                    return;

                string url = $"https://www.google.com/maps?q={enlem},{boylam}&z=15";
                webMap.CoreWebView2.Navigate(url);
            }


            string TahminiSureHesapla(DateTime sonHareket)
            {
                double saat = (DateTime.Now - sonHareket).TotalHours;

                if (saat < 1)
                    return "1 saat içinde";
                else if (saat < 3)
                    return "1-3 saat içinde";
                else if (saat < 6)
                    return "3-6 saat içinde";
                else if (saat < 12)
                    return "6-12 saat içinde";
                else
                    return "12 saatten fazla";
            }
        
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private async void CargoTracking_Load(object sender, EventArgs e)
        {
            await webMap.EnsureCoreWebView2Async();

        }
    }
}
