using System;

namespace kargo
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.LanguageComboBox = new DevExpress.XtraEditors.ImageComboBoxEdit();
            this.photoList = new System.Windows.Forms.ImageList(this.components);
            this.LoginButton1 = new System.Windows.Forms.Button();
            this.CargoTrackingButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.LanguageComboBox.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // LanguageComboBox
            // 
            this.LanguageComboBox.Location = new System.Drawing.Point(882, 45);
            this.LanguageComboBox.Margin = new System.Windows.Forms.Padding(4);
            this.LanguageComboBox.Name = "LanguageComboBox";
            this.LanguageComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.LanguageComboBox.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.ImageComboBoxItem[] {
            new DevExpress.XtraEditors.Controls.ImageComboBoxItem("", null, -1)});
            this.LanguageComboBox.Properties.SmallImages = this.photoList;
            this.LanguageComboBox.Size = new System.Drawing.Size(156, 22);
            this.LanguageComboBox.TabIndex = 0;
            this.LanguageComboBox.SelectedIndexChanged += new System.EventHandler(this.LanguageComboBox_SelectedIndexChanged);
            // 
            // photoList
            // 
            this.photoList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.photoList.ImageSize = new System.Drawing.Size(16, 16);
            this.photoList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // LoginButton1
            // 
            this.LoginButton1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LoginButton1.Location = new System.Drawing.Point(422, 169);
            this.LoginButton1.Name = "LoginButton1";
            this.LoginButton1.Size = new System.Drawing.Size(264, 75);
            this.LoginButton1.TabIndex = 1;
            this.LoginButton1.Text = "Giriş";
            this.LoginButton1.UseVisualStyleBackColor = true;
            this.LoginButton1.Click += new System.EventHandler(this.LoginButton1_Click);
            // 
            // CargoTrackingButton
            // 
            this.CargoTrackingButton.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CargoTrackingButton.Location = new System.Drawing.Point(422, 341);
            this.CargoTrackingButton.Name = "CargoTrackingButton";
            this.CargoTrackingButton.Size = new System.Drawing.Size(264, 69);
            this.CargoTrackingButton.TabIndex = 2;
            this.CargoTrackingButton.Text = "Kargo Takip";
            this.CargoTrackingButton.UseVisualStyleBackColor = true;
            this.CargoTrackingButton.Click += new System.EventHandler(this.CargoTrackingButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(1071, 585);
            this.Controls.Add(this.CargoTrackingButton);
            this.Controls.Add(this.LoginButton1);
            this.Controls.Add(this.LanguageComboBox);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Kargo Takip Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.LanguageComboBox.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.ImageComboBoxEdit LanguageComboBox;
        private System.Windows.Forms.ImageList photoList;
        private System.Windows.Forms.Button LoginButton1;
        private System.Windows.Forms.Button CargoTrackingButton;

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

    }
}

