using System;
using System.Data.SQLite;
using System.IO;

namespace sinemaotomasyonudeneme 
{
    public class VeritabaniYonetimi
    {
        
        private static string dbDosyaAdi = "SinemaDB.db";

        
        public static string BaglantiCumlesi = $"Data Source={dbDosyaAdi};Version=3;Pooling=False;journal Mode=WAL;";
  

        public static void Baslat()
        {
            
            if (!File.Exists(dbDosyaAdi))
            {
                SQLiteConnection.CreateFile(dbDosyaAdi);
                Console.WriteLine("Veritabanı dosyası oluşturuldu.");
            }

            
            TablolariOlustur();
        }

        private static void TablolariOlustur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                
                string sqlKullanici = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL
                    );";

                
                string sqlFilm = @"
                    CREATE TABLE IF NOT EXISTS Filmler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FilmAd TEXT NOT NULL,
                        Tur TEXT,
                        Sure TEXT
                    );";

                
                string sqlSatis = @"
                    CREATE TABLE IF NOT EXISTS Satislar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FilmId INTEGER,
                        KoltukNo TEXT,
                        Fiyat REAL,
                        Tarih TEXT,
                        FOREIGN KEY(FilmId) REFERENCES Filmler(Id)
                    );";

                
                using (SQLiteCommand komut = new SQLiteCommand(baglanti))
                {
                    komut.CommandText = sqlKullanici;
                    komut.ExecuteNonQuery();

                    komut.CommandText = sqlFilm;
                    komut.ExecuteNonQuery();

                    komut.CommandText = sqlSatis;
                    komut.ExecuteNonQuery();

                    
                    try
                    {
                        komut.CommandText = "INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1234')";
                        komut.ExecuteNonQuery();
                    }
                    catch { } 
                }
            }
        }
    }
}