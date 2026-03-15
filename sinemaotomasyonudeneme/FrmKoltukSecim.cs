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
using System.IO;

namespace sinemaotomasyonudeneme
{
    public partial class FrmKoltukSecim : Form
    {
        
        int _filmId;
        string _filmAdi;
        List<string> _secilenKoltuklar = new List<string>();
        double _fiyat = 150.0;
        public FrmKoltukSecim(string filmId, string filmAdi)
        {
            InitializeComponent();
            _filmId = Convert.ToInt32(filmId);
            _filmAdi = filmAdi;
        }

        private void FrmKoltukSecim_Load(object sender, EventArgs e)
        {
            
            lblFilmBilgi.Text = _filmAdi + " - Koltuk Seçimi";

            
            KoltuklariGetir();
        }


        private void KoltuklariGetir()
        {
            pnlKoltuklar.Controls.Clear(); 
            _secilenKoltuklar.Clear();
            lblSecilenKoltuk.Text = "Seçilen Koltuk: Yok";

            
            List<string> doluKoltuklar = new List<string>();

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sorgu = "SELECT KoltukNo FROM Satislar WHERE FilmId=@id";
                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", _filmId);
                    SQLiteDataReader dr = komut.ExecuteReader();
                    while (dr.Read())
                    {
                        doluKoltuklar.Add(dr["KoltukNo"].ToString());
                    }
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }

            
            for (int i = 1; i <= 36; i++)
            {
                Button btn = new Button();
                btn.Text = i.ToString();
                btn.Width = 60;
                btn.Height = 60;
                btn.Margin = new Padding(8);
                btn.Font = new Font("Arial", 12, FontStyle.Bold);

                
                if (doluKoltuklar.Contains(i.ToString()))
                {
                    btn.BackColor = Color.Red; 
                    btn.Enabled = false; 
                }
                else
                {
                    btn.BackColor = Color.LightGreen; 
                    btn.Click += Koltuk_Click; 
                }

                pnlKoltuklar.Controls.Add(btn);
            }
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;

            if (tiklanan.BackColor == Color.Orange)
            {
                tiklanan.BackColor = Color.LightGreen;
                _secilenKoltuklar.Remove(tiklanan.Text);
            }
            else
            {
                
                tiklanan.BackColor = Color.Orange;
                _secilenKoltuklar.Add(tiklanan.Text);
            }

            
            string koltuklarYazisi = string.Join(", ", _secilenKoltuklar);

            
            double toplamTutar = _secilenKoltuklar.Count * _fiyat;

            lblSecilenKoltuk.Text = "Koltuklar: " + koltuklarYazisi + " | Toplam: " + toplamTutar + " TL";
        }


        private void btnBiletKes_Click(object sender, EventArgs e)
        {
            if (_secilenKoltuklar.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir koltuk seçiniz!");
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    
                    foreach (string koltukNo in _secilenKoltuklar)
                    {
                        string sorgu = "INSERT INTO Satislar (FilmId, KoltukNo, Fiyat, Tarih) VALUES (@fid, @kno, @fiyat, @tarih)";
                        SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                        komut.Parameters.AddWithValue("@fid", _filmId);
                        komut.Parameters.AddWithValue("@kno", koltukNo);
                        komut.Parameters.AddWithValue("@fiyat", _fiyat);
                        komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString());
                        komut.ExecuteNonQuery();
                    }


                    MessageBox.Show("İşlem Tamam!\nToplam " + _secilenKoltuklar.Count + " adet bilet satıldı.");

                    
                    KoltuklariGetir();

                    SistemOlaylari.DegisikligiBildir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Satış Hatası: " + ex.Message);
                }
            }
        }
    }
}
