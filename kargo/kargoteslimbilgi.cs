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
using AForge.Video;
using AForge.Video.DirectShow;
using DevExpress.XtraEditors;
using ZXing;


namespace kargo
{
    public partial class kargoteslimbilgi : DevExpress.XtraEditors.XtraForm
    {
            FilterInfoCollection videoDevices;
            VideoCaptureDevice videoSource;
        
        public kargoteslimbilgi()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;
        }

        private void ApplyLanguage()
        {
            btnBaslat.Text = Language.btnBaslat;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
         
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count == 0)
            {
                XtraMessageBox.Show("Kamera bulunamadı");
                return;
            }

            videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += VideoSource_NewFrame;
            videoSource.Start();
        }

        bool qrOkundu = false;

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            if (qrOkundu) return; 

            Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();

            pictureBoxCamera.Invoke((MethodInvoker)delegate {
                pictureBoxCamera.Image?.Dispose(); 
                pictureBoxCamera.Image = (Bitmap)bitmap.Clone();
            });

            try
            {
                BarcodeReader reader = new BarcodeReader
                {
                    AutoRotate = true,
                    Options = new ZXing.Common.DecodingOptions
                    {
                        TryHarder = true,
                        PossibleFormats = new List<ZXing.BarcodeFormat>
        {
            ZXing.BarcodeFormat.QR_CODE
        }
                    }
                };

                var result = reader.Decode(bitmap);


                if (result != null)
                {
                    qrOkundu = true;

                    txtQr.Invoke((MethodInvoker)delegate {
                        txtQr.Text = result.Text;
                    });


                    // Kamerayı durdur
                    if (videoSource.IsRunning)
                    {
                        videoSource.SignalToStop();
                        videoSource.NewFrame -= VideoSource_NewFrame;
                    }

                    // Kargo teslim etme fonksiyonu
                    KargoTeslimEt(result.Text);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("QR okuma hatası: " + ex.Message);
            }
        }




        void KargoTeslimEt(string takipKodu)
        {
            string connStr = @"Data Source=(localdb)\MSSQLLocalDB;
                       Initial Catalog=KargoDatabase;
                       Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT TeslimAlindi FROM Kargo WHERE TakipKodu=@kod", conn);

                checkCmd.Parameters.AddWithValue("@kod", takipKodu);

                object res = checkCmd.ExecuteScalar();

                if (res == null)
                {
                    lblDurum.Text = " Kargo bulunamadı";
                    return;
                }

                if (Convert.ToBoolean(res))
                {
                    lblDurum.Text = "Kargo zaten teslim edilmiş";
                    return;
                }

                SqlCommand updateCmd = new SqlCommand(@"
            UPDATE Kargo
            SET TeslimAlindi=1,
                TeslimTarihi=GETDATE(),
                Durum='Teslim Edildi'
            WHERE TakipKodu=@kod", conn);

                updateCmd.Parameters.AddWithValue("@kod", takipKodu);
                updateCmd.ExecuteNonQuery();

                lblDurum.Text = " QR tanındı – Kargo teslim alındı";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
            base.OnFormClosing(e);
        }

        private void pictureBoxCamera_Click(object sender, EventArgs e)
        {
           
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            CustomerForm frm = new CustomerForm();
            frm.Show();
            this.Hide();
        }
    }
}
