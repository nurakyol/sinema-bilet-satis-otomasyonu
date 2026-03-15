namespace sinemaotomasyonudeneme
{
    partial class FrmAnaSayfa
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
            this.mnuUstPanel = new System.Windows.Forms.MenuStrip();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRaporlar = new System.Windows.Forms.ToolStripMenuItem();
            this.grpFilmEkle = new System.Windows.Forms.GroupBox();
            this.btnFilmKaydet = new System.Windows.Forms.Button();
            this.lblSure = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.txtFilmAdi = new System.Windows.Forms.TextBox();
            this.lblFilmAdi = new System.Windows.Forms.Label();
            this.pnlFilmler = new System.Windows.Forms.FlowLayoutPanel();
            this.cmsFilmSil = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.filmiSilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.içeAktarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dışaAktarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUstPanel.SuspendLayout();
            this.grpFilmEkle.SuspendLayout();
            this.cmsFilmSil.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuUstPanel
            // 
            this.mnuUstPanel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDosya,
            this.mnuRaporlar,
            this.çıkışToolStripMenuItem});
            this.mnuUstPanel.Location = new System.Drawing.Point(0, 0);
            this.mnuUstPanel.Name = "mnuUstPanel";
            this.mnuUstPanel.Size = new System.Drawing.Size(928, 24);
            this.mnuUstPanel.TabIndex = 0;
            this.mnuUstPanel.Text = "menuStrip1";
            // 
            // mnuDosya
            // 
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.içeAktarToolStripMenuItem,
            this.dışaAktarToolStripMenuItem});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(51, 20);
            this.mnuDosya.Text = "Dosya";
            // 
            // mnuRaporlar
            // 
            this.mnuRaporlar.Name = "mnuRaporlar";
            this.mnuRaporlar.Size = new System.Drawing.Size(99, 20);
            this.mnuRaporlar.Text = "Rapor Ve Grafik";
            this.mnuRaporlar.Click += new System.EventHandler(this.mnuRaporlar_Click);
            // 
            // grpFilmEkle
            // 
            this.grpFilmEkle.Controls.Add(this.btnFilmKaydet);
            this.grpFilmEkle.Controls.Add(this.lblSure);
            this.grpFilmEkle.Controls.Add(this.cmbTur);
            this.grpFilmEkle.Controls.Add(this.lblTur);
            this.grpFilmEkle.Controls.Add(this.txtSure);
            this.grpFilmEkle.Controls.Add(this.txtFilmAdi);
            this.grpFilmEkle.Controls.Add(this.lblFilmAdi);
            this.grpFilmEkle.Location = new System.Drawing.Point(551, 27);
            this.grpFilmEkle.Name = "grpFilmEkle";
            this.grpFilmEkle.Size = new System.Drawing.Size(365, 307);
            this.grpFilmEkle.TabIndex = 1;
            this.grpFilmEkle.TabStop = false;
            this.grpFilmEkle.Text = "Yeni Film Ekle";
            // 
            // btnFilmKaydet
            // 
            this.btnFilmKaydet.Location = new System.Drawing.Point(187, 267);
            this.btnFilmKaydet.Name = "btnFilmKaydet";
            this.btnFilmKaydet.Size = new System.Drawing.Size(130, 23);
            this.btnFilmKaydet.TabIndex = 6;
            this.btnFilmKaydet.Text = "FİLMİ KAYDET";
            this.btnFilmKaydet.UseVisualStyleBackColor = true;
            this.btnFilmKaydet.Click += new System.EventHandler(this.btnFilmKaydet_Click);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(36, 208);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(53, 13);
            this.lblSure.TabIndex = 5;
            this.lblSure.Text = "Süre (dk):";
            // 
            // cmbTur
            // 
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Items.AddRange(new object[] {
            "Aksiyon",
            "Animasyon",
            "Bilim Kurgu",
            "Romantik",
            "Dram",
            "Gerilim",
            "Komedi",
            "Korku",
            "Romantik"});
            this.cmbTur.Location = new System.Drawing.Point(39, 150);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(121, 21);
            this.cmbTur.TabIndex = 4;
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(36, 116);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(53, 13);
            this.lblTur.TabIndex = 3;
            this.lblTur.Text = "Film Türü:";
            // 
            // txtSure
            // 
            this.txtSure.Location = new System.Drawing.Point(39, 241);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(100, 20);
            this.txtSure.TabIndex = 2;
            // 
            // txtFilmAdi
            // 
            this.txtFilmAdi.Location = new System.Drawing.Point(39, 67);
            this.txtFilmAdi.Name = "txtFilmAdi";
            this.txtFilmAdi.Size = new System.Drawing.Size(100, 20);
            this.txtFilmAdi.TabIndex = 1;
            // 
            // lblFilmAdi
            // 
            this.lblFilmAdi.AutoSize = true;
            this.lblFilmAdi.Location = new System.Drawing.Point(36, 32);
            this.lblFilmAdi.Name = "lblFilmAdi";
            this.lblFilmAdi.Size = new System.Drawing.Size(46, 13);
            this.lblFilmAdi.TabIndex = 0;
            this.lblFilmAdi.Text = "Film Adı:";
            // 
            // pnlFilmler
            // 
            this.pnlFilmler.AutoScroll = true;
            this.pnlFilmler.Location = new System.Drawing.Point(12, 127);
            this.pnlFilmler.Name = "pnlFilmler";
            this.pnlFilmler.Size = new System.Drawing.Size(523, 411);
            this.pnlFilmler.TabIndex = 2;
            // 
            // cmsFilmSil
            // 
            this.cmsFilmSil.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.filmiSilToolStripMenuItem});
            this.cmsFilmSil.Name = "cmsFilmSil";
            this.cmsFilmSil.Size = new System.Drawing.Size(116, 26);
            // 
            // filmiSilToolStripMenuItem
            // 
            this.filmiSilToolStripMenuItem.Name = "filmiSilToolStripMenuItem";
            this.filmiSilToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.filmiSilToolStripMenuItem.Text = "Filmi Sil";
            this.filmiSilToolStripMenuItem.Click += new System.EventHandler(this.filmiSilToolStripMenuItem_Click);
            // 
            // içeAktarToolStripMenuItem
            // 
            this.içeAktarToolStripMenuItem.Name = "içeAktarToolStripMenuItem";
            this.içeAktarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.içeAktarToolStripMenuItem.Text = "İçe Aktar";
            this.içeAktarToolStripMenuItem.Click += new System.EventHandler(this.içeAktarToolStripMenuItem_Click);
            // 
            // dışaAktarToolStripMenuItem
            // 
            this.dışaAktarToolStripMenuItem.Name = "dışaAktarToolStripMenuItem";
            this.dışaAktarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.dışaAktarToolStripMenuItem.Text = "Dışa Aktar";
            this.dışaAktarToolStripMenuItem.Click += new System.EventHandler(this.dışaAktarToolStripMenuItem_Click);
            // 
            // çıkışToolStripMenuItem
            // 
            this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.çıkışToolStripMenuItem.Text = "Çıkış";
            this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);
            // 
            // FrmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 562);
            this.Controls.Add(this.pnlFilmler);
            this.Controls.Add(this.grpFilmEkle);
            this.Controls.Add(this.mnuUstPanel);
            this.MainMenuStrip = this.mnuUstPanel;
            this.Name = "FrmAnaSayfa";
            this.Text = "FrmAnaSayfa";
            this.Load += new System.EventHandler(this.FrmAnaSayfa_Load);
            this.mnuUstPanel.ResumeLayout(false);
            this.mnuUstPanel.PerformLayout();
            this.grpFilmEkle.ResumeLayout(false);
            this.grpFilmEkle.PerformLayout();
            this.cmsFilmSil.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuUstPanel;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuRaporlar;
        private System.Windows.Forms.GroupBox grpFilmEkle;
        private System.Windows.Forms.TextBox txtFilmAdi;
        private System.Windows.Forms.Label lblFilmAdi;
        private System.Windows.Forms.Button btnFilmKaydet;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.FlowLayoutPanel pnlFilmler;
        private System.Windows.Forms.ContextMenuStrip cmsFilmSil;
        private System.Windows.Forms.ToolStripMenuItem filmiSilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem içeAktarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dışaAktarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
    }
}