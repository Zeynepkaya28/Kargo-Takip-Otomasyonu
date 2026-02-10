using System;

namespace kargo
{
    partial class courier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(courier));
            this.txtTrackingNo = new DevExpress.XtraEditors.TextEdit();
            this.labelcourier = new System.Windows.Forms.Label();
            this.btnupdate = new DevExpress.XtraEditors.SimpleButton();
            this.btnExit = new DevExpress.XtraEditors.SimpleButton();
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.txtAddTrackinNo = new DevExpress.XtraEditors.TextEdit();
            this.btnCreateCargo = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtTrackingNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddTrackinNo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTrackingNo
            // 
            this.txtTrackingNo.Location = new System.Drawing.Point(195, 310);
            this.txtTrackingNo.Name = "txtTrackingNo";
            this.txtTrackingNo.Size = new System.Drawing.Size(543, 22);
            this.txtTrackingNo.TabIndex = 0;
            this.txtTrackingNo.EditValueChanged += new System.EventHandler(this.txtTrackingNo_EditValueChanged);
            // 
            // labelcourier
            // 
            this.labelcourier.AutoSize = true;
            this.labelcourier.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelcourier.Location = new System.Drawing.Point(428, 146);
            this.labelcourier.Name = "labelcourier";
            this.labelcourier.Size = new System.Drawing.Size(121, 48);
            this.labelcourier.TabIndex = 1;
            this.labelcourier.Text = "Kurye";
            // 
            // btnupdate
            // 
            this.btnupdate.Appearance.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnupdate.Appearance.Options.UseFont = true;
            this.btnupdate.Location = new System.Drawing.Point(784, 292);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(125, 44);
            this.btnupdate.TabIndex = 2;
            this.btnupdate.Text = "Güncelle";
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnExit
            // 
            this.btnExit.Appearance.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExit.Appearance.Options.UseFont = true;
            this.btnExit.Location = new System.Drawing.Point(823, 22);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(173, 36);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Oturumu Kapat";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Location = new System.Drawing.Point(38, 465);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(936, 366);
            this.webView21.TabIndex = 4;
            this.webView21.ZoomFactor = 1D;
            // 
            // txtAddTrackinNo
            // 
            this.txtAddTrackinNo.Location = new System.Drawing.Point(195, 395);
            this.txtAddTrackinNo.Name = "txtAddTrackinNo";
            this.txtAddTrackinNo.Size = new System.Drawing.Size(543, 22);
            this.txtAddTrackinNo.TabIndex = 5;
            // 
            // btnCreateCargo
            // 
            this.btnCreateCargo.Appearance.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCreateCargo.Appearance.Options.UseFont = true;
            this.btnCreateCargo.Location = new System.Drawing.Point(784, 382);
            this.btnCreateCargo.Name = "btnCreateCargo";
            this.btnCreateCargo.Size = new System.Drawing.Size(125, 45);
            this.btnCreateCargo.TabIndex = 6;
            this.btnCreateCargo.Text = "Ekle";
            this.btnCreateCargo.Click += new System.EventHandler(this.btnCreateCargo_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(23, 22);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(45, 44);
            this.simpleButton1.TabIndex = 7;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // courier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(1025, 903);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.btnCreateCargo);
            this.Controls.Add(this.txtAddTrackinNo);
            this.Controls.Add(this.webView21);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.labelcourier);
            this.Controls.Add(this.txtTrackingNo);
            this.Name = "courier";
            this.Text = "employee_courier";
            this.Load += new System.EventHandler(this.employeecourier_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtTrackingNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddTrackinNo.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtTrackingNo;
        private System.Windows.Forms.Label labelcourier;
        private DevExpress.XtraEditors.SimpleButton btnupdate;
        private DevExpress.XtraEditors.SimpleButton btnExit;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private DevExpress.XtraEditors.TextEdit txtAddTrackinNo;
        private DevExpress.XtraEditors.SimpleButton btnCreateCargo;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;

        public EventHandler webView21_Click { get; private set; }
    }
}