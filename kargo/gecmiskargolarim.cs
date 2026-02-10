using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;

namespace kargo
{
    public partial class gecmiskargolarim : XtraForm
    {
        string connect = @"Data Source=(localdb)\MSSQLLocalDB;
                           Initial Catalog=KargoDatabase;
                           Integrated Security=True;";

        public gecmiskargolarim()
        {
            InitializeComponent();
        }

        private void gecmiskargolarim_Load(object sender, EventArgs e)
        {
            GridAyarla();
            KargolariGetir();
        }

    
        private void GridAyarla()
        {
            gridControl1.Dock = DockStyle.None;
            gridControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            gridControl1.MinimumSize = new Size(900, 400);
            gridControl1.MaximumSize = new Size(900, 400);

            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsBehavior.Editable = false;
        }


        private void KargolariGetir()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentCustomer.Email))
                {
                    XtraMessageBox.Show("Kullanıcı email bulunamadı");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connect))
                {
                    string query = @"
                SELECT 
                    KargoID,
                    TakipKodu,
                    Sahip,
                    Telefon,
                    Durum,
                    email,
                    olusturmaTarihi,
                    TeslimAlindi,
                    TeslimTarihi,
                    KargoFirma
                FROM Kargo
                WHERE email = @email
                ORDER BY olusturmaTarihi DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar).Value = currentCustomer.Email;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        conn.Open();
                        da.Fill(dt);

                        XtraMessageBox.Show("Kayıt sayısı: " + dt.Rows.Count);

                        gridControl1.DataSource = dt;
                        gridView1.PopulateColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message);
            }
        }



        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm frm = new CustomerForm();
            frm.Show();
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

                // Kaydedilecek dosyanın yolu ve adı
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "PDF Dosyası|*.pdf";
                saveFileDialog1.Title = "PDF olarak kaydet";
                saveFileDialog1.FileName = "Kargolarim.pdf";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog1.FileName;

                    // GridView’i PDF olarak kaydet
                    gridControl1.ExportToPdf(filePath);

                    XtraMessageBox.Show("PDF başarıyla kaydedildi:\n" + filePath);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("PDF oluşturulurken hata: " + ex.Message);
            }
        }
    }
}
