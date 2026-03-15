using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace sinemaotomasyonudeneme
{
    public partial class FrmRapor : Form
    {
        public FrmRapor()
        {
            InitializeComponent();
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {
            RaporlariGetir();
            SistemOlaylari.VeriDegisti += CiroHesapla;
            CiroHesapla();
            GrafikCiz();
        }

        private void RaporlariGetir()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    
                    string sorgu = "SELECT s.Id, f.FilmAd, s.KoltukNo, s.Fiyat, s.Tarih " +
                                   "FROM Satislar s " +
                                   "JOIN Filmler f ON s.FilmId = f.Id " +
                                   "ORDER BY s.Tarih DESC"; 

                    SQLiteDataAdapter da = new SQLiteDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvSatislar.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Liste Hatası: " + ex.Message);
                }
            }
        }

        
        public void CiroHesapla()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    
                    string sorgu = "SELECT SUM(Fiyat) FROM Satislar";
                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);

                    object sonuc = komut.ExecuteScalar();

                    if (sonuc != DBNull.Value && sonuc != null)
                    {
                        lblToplamCiro.Text = "Toplam Ciro: " + sonuc.ToString() + " TL";
                    }
                    else
                    {
                        lblToplamCiro.Text = "Toplam Ciro: 0 TL";
                    }
                }
                catch (Exception ex)
                {
                    
                }
            }
        }

        private void GrafikCiz()
        {

            // Önce grafiği temizleyelim ki üst üste binmesin
            chartFilmler.Series.Clear();
            chartFilmler.Legends.Clear();

            // Yeni bir seri (pasta dilimleri grubu) oluşturuyoruz
            System.Windows.Forms.DataVisualization.Charting.Series seri = chartFilmler.Series.Add("Turler");
            seri.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie; // Pasta Grafik

            // Grafiğin yanındaki açıklamalar (Legend) kutusunu ekleyelim
            chartFilmler.Legends.Add("TurlerLegend");

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    // --- İŞTE SİHİRLİ SQL SORGUSU ---
                    // Satislar tablosu ile Filmler tablosunu "FilmId" üzerinden birleştiriyoruz.
                    // Sonra "Tur" sütununa göre gruplayıp fiyatları topluyoruz.
                    string sorgu = @"
                SELECT F.Tur, SUM(S.Fiyat) as ToplamCiro 
                FROM Satislar S 
                INNER JOIN Filmler F ON S.FilmId = F.Id 
                GROUP BY F.Tur";

                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                    SQLiteDataReader dr = komut.ExecuteReader();

                    while (dr.Read())
                    {
                        string turAdi = dr["Tur"].ToString();
                        double ciro = Convert.ToDouble(dr["ToplamCiro"]);

                        // Grafiğe ekle: (X ekseni: Tür Adı, Y ekseni: Tutar)
                        int noktaIndex = seri.Points.AddXY(turAdi, ciro);

                        // --- GÖRSELLİK AYARLARI ---
                        // Pastanın diliminin üzerine tutarı yazalım
                        seri.Points[noktaIndex].Label = turAdi + "\n" + ciro + " TL";
                        seri.Points[noktaIndex].LegendText = turAdi; // Yandaki kutuda tür adı yazsın
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Grafik Hatası: " + ex.Message);
                }
            }
        }
    }
}
