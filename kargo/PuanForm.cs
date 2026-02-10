using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;

namespace kargo
{
    public partial class PuanForm : DevExpress.XtraEditors.XtraForm
    {

        private string connect = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True";

        public PuanForm()
        {
            InitializeComponent();

            ApplyLanguage();
            LanguageManager.LanguageChanged += ApplyLanguage;


            this.Load += PuanForm_Load;
        }

        private void ApplyLanguage()
        {
            labeltplmpuan.Text = Language.labeltplmpuan;
        }

        private void PuanForm_Load(object sender, EventArgs e)
        {
            FirmaBazliPuanlariGetir();
        }

        private void FirmaBazliPuanlariGetir()
        {
            // Email kontrolü
            if (string.IsNullOrEmpty(currentCustomer.Email))
            {
                MessageBox.Show("Email bilgisi boş!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connect))
            {
                string query = @"
                    SELECT 
                        KargoFirma,
                        COUNT(*) AS KargoSayisi,
                        SUM(CASE 
                                WHEN KargoFirma = 'Aras Kargo' THEN 1
                                WHEN KargoFirma = 'PTT' THEN 1
                                WHEN KargoFirma = 'Yurtiçi Kargo' THEN 1
                                WHEN KargoFirma = 'Sürat Kargo' THEN 1
                                WHEN KargoFirma = 'MNG Kargo' THEN 1
                                WHEN KargoFirma = 'UPS Kargo' THEN 1
                                WHEN KargoFirma = 'DHL Kargo' THEN 1
                                WHEN KargoFirma = 'FedEx Kargo' THEN 1
                                WHEN KargoFirma = 'Trendyol Express' THEN 1
                                WHEN KargoFirma = 'Hepsijet' THEN 1
                                ELSE 0
                            END) AS Puan
                    FROM Kargo
                    WHERE email = @email
                    GROUP BY KargoFirma";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@email", currentCustomer.Email);

                DataTable dt = new DataTable();
                da.Fill(dt);


                gridControl1.DataSource = dt;
                gridControl1.MainView.PopulateColumns();


                int toplamPuan = dt.AsEnumerable().Sum(r => r.Field<int>("Puan"));
                labeltplmpuan.Text = $"Toplam Puan: {toplamPuan}";
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm customerfr = new CustomerForm();
            customerfr.Show();
            this.Hide();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridView1.RowCount == 0)
                {
                    XtraMessageBox.Show("PDF olarak kaydedilecek veri yok.");
                    return;
                }

                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "PDF Dosyası|*.pdf";
                saveFileDialog1.Title = "PDF olarak kaydet";
                saveFileDialog1.FileName = $"Puanlar_{currentCustomer.Username}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog1.FileName;

                    // GridControl’ü PDF olarak kaydet
                    gridControl1.ExportToPdf(filePath);

                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("PDF oluşturulurken hata: " + ex.Message);
            }
        }
            }
}