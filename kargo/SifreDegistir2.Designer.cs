namespace kargo
{
    partial class SifreDegistir2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SifreDegistir2));
            this.txtYeniSifre = new DevExpress.XtraEditors.TextEdit();
            this.labelYeniSifre = new System.Windows.Forms.Label();
            this.SfrDegistirmeButonu = new DevExpress.XtraEditors.SimpleButton();
            this.txtYeniSifreTekrar = new DevExpress.XtraEditors.TextEdit();
            this.Home = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifreTekrar.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(225, 242);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYeniSifre.Properties.Appearance.Options.UseFont = true;
            this.txtYeniSifre.Size = new System.Drawing.Size(572, 42);
            this.txtYeniSifre.TabIndex = 0;
            this.txtYeniSifre.EditValueChanged += new System.EventHandler(this.txtYeniSifre_EditValueChanged);
            // 
            // labelYeniSifre
            // 
            this.labelYeniSifre.AutoSize = true;
            this.labelYeniSifre.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelYeniSifre.Location = new System.Drawing.Point(222, 182);
            this.labelYeniSifre.Name = "labelYeniSifre";
            this.labelYeniSifre.Size = new System.Drawing.Size(281, 36);
            this.labelYeniSifre.TabIndex = 1;
            this.labelYeniSifre.Text = "Yeni şifrenizi giriniz:";
            // 
            // SfrDegistirmeButonu
            // 
            this.SfrDegistirmeButonu.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SfrDegistirmeButonu.Appearance.Options.UseFont = true;
            this.SfrDegistirmeButonu.Location = new System.Drawing.Point(675, 509);
            this.SfrDegistirmeButonu.Name = "SfrDegistirmeButonu";
            this.SfrDegistirmeButonu.Size = new System.Drawing.Size(122, 49);
            this.SfrDegistirmeButonu.TabIndex = 2;
            this.SfrDegistirmeButonu.Text = "Onayla";
            this.SfrDegistirmeButonu.Click += new System.EventHandler(this.SfrDegistirmeButonu_Click);
            // 
            // txtYeniSifreTekrar
            // 
            this.txtYeniSifreTekrar.Location = new System.Drawing.Point(225, 368);
            this.txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            this.txtYeniSifreTekrar.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYeniSifreTekrar.Properties.Appearance.Options.UseFont = true;
            this.txtYeniSifreTekrar.Size = new System.Drawing.Size(569, 42);
            this.txtYeniSifreTekrar.TabIndex = 3;
            // 
            // Home
            // 
            this.Home.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Home.Appearance.Options.UseFont = true;
            this.Home.Location = new System.Drawing.Point(814, 31);
            this.Home.Name = "Home";
            this.Home.Size = new System.Drawing.Size(162, 44);
            this.Home.TabIndex = 4;
            this.Home.Text = "AnaMenüye Dön";
            this.Home.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(39, 52);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(55, 39);
            this.simpleButton1.TabIndex = 5;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click_1);
            // 
            // SifreDegistir2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(1002, 713);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.Home);
            this.Controls.Add(this.txtYeniSifreTekrar);
            this.Controls.Add(this.SfrDegistirmeButonu);
            this.Controls.Add(this.labelYeniSifre);
            this.Controls.Add(this.txtYeniSifre);
            this.Name = "SifreDegistir2";
            this.Text = "SifreDegistir2";
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtYeniSifreTekrar.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtYeniSifre;
        private System.Windows.Forms.Label labelYeniSifre;
        private DevExpress.XtraEditors.SimpleButton SfrDegistirmeButonu;
        private DevExpress.XtraEditors.TextEdit txtYeniSifreTekrar;
        private DevExpress.XtraEditors.SimpleButton Home;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}