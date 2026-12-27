using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AkilliSepet
{
    public partial class MainMenuForm : Form
    {
        private string kullaniciEposta;

        public MainMenuForm(string eposta)
        {
            InitializeComponent();
            kullaniciEposta = eposta;
            this.Shown += MainMenuForm_Shown;
            this.Resize += MainMenuForm_Resize;

        }
        private void MainMenuForm_Shown(object sender, EventArgs e)
        {
            pnlMainMenu.Left = (this.ClientSize.Width - pnlMainMenu.Width) / 2;
            pnlMainMenu.Top = (this.ClientSize.Height - pnlMainMenu.Height) / 2;
        }

        private void MainMenuForm_Resize(object sender, EventArgs e)
        {
            pnlMainMenu.Left = (this.ClientSize.Width - pnlMainMenu.Width) / 2;
            pnlMainMenu.Top = (this.ClientSize.Height - pnlMainMenu.Height) / 2;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bttnStatistics_Click(object sender, EventArgs e)
        {
            int puan, dogru, yanlis;

            VeritabaniIslemleri.KullaniciIstatistikleriniGetir(
                kullaniciEposta,
                out puan,
                out dogru,
                out yanlis
            );

            StatisticForm istatistik = new StatisticForm(puan, dogru, yanlis);
            istatistik.ShowDialog();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            GameForm oyun = new GameForm(kullaniciEposta);

            oyun.FormClosed += (s, args) =>
            {
                this.Show();
            };

            oyun.Show();
            this.Hide();
        }

        private void btnHowToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "MARKET DEDEKTİFİ - NASIL OYNANIR?\n\n" +
                "1. Ürün kartlarını inceleyin.\n\n" +
                "2. Ürünün fiyatını ve özelliklerini değerlendirin.\n\n" +
                "3. Fiyatı kurallara uygunsa DOĞRU FİYAT sepetine sürükleyin.\n\n" +
                "4. Fiyatı kurallara aykırıysa AYKIRI FİYAT sepetine sürükleyin.\n\n" +
                "5. Doğru sınıflandırma +10 puan kazandırır.\n\n" +
                "6. Yanlış sınıflandırma -5 puan kaybettirir.\n\n" +
                "7. Bir sonraki seviyeye geçmek için en az %70 başarı gerekir.\n\n" +
                "Her seviyede 120 saniyeniz vardır. Bol şans!",
                "NASIL OYNANIR?",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void istatistikleriKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "Metin Dosyası (*.txt)|*.txt";
            kaydet.Title = "İstatistikleri Kaydet";
            kaydet.FileName = "MarketDedektifi_Istatistikleri.txt";

            if (kaydet.ShowDialog() == DialogResult.OK)
            {
                string icerik =
                    "MARKET DEDEKTİFİ - OYUN İSTATİSTİKLERİ\n\n" +
                    "Toplam Puan: " + StatisticForm.ToplamPuan + "\n" +
                    "Doğru Sayısı: " + StatisticForm.ToplamDogru + "\n" +
                    "Yanlış Sayısı: " + StatisticForm.ToplamYanlis;

                System.IO.File.WriteAllText(kaydet.FileName, icerik);

                MessageBox.Show("İstatistikler başarıyla kaydedildi!");
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void nasılOynanırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    "MARKET DEDEKTİFİ - NASIL OYNANIR?\n\n" +
    "1. Ürün kartlarını inceleyin.\n\n" +
    "2. Ürünün fiyatını ve özelliklerini değerlendirin.\n\n" +
    "3. Fiyatı kurallara uygunsa DOĞRU FİYAT sepetine sürükleyin.\n\n" +
    "4. Fiyatı kurallara aykırıysa AYKIRI FİYAT sepetine sürükleyin.\n\n" +
    "5. Doğru sınıflandırma +10 puan kazandırır.\n\n" +
    "6. Yanlış sınıflandırma -5 puan kaybettirir.\n\n" +
    "7. Sonraki seviyeye geçmek için en az %70 başarı gerekir.\n\n" +
    "Her seviyede 120 saniyeniz vardır. Bol şans!",
    "NASIL OYNANIR?",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }
    }
}
