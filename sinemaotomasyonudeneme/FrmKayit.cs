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

namespace sinemaotomasyonudeneme
{
    public partial class FrmKayit : Form
    {
        public FrmKayit()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            
            if (txtYeniKullanici.Text == "" || txtYeniSifre.Text == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre belirleyiniz!", "Uyarı");
                return;
            }

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    string sorgu = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@kadi, @sifre)";

                    SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@kadi", txtYeniKullanici.Text);
                    komut.Parameters.AddWithValue("@sifre", txtYeniSifre.Text);

                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kayıt Başarıyla Oluşturuldu! Giriş yapabilirsiniz.");

                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message);
                }
            }
        }
    }
}
