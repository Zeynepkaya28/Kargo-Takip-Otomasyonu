namespace kargo
{
    partial class SifreDegistir1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SifreDegistir1));
            this.SifreDegistirButton = new System.Windows.Forms.Button();
            this.txtKod = new DevExpress.XtraEditors.TextEdit();
            this.labelMailKod = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtKod.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // SifreDegistirButton
            // 
            this.SifreDegistirButton.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.SifreDegistirButton.Location = new System.Drawing.Point(174, 149);
            this.SifreDegistirButton.Name = "SifreDegistirButton";
            this.SifreDegistirButton.Size = new System.Drawing.Size(705, 63);
            this.SifreDegistirButton.TabIndex = 0;
            this.SifreDegistirButton.Text = "Mail Adresime Kod Gönder:";
            this.SifreDegistirButton.UseVisualStyleBackColor = true;
            this.SifreDegistirButton.Click += new System.EventHandler(this.SifreDegistirButton1_Click);
            // 
            // txtKod
            // 
            this.txtKod.Location = new System.Drawing.Point(217, 420);
            this.txtKod.Name = "txtKod";
            this.txtKod.Size = new System.Drawing.Size(536, 22);
            this.txtKod.TabIndex = 1;
            this.txtKod.EditValueChanged += new System.EventHandler(this.txtKod_EditValueChanged);
            // 
            // labelMailKod
            // 
            this.labelMailKod.AutoSize = true;
            this.labelMailKod.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelMailKod.Location = new System.Drawing.Point(211, 333);
            this.labelMailKod.Name = "labelMailKod";
            this.labelMailKod.Size = new System.Drawing.Size(473, 36);
            this.labelMailKod.TabIndex = 2;
            this.labelMailKod.Text = "Mail Adresinize gelen Kodu Giriniz:";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(615, 486);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(138, 45);
            this.button1.TabIndex = 3;
            this.button1.Text = "onayla";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(22, 35);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(55, 39);
            this.simpleButton1.TabIndex = 4;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // SifreDegistir1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(1012, 739);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelMailKod);
            this.Controls.Add(this.txtKod);
            this.Controls.Add(this.SifreDegistirButton);
            this.Name = "SifreDegistir1";
            this.Text = "SifreDegistir1";
            ((System.ComponentModel.ISupportInitialize)(this.txtKod.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button SifreDegistirButton;
        private DevExpress.XtraEditors.TextEdit txtKod;
        private System.Windows.Forms.Label labelMailKod;
        private System.Windows.Forms.Button button1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}