namespace sinemaotomasyonudeneme
{
    partial class FrmKayit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKayit));
            this.lblKullaniciBaslik = new System.Windows.Forms.Label();
            this.txtYeniKullanici = new System.Windows.Forms.TextBox();
            this.lblSifreBaslik = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKullaniciBaslik
            // 
            this.lblKullaniciBaslik.AutoSize = true;
            this.lblKullaniciBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciBaslik.Location = new System.Drawing.Point(122, 120);
            this.lblKullaniciBaslik.Name = "lblKullaniciBaslik";
            this.lblKullaniciBaslik.Size = new System.Drawing.Size(97, 20);
            this.lblKullaniciBaslik.TabIndex = 0;
            this.lblKullaniciBaslik.Text = "Kullanıcı Adı:";
            // 
            // txtYeniKullanici
            // 
            this.txtYeniKullanici.BackColor = System.Drawing.SystemColors.Window;
            this.txtYeniKullanici.Location = new System.Drawing.Point(249, 122);
            this.txtYeniKullanici.Name = "txtYeniKullanici";
            this.txtYeniKullanici.Size = new System.Drawing.Size(141, 20);
            this.txtYeniKullanici.TabIndex = 1;
            // 
            // lblSifreBaslik
            // 
            this.lblSifreBaslik.AutoSize = true;
            this.lblSifreBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifreBaslik.Location = new System.Drawing.Point(141, 186);
            this.lblSifreBaslik.Name = "lblSifreBaslik";
            this.lblSifreBaslik.Size = new System.Drawing.Size(46, 20);
            this.lblSifreBaslik.TabIndex = 2;
            this.lblSifreBaslik.Text = "Şifre:";
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Location = new System.Drawing.Point(249, 186);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(141, 20);
            this.txtYeniSifre.TabIndex = 3;
            this.txtYeniSifre.UseSystemPasswordChar = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(162, 252);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(209, 42);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "KAYDI TAMAMLA";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // FrmKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(562, 450);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtYeniSifre);
            this.Controls.Add(this.lblSifreBaslik);
            this.Controls.Add(this.txtYeniKullanici);
            this.Controls.Add(this.lblKullaniciBaslik);
            this.Name = "FrmKayit";
            this.Text = "FrmKayit";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKullaniciBaslik;
        private System.Windows.Forms.TextBox txtYeniKullanici;
        private System.Windows.Forms.Label lblSifreBaslik;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Button btnKaydet;
    }
}