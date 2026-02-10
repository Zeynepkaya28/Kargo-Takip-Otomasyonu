namespace kargo
{
    partial class employeecourier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(employeecourier));
            this.employeebutton1 = new System.Windows.Forms.Button();
            this.courierbutton = new System.Windows.Forms.Button();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // employeebutton1
            // 
            this.employeebutton1.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.employeebutton1.Location = new System.Drawing.Point(396, 251);
            this.employeebutton1.Name = "employeebutton1";
            this.employeebutton1.Size = new System.Drawing.Size(223, 88);
            this.employeebutton1.TabIndex = 0;
            this.employeebutton1.Text = "Çalışan";
            this.employeebutton1.UseVisualStyleBackColor = true;
            this.employeebutton1.Click += new System.EventHandler(this.employeebutton1_Click);
            // 
            // courierbutton
            // 
            this.courierbutton.Font = new System.Drawing.Font("Tahoma", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.courierbutton.Location = new System.Drawing.Point(396, 467);
            this.courierbutton.Name = "courierbutton";
            this.courierbutton.Size = new System.Drawing.Size(223, 88);
            this.courierbutton.TabIndex = 1;
            this.courierbutton.Text = "kurye";
            this.courierbutton.UseVisualStyleBackColor = true;
            this.courierbutton.Click += new System.EventHandler(this.courierbutton_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Location = new System.Drawing.Point(27, 29);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(45, 44);
            this.simpleButton1.TabIndex = 12;
            this.simpleButton1.Text = "<";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // employeecourier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(995, 775);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.courierbutton);
            this.Controls.Add(this.employeebutton1);
            this.Name = "employeecourier";
            this.Text = "employeecourier1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button employeebutton1;
        private System.Windows.Forms.Button courierbutton;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}