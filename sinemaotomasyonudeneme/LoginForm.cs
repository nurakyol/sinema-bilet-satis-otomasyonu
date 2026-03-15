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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtKullaniciAdi.Text) || string.IsNullOrEmpty(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sorgu = "SELECT * FROM Kullanicilar WHERE KullaniciAdi=@ad AND Sifre=@sifre";

            using (SQLiteConnection baglanti = new SQLiteConnection(VeritabaniYonetimi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                    {
                        
                        komut.Parameters.AddWithValue("@ad", txtKullaniciAdi.Text.Trim()); 
                        komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());

                        SQLiteDataReader dr = komut.ExecuteReader();

                        if (dr.Read())
                        {
                            MessageBox.Show("Giriş Başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            
                            FrmAnaSayfa anaSayfa = new FrmAnaSayfa();
                            anaSayfa.Show();

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            
                            txtSifre.Clear();
                            txtSifre.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message);
                }
            }
        }
        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            FrmKayit kayitFormu = new FrmKayit();
            kayitFormu.Show();
        }
    }
}
