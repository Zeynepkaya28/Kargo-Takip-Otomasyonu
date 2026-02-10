using System;

namespace kargo
{
    partial class employee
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(employee));
            this.textEdit1 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit2 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit3 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit4 = new DevExpress.XtraEditors.TextEdit();
            this.buttonolstr = new System.Windows.Forms.Button();
            this.labeltakipnoolstr = new System.Windows.Forms.Label();
            this.kargofrmsgrnz = new System.Windows.Forms.Label();
            this.mailadrsgrnz = new System.Windows.Forms.Label();
            this.tlfnnogrnz = new System.Windows.Forms.Label();
            this.pictureEditQR = new DevExpress.XtraEditors.PictureEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit4.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditQR.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textEdit1
            // 
            this.textEdit1.Location = new System.Drawing.Point(230, 217);
            this.textEdit1.Name = "textEdit1";
            this.textEdit1.Size = new System.Drawing.Size(532, 22);
            this.textEdit1.TabIndex = 0;
            // 
            // textEdit2
            // 
            this.textEdit2.Location = new System.Drawing.Point(230, 340);
            this.textEdit2.Name = "textEdit2";
            this.textEdit2.Size = new System.Drawing.Size(532, 22);
            this.textEdit2.TabIndex = 1;
            // 
            // textEdit3
            // 
            this.textEdit3.Location = new System.Drawing.Point(235, 473);
            this.textEdit3.Name = "textEdit3";
            this.textEdit3.Size = new System.Drawing.Size(532, 22);
            this.textEdit3.TabIndex = 2;
            // 
            // textEdit4
            // 
            this.textEdit4.Location = new System.Drawing.Point(230, 91);
            this.textEdit4.Name = "textEdit4";
            this.textEdit4.Size = new System.Drawing.Size(532, 22);
            this.textEdit4.TabIndex = 3;
            // 
            // buttonolstr
            // 
            this.buttonolstr.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buttonolstr.Location = new System.Drawing.Point(808, 739);
            this.buttonolstr.Name = "buttonolstr";
            this.buttonolstr.Size = new System.Drawing.Size(156, 48);
            this.buttonolstr.TabIndex = 4;
            this.buttonolstr.Text = "oluştur";
            this.buttonolstr.UseVisualStyleBackColor = true;
            this.buttonolstr.Click += new System.EventHandler(this.buttonolstr_Click);
            // 
            // labeltakipnoolstr
            // 
            this.labeltakipnoolstr.AutoSize = true;
            this.labeltakipnoolstr.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labeltakipnoolstr.Location = new System.Drawing.Point(225, 33);
            this.labeltakipnoolstr.Name = "labeltakipnoolstr";
            this.labeltakipnoolstr.Size = new System.Drawing.Size(292, 28);
            this.labeltakipnoolstr.TabIndex = 5;
            this.labeltakipnoolstr.Text = "Kargo takip no oluşturunuz:";
            // 
            // kargofrmsgrnz
            // 
            this.kargofrmsgrnz.AutoSize = true;
            this.kargofrmsgrnz.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kargofrmsgrnz.Location = new System.Drawing.Point(230, 157);
            this.kargofrmsgrnz.Name = "kargofrmsgrnz";
            this.kargofrmsgrnz.Size = new System.Drawing.Size(243, 28);
            this.kargofrmsgrnz.TabIndex = 6;
            this.kargofrmsgrnz.Text = "Kargo Firmasını Giriniz:";
            // 
            // mailadrsgrnz
            // 
            this.mailadrsgrnz.AutoSize = true;
            this.mailadrsgrnz.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mailadrsgrnz.Location = new System.Drawing.Point(230, 279);
            this.mailadrsgrnz.Name = "mailadrsgrnz";
            this.mailadrsgrnz.Size = new System.Drawing.Size(194, 28);
            this.mailadrsgrnz.TabIndex = 7;
            this.mailadrsgrnz.Text = "mail adresi giriniz:";
            // 
            // tlfnnogrnz
            // 
            this.tlfnnogrnz.AutoSize = true;
            this.tlfnnogrnz.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tlfnnogrnz.Location = new System.Drawing.Point(232, 407);
            this.tlfnnogrnz.Name = "tlfnnogrnz";
            this.tlfnnogrnz.Size = new System.Drawing.Size(192, 28);
            this.tlfnnogrnz.TabIndex = 8;
            this.tlfnnogrnz.Text = "Telefon no giriniz:";
            // 
            // pictureEditQR
            // 
            this.pictureEditQR.Location = new System.Drawing.Point(0, 516);
            this.pictureEditQR.Name = "pictureEditQR";
            this.pictureEditQR.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEditQR.Size = new System.Drawing.Size(992, 208);
            this.pictureEditQR.TabIndex = 9;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(12, 17);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(45, 44);
            this.simpleButton1.TabIndex = 10;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // employee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(991, 799);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.pictureEditQR);
            this.Controls.Add(this.tlfnnogrnz);
            this.Controls.Add(this.mailadrsgrnz);
            this.Controls.Add(this.kargofrmsgrnz);
            this.Controls.Add(this.labeltakipnoolstr);
            this.Controls.Add(this.buttonolstr);
            this.Controls.Add(this.textEdit4);
            this.Controls.Add(this.textEdit3);
            this.Controls.Add(this.textEdit2);
            this.Controls.Add(this.textEdit1);
            this.Name = "employee";
            this.Text = "employee";
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit4.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditQR.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraEditors.TextEdit textEdit3;
        private DevExpress.XtraEditors.TextEdit textEdit4;
        private System.Windows.Forms.Button buttonolstr;
        private System.Windows.Forms.Label labeltakipnoolstr;
        private System.Windows.Forms.Label kargofrmsgrnz;
        private System.Windows.Forms.Label mailadrsgrnz;
        private System.Windows.Forms.Label tlfnnogrnz;
        private DevExpress.XtraEditors.PictureEdit pictureEditQR;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;

        public EventHandler textEdit1_EditValueChanged { get; private set; }
        public EventHandler textEdit2_EditValueChanged { get; private set; }
        public EventHandler textEdit3_EditValueChanged { get; private set; }
        public EventHandler textEdit4_EditValueChanged { get; private set; }
    }
}