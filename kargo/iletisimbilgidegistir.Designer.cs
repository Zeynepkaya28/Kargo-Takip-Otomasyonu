namespace kargo
{
    partial class iletisimbilgidegistir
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(iletisimbilgidegistir));
            this.textEdit1 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit2 = new DevExpress.XtraEditors.TextEdit();
            this.textEdit3 = new DevExpress.XtraEditors.TextEdit();
            this.kaydetButton = new DevExpress.XtraEditors.SimpleButton();
            this.lablemail = new System.Windows.Forms.Label();
            this.labltelefon = new System.Windows.Forms.Label();
            this.labladres = new System.Windows.Forms.Label();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textEdit1
            // 
            this.textEdit1.Location = new System.Drawing.Point(263, 208);
            this.textEdit1.Name = "textEdit1";
            this.textEdit1.Size = new System.Drawing.Size(541, 22);
            this.textEdit1.TabIndex = 0;
        
            // 
            // textEdit2
            // 
            this.textEdit2.Location = new System.Drawing.Point(263, 348);
            this.textEdit2.Name = "textEdit2";
            this.textEdit2.Size = new System.Drawing.Size(541, 22);
            this.textEdit2.TabIndex = 1;
            // 
            // textEdit3
            // 
            this.textEdit3.Location = new System.Drawing.Point(263, 502);
            this.textEdit3.Name = "textEdit3";
            this.textEdit3.Size = new System.Drawing.Size(541, 22);
            this.textEdit3.TabIndex = 2;
           
            // 
            // kaydetButton
            // 
            this.kaydetButton.Appearance.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kaydetButton.Appearance.Options.UseFont = true;
            this.kaydetButton.Location = new System.Drawing.Point(766, 634);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Size = new System.Drawing.Size(136, 47);
            this.kaydetButton.TabIndex = 3;
            this.kaydetButton.Text = "Kaydet";
            this.kaydetButton.Click += new System.EventHandler(this.kaydetButton_Click);
            // 
            // lablemail
            // 
            this.lablemail.AutoSize = true;
            this.lablemail.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lablemail.Location = new System.Drawing.Point(263, 136);
            this.lablemail.Name = "lablemail";
            this.lablemail.Size = new System.Drawing.Size(174, 34);
            this.lablemail.TabIndex = 4;
            this.lablemail.Text = "email adresi:";
            // 
            // labltelefon
            // 
            this.labltelefon.AutoSize = true;
            this.labltelefon.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labltelefon.Location = new System.Drawing.Point(266, 297);
            this.labltelefon.Name = "labltelefon";
            this.labltelefon.Size = new System.Drawing.Size(234, 34);
            this.labltelefon.TabIndex = 5;
            this.labltelefon.Text = "telefon numarası:";
            // 
            // labladres
            // 
            this.labladres.AutoSize = true;
            this.labladres.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labladres.Location = new System.Drawing.Point(263, 456);
            this.labladres.Name = "labladres";
            this.labladres.Size = new System.Drawing.Size(93, 34);
            this.labladres.TabIndex = 6;
            this.labladres.Text = "adres:";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(53, 41);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(55, 39);
            this.simpleButton1.TabIndex = 7;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // iletisimbilgidegistir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(993, 775);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.labladres);
            this.Controls.Add(this.labltelefon);
            this.Controls.Add(this.lablemail);
            this.Controls.Add(this.kaydetButton);
            this.Controls.Add(this.textEdit3);
            this.Controls.Add(this.textEdit2);
            this.Controls.Add(this.textEdit1);
            this.Name = "iletisimbilgidegistir";
            this.Text = "iletisimbilgidegistir";
            this.Load += new System.EventHandler(this.iletisimbilgidegistir_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraEditors.TextEdit textEdit3;
        private DevExpress.XtraEditors.SimpleButton kaydetButton;
        private System.Windows.Forms.Label lablemail;
        private System.Windows.Forms.Label labltelefon;
        private System.Windows.Forms.Label labladres;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}