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
using DevExpress.Xpo.DB;
using DevExpress.XtraEditors;
using Microsoft.Web.WebView2.Core;



namespace kargo
{
    
    public partial class courier : DevExpress.XtraEditors.XtraForm
    { 
        
        double selectedLat = 0;
         double selectedLng = 0;
        
        
        public courier()
        {
            InitializeComponent();

            ApplyLanguage();

            LanguageManager.LanguageChanged += ApplyLanguage;

        }


        SqlConnection conn = new SqlConnection( @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDatabase;Integrated Security=True");

        private void ApplyLanguage()
        {
            labelcourier.Text = Language.labelemployeecourier;
            btnExit.Text = Language.btnExit;
            btnupdate.Text = Language.btnupdate;



        }
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTrackingNo.Text))
            {
                XtraMessageBox.Show("Lütfen takip numarası giriniz");
                return;
            }

            try
            {
                conn.Open();

                
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT Id FROM Kargo WHERE TrackingNo = @trackingNo", conn);

                checkCmd.Parameters.AddWithValue("@trackingNo", txtTrackingNo.Text);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                {
                    XtraMessageBox.Show("Bu takip numarasına ait kargo bulunamadı");
                    return;
                }

                
                double latitude = 41.0082;
                double longitude = 28.9784;

               
                SqlCommand updateCmd = new SqlCommand(
                    @"UPDATE Cargo
              SET Latitude = @lat,
                  Longitude = @lng,
                  Status = 'Yolda',
                  LastUpdate = GETDATE()
              WHERE TrackingNo = @trackingNo", conn);

                updateCmd.Parameters.AddWithValue("@lat", latitude);
                updateCmd.Parameters.AddWithValue("@lng", longitude);
                updateCmd.Parameters.AddWithValue("@trackingNo", txtTrackingNo.Text);

                updateCmd.ExecuteNonQuery();

                XtraMessageBox.Show("Kargo konumu güncellendi");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private async void employeecourier_Load(object sender, EventArgs e)
        {
            await webView21.EnsureCoreWebView2Async(null);

            webView21.CoreWebView2.WebMessageReceived += WebView21_WebMessageReceived;

            string html = @"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<title>Google Maps</title>
<style>
  html, body, #map { height: 100%; margin: 0; padding: 0; }
</style>

<script src='https://maps.googleapis.com/maps/api/js?key=YOUR_API_KEY'></script>

<script>
let map;
let marker;

function initMap() {
  map = new google.maps.Map(document.getElementById('map'), {
    center: { lat: 41.0082, lng: 28.9784 },
    zoom: 12
  });

  map.addListener('click', function(e) {
    placeMarker(e.latLng);
    window.chrome.webview.postMessage(
      e.latLng.lat() + ',' + e.latLng.lng()
    );
  });
}

function placeMarker(location) {
  if (marker) marker.setMap(null);
  marker = new google.maps.Marker({
    position: location,
    map: map
  });
}

window.onload = initMap;
</script>
</head>
<body>
<div id='map'></div>
</body>
</html>";

            webView21.NavigateToString(html);

        }
        private void WebView21_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();
            string[] parts = message.Split(',');

            selectedLat = Convert.ToDouble(parts[0]);
            selectedLng = Convert.ToDouble(parts[1]);
        }

        private void btnCreateCargo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTrackingNo.Text))
            {
                XtraMessageBox.Show("Lütfen takip numarası giriniz");
                return;
            }

            SqlConnection conn = new SqlConnection(
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KargoDataBase;Integrated Security=True");

            
            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Shipment WHERE TrackingNo = @trackingNo", conn);

            checkCmd.Parameters.AddWithValue("@trackingNo", txtAddTrackinNo.Text);

            conn.Open();
            int exists = (int)checkCmd.ExecuteScalar();

            if (exists > 0)
            {
                conn.Close();
                XtraMessageBox.Show("Bu takip numarası zaten mevcut");
                return;
            }

            
            SqlCommand insertCmd = new SqlCommand(
                @"INSERT INTO Shipment (TrackingNo, LastUpdate)
          VALUES (@trackingNo, GETDATE())", conn);

            insertCmd.Parameters.AddWithValue("@trackingNo", txtAddTrackinNo.Text);

            insertCmd.ExecuteNonQuery();
            conn.Close();

            XtraMessageBox.Show("Kargo başarıyla oluşturuldu");
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= ApplyLanguage;
            base.OnFormClosed(e);
        }

        private void txtTrackingNo_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            employeecourier frm = new employeecourier();
            frm.Show();
        }
    }
}