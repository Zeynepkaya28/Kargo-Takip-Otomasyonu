using System;

namespace KargoTakip
{
    partial class CargoTracking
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
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.label1 = new System.Windows.Forms.Label();
            this.labelThmnSr = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelKnm = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.labeldrm = new System.Windows.Forms.Label();
            this.labeltlphn = new System.Windows.Forms.Label();
            this.labelshp = new System.Windows.Forms.Label();
            this.xtraScrollableControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webMap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipKodu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKonum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKonum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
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
            this.xtraScrollableControl1.Controls.Add(this.groupControl1);
            this.xtraScrollableControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraScrollableControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraScrollableControl1.Name = "xtraScrollableControl1";
            this.xtraScrollableControl1.Size = new System.Drawing.Size(1065, 1055);
            this.xtraScrollableControl1.TabIndex = 1;
            // 
            // webMap
            // 
            this.webMap.AllowExternalDrop = true;
            this.webMap.CreationProperties = null;
            this.webMap.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webMap.Location = new System.Drawing.Point(688, 317);
            this.webMap.Name = "webMap";
            this.webMap.Size = new System.Drawing.Size(563, 512);
            this.webMap.TabIndex = 17;
            this.webMap.ZoomFactor = 1D;
            // 
            // btnSorgula
            // 
            this.btnSorgula.Appearance.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSorgula.Appearance.Options.UseFont = true;
            this.btnSorgula.Location = new System.Drawing.Point(1095, 163);
            this.btnSorgula.Name = "btnSorgula";
            this.btnSorgula.Size = new System.Drawing.Size(146, 40);
            this.btnSorgula.TabIndex = 16;
            this.btnSorgula.Text = "Sorgula";
            this.btnSorgula.Click += new System.EventHandler(this.btnSorgula_Click);
            // 
            // txtTakipKodu
            // 
            this.txtTakipKodu.Location = new System.Drawing.Point(230, 180);
            this.txtTakipKodu.Name = "txtTakipKodu";
            this.txtTakipKodu.Size = new System.Drawing.Size(816, 22);
            this.txtTakipKodu.TabIndex = 15;
            // 
            // gridKonum
            // 
            this.gridKonum.Location = new System.Drawing.Point(16, 835);
            this.gridKonum.MainView = this.gridViewKonum;
            this.gridKonum.Name = "gridKonum";
            this.gridKonum.Size = new System.Drawing.Size(1305, 215);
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
            this.gridViewKonum.OptionsEditForm.PopupEditFormWidth = 1045;
            // 
            // Tarih
            // 
            this.Tarih.Caption = "Tarih";
            this.Tarih.MinWidth = 33;
            this.Tarih.Name = "Tarih";
            this.Tarih.Visible = true;
            this.Tarih.VisibleIndex = 0;
            this.Tarih.Width = 122;
            // 
            // Açıklama
            // 
            this.Açıklama.Caption = "Açıklama";
            this.Açıklama.MinWidth = 33;
            this.Açıklama.Name = "Açıklama";
            this.Açıklama.Visible = true;
            this.Açıklama.VisibleIndex = 1;
            this.Açıklama.Width = 122;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(27, 12);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(58, 44);
            this.simpleButton1.TabIndex = 13;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // lblCargoTrackingMessage
            // 
            this.lblCargoTrackingMessage.AutoSize = true;
            this.lblCargoTrackingMessage.Font = new System.Drawing.Font("Tahoma", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCargoTrackingMessage.Location = new System.Drawing.Point(482, 51);
            this.lblCargoTrackingMessage.Name = "lblCargoTrackingMessage";
            this.lblCargoTrackingMessage.Size = new System.Drawing.Size(249, 52);
            this.lblCargoTrackingMessage.TabIndex = 12;
            this.lblCargoTrackingMessage.Text = "Kargo Takip";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.label1);
            this.groupControl1.Controls.Add(this.labelThmnSr);
            this.groupControl1.Controls.Add(this.label3);
            this.groupControl1.Controls.Add(this.labelKnm);
            this.groupControl1.Controls.Add(this.label5);
            this.groupControl1.Controls.Add(this.label6);
            this.groupControl1.Controls.Add(this.label7);
            this.groupControl1.Controls.Add(this.labeldrm);
            this.groupControl1.Controls.Add(this.labeltlphn);
            this.groupControl1.Controls.Add(this.labelshp);
            this.groupControl1.Location = new System.Drawing.Point(27, 317);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(641, 512);
            this.groupControl1.TabIndex = 8;
            this.groupControl1.Text = "Kargo Bilgileri";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(403, 411);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 24);
            this.label1.TabIndex = 9;
            this.label1.Text = "label8";
            // 
            // labelThmnSr
            // 
            this.labelThmnSr.AutoSize = true;
            this.labelThmnSr.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelThmnSr.Location = new System.Drawing.Point(25, 404);
            this.labelThmnSr.Name = "labelThmnSr";
            this.labelThmnSr.Size = new System.Drawing.Size(180, 34);
            this.labelThmnSr.TabIndex = 8;
            this.labelThmnSr.Text = "Tahmini Süre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(311, 289);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 24);
            this.label3.TabIndex = 7;
            this.label3.Text = "label6";
            // 
            // labelKnm
            // 
            this.labelKnm.AutoSize = true;
            this.labelKnm.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelKnm.Location = new System.Drawing.Point(24, 282);
            this.labelKnm.Name = "labelKnm";
            this.labelKnm.Size = new System.Drawing.Size(102, 34);
            this.labelKnm.TabIndex = 6;
            this.labelKnm.Text = "Konum";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(311, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 24);
            this.label5.TabIndex = 5;
            this.label5.Text = "label7";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(298, 140);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 24);
            this.label6.TabIndex = 4;
            this.label6.Text = "label6";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(311, 63);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 24);
            this.label7.TabIndex = 3;
            this.label7.Text = "label5";
            // 
            // labeldrm
            // 
            this.labeldrm.AutoSize = true;
            this.labeldrm.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labeldrm.Location = new System.Drawing.Point(26, 204);
            this.labeldrm.Name = "labeldrm";
            this.labeldrm.Size = new System.Drawing.Size(100, 34);
            this.labeldrm.TabIndex = 2;
            this.labeldrm.Text = "Durum";
            // 
            // labeltlphn
            // 
            this.labeltlphn.AutoSize = true;
            this.labeltlphn.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labeltlphn.Location = new System.Drawing.Point(25, 130);
            this.labeltlphn.Name = "labeltlphn";
            this.labeltlphn.Size = new System.Drawing.Size(107, 34);
            this.labeltlphn.TabIndex = 1;
            this.labeltlphn.Text = "Telefon";
            // 
            // labelshp
            // 
            this.labelshp.AutoSize = true;
            this.labelshp.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelshp.Location = new System.Drawing.Point(25, 53);
            this.labelshp.Name = "labelshp";
            this.labelshp.Size = new System.Drawing.Size(83, 34);
            this.labelshp.TabIndex = 0;
            this.labelshp.Text = "Sahip";
            // 
            // CargoTracking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1065, 1055);
            this.Controls.Add(this.xtraScrollableControl1);
            this.Name = "CargoTracking";
            this.Text = "CargoTrackcs";
            this.Load += new System.EventHandler(this.CargoTracking_Load);
            this.xtraScrollableControl1.ResumeLayout(false);
            this.xtraScrollableControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webMap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTakipKodu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKonum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewKonum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.XtraScrollableControl xtraScrollableControl1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webMap;
        private DevExpress.XtraEditors.SimpleButton btnSorgula;
        private DevExpress.XtraEditors.TextEdit txtTakipKodu;
        private DevExpress.XtraGrid.GridControl gridKonum;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewKonum;
        private DevExpress.XtraGrid.Columns.GridColumn Tarih;
        private DevExpress.XtraGrid.Columns.GridColumn Açıklama;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label lblCargoTrackingMessage;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelThmnSr;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelKnm;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label labeldrm;
        private System.Windows.Forms.Label labeltlphn;
        private System.Windows.Forms.Label labelshp;

       
    }
}