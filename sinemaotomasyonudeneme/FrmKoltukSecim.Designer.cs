namespace sinemaotomasyonudeneme
{
    partial class FrmKoltukSecim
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblFilmBilgi = new System.Windows.Forms.Label();
            this.pnlKoltuklar = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblSecilenKoltuk = new System.Windows.Forms.Label();
            this.btnBiletKes = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.lblFilmBilgi);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(784, 60);
            this.panel1.TabIndex = 0;
            // 
            // lblFilmBilgi
            // 
            this.lblFilmBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilmBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFilmBilgi.ForeColor = System.Drawing.Color.White;
            this.lblFilmBilgi.Location = new System.Drawing.Point(0, 0);
            this.lblFilmBilgi.Name = "lblFilmBilgi";
            this.lblFilmBilgi.Size = new System.Drawing.Size(784, 60);
            this.lblFilmBilgi.TabIndex = 0;
            this.lblFilmBilgi.Text = "FİLM ADI BURAYA GELECEK";
            this.lblFilmBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKoltuklar
            // 
            this.pnlKoltuklar.AutoScroll = true;
            this.pnlKoltuklar.BackColor = System.Drawing.Color.White;
            this.pnlKoltuklar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKoltuklar.Location = new System.Drawing.Point(0, 0);
            this.pnlKoltuklar.Name = "pnlKoltuklar";
            this.pnlKoltuklar.Padding = new System.Windows.Forms.Padding(50, 90, 50, 20);
            this.pnlKoltuklar.Size = new System.Drawing.Size(784, 561);
            this.pnlKoltuklar.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.Controls.Add(this.btnBiletKes);
            this.panel2.Controls.Add(this.lblSecilenKoltuk);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 481);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 80);
            this.panel2.TabIndex = 2;
            // 
            // lblSecilenKoltuk
            // 
            this.lblSecilenKoltuk.AutoSize = true;
            this.lblSecilenKoltuk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSecilenKoltuk.Location = new System.Drawing.Point(70, 33);
            this.lblSecilenKoltuk.Name = "lblSecilenKoltuk";
            this.lblSecilenKoltuk.Size = new System.Drawing.Size(264, 20);
            this.lblSecilenKoltuk.TabIndex = 0;
            this.lblSecilenKoltuk.Text = "Seçilen Koltuk: Yok | Fiyat: 0 TL";
            // 
            // btnBiletKes
            // 
            this.btnBiletKes.BackColor = System.Drawing.Color.DarkGreen;
            this.btnBiletKes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBiletKes.ForeColor = System.Drawing.Color.White;
            this.btnBiletKes.Location = new System.Drawing.Point(446, 18);
            this.btnBiletKes.Name = "btnBiletKes";
            this.btnBiletKes.Size = new System.Drawing.Size(150, 50);
            this.btnBiletKes.TabIndex = 1;
            this.btnBiletKes.Text = "BİLETİ ONAYLA";
            this.btnBiletKes.UseVisualStyleBackColor = false;
            this.btnBiletKes.Click += new System.EventHandler(this.btnBiletKes_Click);
            // 
            // FrmKoltukSecim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlKoltuklar);
            this.Name = "FrmKoltukSecim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Koltuk Seçimi";
            this.Load += new System.EventHandler(this.FrmKoltukSecim_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblFilmBilgi;
        private System.Windows.Forms.FlowLayoutPanel pnlKoltuklar;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnBiletKes;
        private System.Windows.Forms.Label lblSecilenKoltuk;
    }
}