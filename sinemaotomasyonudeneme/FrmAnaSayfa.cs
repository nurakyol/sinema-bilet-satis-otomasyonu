using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sinemaotomasyonudeneme
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FilmleriGetir()
        {
            pnlFilmler.Controls.Clear(); 

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "SELECT * FROM Filmler";
                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                    SQLiteDataReader dr = komut.ExecuteReader();

                    while (dr.Read())
                    {
                        
                        Button btn = new Button();
                        btn.Text = dr["FilmAd"].ToString() + "\n(" + dr["Tur"].ToString() + ")";
                        btn.Size = new Size(150, 100);
                        btn.BackColor = Color.Pink;
                        btn.ForeColor = Color.White;
                        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                        btn.Margin = new Padding(10);

                        
                        btn.Tag = dr["Id"];

                        
                        btn.Click += FilmButonu_Click;

                        btn.ContextMenuStrip = cmsFilmSil;

                        pnlFilmler.Controls.Add(btn);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Listeleme Hatası: " + ex.Message);
                }
            }
        }

        private void btnFilmKaydet_Click(object sender, EventArgs e)
        {
            if (txtFilmAdi.Text == "" || txtSure.Text == "")
            {
                MessageBox.Show("Lütfen film bilgilerini eksiksiz giriniz.");
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "INSERT INTO Filmler (FilmAd, Tur, Sure) VALUES (@ad, @tur, @sure)";
                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@ad", txtFilmAdi.Text);
                    komut.Parameters.AddWithValue("@tur", cmbTur.Text);
                    komut.Parameters.AddWithValue("@sure", txtSure.Text);

                    komut.ExecuteNonQuery();

                    MessageBox.Show("Film Başarıyla Eklendi!");

                   
                    txtFilmAdi.Clear();
                    txtSure.Clear();
                    cmbTur.SelectedIndex = -1;

                 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ekleme Hatası: " + ex.Message);
                }
            }
            FilmleriGetir();
        }
        private void FilmButonu_Click(object sender, EventArgs e)
        {
            Button tiklananButon = (Button)sender;

            string filmId = tiklananButon.Tag.ToString();
            string filmAdi = tiklananButon.Text.Split('\n')[0]; // Sadece ismini al

            FrmKoltukSecim koltukFormu = new FrmKoltukSecim(filmId, filmAdi);
            koltukFormu.ShowDialog();
        }
        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            FilmleriGetir();
        }

        private void filmiSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            ToolStripItem secilenMenuOgesi = (ToolStripItem)sender;
            ContextMenuStrip menu = (ContextMenuStrip)secilenMenuOgesi.Owner;
            Button tiklananButon = (Button)menu.SourceControl;

            string filmId = tiklananButon.Tag.ToString();

            string filmAdi = tiklananButon.Text.Split('\n')[0];

            if (MessageBox.Show(filmAdi + " filmini ve tüm satış geçmişini silmek istediğine emin misin?\n(Bu işlem geri alınamaz!)", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
                {
                    try
                    {
                        baglanti.Open();

                        string satisSilSorgusu = "DELETE FROM Satislar WHERE FilmId=@fid";
                        SQLiteCommand cmdSatis = new SQLiteCommand(satisSilSorgusu, baglanti);
                        cmdSatis.Parameters.AddWithValue("@fid", filmId);
                        cmdSatis.ExecuteNonQuery();

                        string filmSilSorgusu = "DELETE FROM Filmler WHERE Id=@id";
                        SQLiteCommand cmdFilm = new SQLiteCommand(filmSilSorgusu, baglanti);
                        cmdFilm.Parameters.AddWithValue("@id", filmId);
                        cmdFilm.ExecuteNonQuery();

                        MessageBox.Show("İşlem Başarılı: Film ve cirosu silindi.");

                        SistemOlaylari.DegisikligiBildir();

                        FilmleriGetir();

                        
                    
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bir hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void mnuRaporlar_Click(object sender, EventArgs e)
        {
            FrmRapor raporEkrani = new FrmRapor();
            raporEkrani.ShowDialog();
        }

        private void dışaAktarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Metin Dosyası|*.txt";
            saveDialog.Title = "Raporu Nereye Kaydedelim?";
            saveDialog.FileName = "SinemaRaporu_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".txt";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    
                    using (StreamWriter yazici = new StreamWriter(saveDialog.FileName))
                    {
                        yazici.WriteLine("==========================================");
                        yazici.WriteLine("          SİNEMA OTOMASYONU RAPORU        ");
                        yazici.WriteLine("   Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        yazici.WriteLine("==========================================\n");

                        using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
                        {
                            baglanti.Open();

                            yazici.WriteLine("--- VİZYONDAKİ FİLMLER ---");
                            SQLiteCommand komutFilm = new SQLiteCommand("SELECT * FROM Filmler", baglanti);
                            using (SQLiteDataReader dr = komutFilm.ExecuteReader())
                            {
                                int sayac = 1;
                                while (dr.Read())
                                {
                                    yazici.WriteLine($"{sayac}. {dr["FilmAd"]} ({dr["Tur"]}) - Süre: {dr["Sure"]} dk");
                                    sayac++;
                                }
                                if (sayac == 1) yazici.WriteLine("Listede hiç film yok.");
                            }

                            yazici.WriteLine("\n------------------------------------------\n");

                            
                            yazici.WriteLine("--- SATIŞ DETAYLARI ---");

                            
                            string satisSorgusu = @"
                        SELECT S.Id, F.FilmAd, S.Fiyat, S.KoltukNo 
                        FROM Satislar S 
                        LEFT JOIN Filmler F ON S.FilmId = F.Id";

                            SQLiteCommand komutSatis = new SQLiteCommand(satisSorgusu, baglanti);

                            double toplamCiro = 0;

                            using (SQLiteDataReader dr = komutSatis.ExecuteReader())
                            {
                                while (dr.Read())
                                {
                                    
                                    string filmAdi = dr["FilmAd"] != DBNull.Value ? dr["FilmAd"].ToString() : "Silinmiş Film";
                                    string fiyat = dr["Fiyat"].ToString();
                                    string koltuk = dr["KoltukNo"].ToString();

                                    yazici.WriteLine($"Satış ID: {dr["Id"]} | Film: {filmAdi} | Koltuk: {koltuk} | Tutar: {fiyat} TL");

                                    toplamCiro += Convert.ToDouble(fiyat);
                                }
                            }

                            yazici.WriteLine("\n==========================================");
                            yazici.WriteLine($"TOPLAM HASILAT (CİRO): {toplamCiro} TL");
                            yazici.WriteLine("==========================================");
                        }
                    }

                    MessageBox.Show("Rapor başarıyla metin belgesi olarak kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // İstersen dosyayı otomatik açtırabilirsin:
                    System.Diagnostics.Process.Start(saveDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rapor oluşturulurken hata: " + ex.Message);
                }
            }
        }
        

        private void içeAktarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Veritabanı Dosyası|*.db";
            openDialog.Title = "Geri Yüklenecek Yedeği Seçin";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                
                DialogResult cevap = MessageBox.Show(
                    "DİKKAT! Seçtiğiniz yedek dosya yüklendiğinde, şu anki tüm verileriniz silinecek ve eskiye dönülecektir.\n\nOnaylıyor musunuz?",
                    "Geri Yükleme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap == DialogResult.Yes)
                {
                    try
                    {
                        
                        string hedefDosya = Path.Combine(Application.StartupPath, "sinema.db");

                        
                        File.Copy(openDialog.FileName, hedefDosya, true);

                        MessageBox.Show("Yedek başarıyla yüklendi. Verilerin güncellenmesi için program yeniden başlatılacak.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        

                        Application.Restart();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Geri yükleme hatası (Dosya kullanımda olabilir):\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }

    
    public static class SistemOlaylari
    {
       
        public delegate void VeriDegistiHandler();
        public static event VeriDegistiHandler VeriDegisti;

        public static void DegisikligiBildir()
        {
            if (VeriDegisti != null) 
            {
                VeriDegisti(); 
            }
        }
    }

}
