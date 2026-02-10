using System;
using System.Windows.Forms;

namespace kargo
{
    partial class whereismypackage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.xtraScrollableControl1 = new DevExpress.XtraEditors.XtraScrollableControl();
            this.webMap = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.btnSorgula = new DevExpress.XtraEditors.SimpleButton();
            this.txtTakipKodu = new DevExpress.XtraEditors.TextEdit();
            this.gridKonum = new DevExpress.XtraGrid.GridControl();
            this.gridViewKonum = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.Tarih = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Açıklama = new DevExpress.XtraGrid.Columns.GridColumn();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.lblCargoTrackingMessage = new System.Windows.Forms.Label();
            this.KargoInfo = new DevExpress.XtraEditors.GroupControl();
            this.label1 = new System.Windows.Forms.Label();
            this.labelTahminiSure = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelKonum = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.labeldurum = new System.Windows.Forms.Label();
            this.labeltelefon = new System.Windows.Forms.Label();
            this.labelsahip = new System.Windows.Forms.Label();
            this.xtraScrollableControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webMap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipKodu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKonum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKonum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.KargoInfo)).BeginInit();
            this.KargoInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // xtraScrollableControl1
            // 
            this.xtraScrollableControl1.Controls.Add(this.webMap);
            this.xtraScrollableControl1.Controls.Add(this.btnSorgula);
            this.xtraScrollableControl1.Controls.Add(this.txtTakipKodu);
            this.xtraScrollableControl1.Controls.Add(this.gridKonum);
            this.xtraScrollableControl1.Controls.Add(this.simpleButton1);
            this.xtraScrollableControl1.Controls.Add(this.lblCargoTrackingMessage);
            this.xtraScrollableControl1.Controls.Add(this.KargoInfo);
            this.xtraScrollableControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraScrollableControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraScrollableControl1.Name = "xtraScrollableControl1";
            this.xtraScrollableControl1.Size = new System.Drawing.Size(1020, 785);
            this.xtraScrollableControl1.TabIndex = 1;
            // 
            // webMap
            // 
            this.webMap.AllowExternalDrop = true;
            this.webMap.CreationProperties = null;
            this.webMap.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webMap.Location = new System.Drawing.Point(500, 317);
            this.webMap.Name = "webMap";
            this.webMap.Size = new System.Drawing.Size(467, 512);
            this.webMap.TabIndex = 17;
            this.webMap.ZoomFactor = 1D;
            // 
            // btnSorgula
            // 
            this.btnSorgula.Appearance.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSorgula.Appearance.Options.UseFont = true;
            this.btnSorgula.Location = new System.Drawing.Point(838, 174);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(112, 40);
            this.btnSorgula.TabIndex = 16;
            this.btnSorgula.Text = "Sorgula";
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);
            // 
            // txtTakipKodu
            // 
            this.txtTakipKodu.Location = new System.Drawing.Point(177, 192);
            this.txtTakipKodu.Name = "txtTakipKodu";
            this.txtTakipKodu.Size = new System.Drawing.Size(625, 22);
            this.txtTakipKodu.TabIndex = 15;
            // 
            // gridKonum
            // 
            this.gridKonum.Location = new System.Drawing.Point(12, 835);
            this.gridKonum.MainView = this.gridViewKonum;
            this.gridKonum.Name = "gridKonum";
            this.gridKonum.Size = new System.Drawing.Size(999, 215);
            this.gridKonum.TabIndex = 14;
            this.gridKonum.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewKonum});
            // 
            // gridViewKonum
            // 
            this.gridViewKonum.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Tarih,
            this.Açıklama});
            this.gridViewKonum.GridControl = this.gridKonum;
            this.gridViewKonum.Name = "gridViewKonum";
            // 
            // Tarih
            // 
            this.Tarih.Caption = "Tarih";
            this.Tarih.MinWidth = 25;
            this.Tarih.Name = "Tarih";
            this.Tarih.Visible = true;
            this.Tarih.VisibleIndex = 0;
            this.Tarih.Width = 94;
            // 
            // Açıklama
            // 
            this.Açıklama.Caption = "Açıklama";
            this.Açıklama.MinWidth = 25;
            this.Açıklama.Name = "Açıklama";
            this.Açıklama.Visible = true;
            this.Açıklama.VisibleIndex = 1;
            this.Açıklama.Width = 94;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(21, 12);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(45, 44);
            this.simpleButton1.TabIndex = 13;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // lblCargoTrackingMessage
            // 
            this.lblCargoTrackingMessage.AutoSize = true;
            this.lblCargoTrackingMessage.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCargoTrackingMessage.Location = new System.Drawing.Point(369, 51);
            this.lblCargoTrackingMessage.Name = "lblCargoTrackingMessage";
            this.lblCargoTrackingMessage.Size = new System.Drawing.Size(249, 52);
            this.lblCargoTrackingMessage.TabIndex = 12;
            this.lblCargoTrackingMessage.Text = "Kargo Takip";
            // 
            // KargoInfo
            // 
            this.KargoInfo.Controls.Add(this.label1);
            this.KargoInfo.Controls.Add(this.labelTahminiSure);
            this.KargoInfo.Controls.Add(this.label3);
            this.KargoInfo.Controls.Add(this.labelKonum);
            this.KargoInfo.Controls.Add(this.label5);
            this.KargoInfo.Controls.Add(this.label6);
            this.KargoInfo.Controls.Add(this.label7);
            this.KargoInfo.Controls.Add(this.labeldurum);
            this.KargoInfo.Controls.Add(this.labeltelefon);
            this.KargoInfo.Controls.Add(this.labelsahip);
            this.KargoInfo.Location = new System.Drawing.Point(3, 317);
            this.KargoInfo.Name = "KargoInfo";
            this.KargoInfo.Size = new System.Drawing.Size(491, 512);
            this.KargoInfo.TabIndex = 8;
            this.KargoInfo.Text = "Kargo Bilgileri";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(309, 411);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 24);
            this.label1.TabIndex = 9;
            this.label1.Text = "label8";
            // 
            // labelTahminiSure
            // 
            this.labelTahminiSure.AutoSize = true;
            this.labelTahminiSure.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelTahminiSure.Location = new System.Drawing.Point(19, 404);
            this.labelTahminiSure.Name = "labelTahminiSure";
            this.labelTahminiSure.Size = new System.Drawing.Size(180, 34);
            this.labelTahminiSure.TabIndex = 8;
            this.labelTahminiSure.Text = "Tahmini Süre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(238, 289);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 24);
            this.label3.TabIndex = 7;
            this.label3.Text = "label6";
            // 
            // labelKonum
            // 
            this.labelKonum.AutoSize = true;
            this.labelKonum.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelKonum.Location = new System.Drawing.Point(18, 282);
            this.labelKonum.Name = "labelKonum";
            this.labelKonum.Size = new System.Drawing.Size(102, 34);
            this.labelKonum.TabIndex = 6;
            this.labelKonum.Text = "Konum";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(238, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 24);
            this.label5.TabIndex = 5;
            this.label5.Text = "label7";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(228, 140);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 24);
            this.label6.TabIndex = 4;
            this.label6.Text = "label6";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(238, 63);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 24);
            this.label7.TabIndex = 3;
            this.label7.Text = "label5";
            // 
            // labeldurum
            // 
            this.labeldurum.AutoSize = true;
            this.labeldurum.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labeldurum.Location = new System.Drawing.Point(20, 204);
            this.labeldurum.Name = "labeldurum";
            this.labeldurum.Size = new System.Drawing.Size(100, 34);
            this.labeldurum.TabIndex = 2;
            this.labeldurum.Text = "Durum";
            // 
            // labeltelefon
            // 
            this.labeltelefon.AutoSize = true;
            this.labeltelefon.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labeltelefon.Location = new System.Drawing.Point(19, 130);
            this.labeltelefon.Name = "labeltelefon";
            this.labeltelefon.Size = new System.Drawing.Size(107, 34);
            this.labeltelefon.TabIndex = 1;
            this.labeltelefon.Text = "Telefon";
            // 
            // labelsahip
            // 
            this.labelsahip.AutoSize = true;
            this.labelsahip.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelsahip.Location = new System.Drawing.Point(19, 53);
            this.labelsahip.Name = "labelsahip";
            this.labelsahip.Size = new System.Drawing.Size(83, 34);
            this.labelsahip.TabIndex = 0;
            this.labelsahip.Text = "Sahip";
            // 
            // whereismypackage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 785);
            this.Controls.Add(this.xtraScrollableControl1);
            this.Name = "whereismypackage";
            this.Text = "whereismypackage";
            this.xtraScrollableControl1.ResumeLayout(false);
            this.xtraScrollableControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webMap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipKodu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKonum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKonum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.KargoInfo)).EndInit();
            this.KargoInfo.ResumeLayout(false);
            this.KargoInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.XtraScrollableControl xtraScrollableControl1;
        private DevExpress.XtraEditors.SimpleButton btnSorgula;
        private DevExpress.XtraEditors.TextEdit txtTakipKodu;
        private DevExpress.XtraGrid.GridControl gridKonum;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKonum;
        private DevExpress.XtraGrid.Columns.GridColumn Tarih;
        private DevExpress.XtraGrid.Columns.GridColumn Açıklama;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label lblCargoTrackingMessage;
        private DevExpress.XtraEditors.GroupControl KargoInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelTahminiSure;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelKonum;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label labeldurum;
        private System.Windows.Forms.Label labeltelefon;
        private System.Windows.Forms.Label labelsahip;
        private Microsoft.Web.WebView2.WinForms.WebView2 webMap;

        public WebBrowserDocumentCompletedEventHandler webMap_DocumentCompleted { get; private set; }
        public EventHandler xtraScrollableControl1_Click { get; private set; }
     
        public EventHandler txtTakipKodu_EditValueChanged { get; private set; }
        
    }
}