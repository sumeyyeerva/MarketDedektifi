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
    public partial class GameForm : Form
    {
        private string kullaniciEposta;
        private bool oyunKaydedildi = false;
        int dogruSayisi = 0;
    int yanlisSayisi = 0;
    int toplamUrun = 20;
    int mevcutSeviye = 1;
    int puan = 0;
    int kalanSure = 120;
        private Panel suruklenenKart = null;
        private Point fareBaslangicNoktasi;
        private Control kartinEskiPaneli;
        private Point kartinEskiKonumu;
        List<Panel> urunKartlari = new List<Panel>();
        List<Urun> urunListesi = new List<Urun>();
        List<Urun> tumUrunler = new List<Urun>();
        Random rastgele = new Random();
        public GameForm(string eposta)
        {
            InitializeComponent();
            lblRules.Text =
      "       FİYAT STANDARTLARI\n\n" +
      "━━━━━━━━━━━━━━━━━━━━\n\n" +
      "ANA RENKLER\n" +
      "17 TL - 89 TL\n\n" +
      "DİĞER RENKLER\n" +
      "34 TL - 56 TL\n\n" +
      "YİYECEKLER\n" +
      "38 TL - 97 TL\n\n" +
      "SÜT ÜRÜNLERİ\n" +
      "30 TL - 80 TL\n\n" +
      "İÇECEKLER\n" +
      "15 TL - 65 TL\n\n" +
      "AMBALAJLI ÜRÜNLER\n" +
      "20 TL - 90 TL";
            kullaniciEposta = eposta;
            StatisticForm.ToplamDogru = 0;
            StatisticForm.ToplamYanlis = 0;
            StatisticForm.ToplamPuan = 0;
            kalanSure = 180;
            lblTime.Text = "SÜRE: " + kalanSure;
            UrunleriOlustur();
            UrunleriRastgeleSec();
            UrunFiyatlariniRastgeleBelirle();
            UrunleriKontrolEt();
            UrunleriKontrolEt();
            UrunKartlariniOlustur();
            timerGame.Start();
        }


        private void timerGame_Tick(object sender, EventArgs e)
        {
            kalanSure--;

            lblTime.Text = "SÜRE: " + kalanSure;

            if (kalanSure <= 0)
            {
                timerGame.Stop();
                SeviyeyiBitir(false);
            }
        }
        private void SeviyeyiBitir(bool tumUrunlerTamamlandi)
        {
            int toplamCevap = dogruSayisi + yanlisSayisi;
            StatisticForm.ToplamDogru += dogruSayisi;
            StatisticForm.ToplamYanlis += yanlisSayisi;
            StatisticForm.ToplamPuan = puan;

            double basari = toplamCevap == 0 ? 0 :
                (double)dogruSayisi / toplamCevap * 100;

            if (tumUrunlerTamamlandi && basari >= 70 && mevcutSeviye < 4)
            {
                MessageBox.Show("Tebrikler! Sonraki seviyeye geçiyorsun.");

                mevcutSeviye++;

                toplamUrun = mevcutSeviye == 2 ? 30 :
                             mevcutSeviye == 3 ? 40 : 50;

                dogruSayisi = 0;
                yanlisSayisi = 0;
                kalanSure = 180;

                lblLevel.Text = "SEVİYE: " + mevcutSeviye;
                lblTime.Text = "SÜRE: " + kalanSure;
                lblCorrectCount.Text = "Doğru: 0";
                lblWrongCount.Text = "Yanlış: 0";
                lblSuccessRate.Text = "Başarı: %0";
                lblScore.Text = "PUAN: " + puan;

                pnlProductCards.Controls.Clear();
                urunKartlari.Clear();

                UrunleriRastgeleSec();
                UrunFiyatlariniRastgeleBelirle();
                UrunleriKontrolEt();
                UrunKartlariniOlustur();

                timerGame.Start();
            }
            else
            {
                MessageBox.Show("Oyun sona erdi! Başarı oranı: %" + basari.ToString("0"));
                if (!oyunKaydedildi)
                {
                    VeritabaniIslemleri.OyunSonucuKaydet(
                        kullaniciEposta,
                        puan,
                        StatisticForm.ToplamDogru,
                        StatisticForm.ToplamYanlis
                    );

                    oyunKaydedildi = true;

                }
                VeritabaniIslemleri.OyunSonucuKaydet(
    kullaniciEposta,
    puan,
    StatisticForm.ToplamDogru,
    StatisticForm.ToplamYanlis
);

                if (mevcutSeviye == 4 || basari < 70)
                {
                    StatisticForm istatistik = new StatisticForm();
                    istatistik.ShowDialog();
                }
            }
        }

        private void UrunleriOlustur()
        {
            urunListesi.Clear();
            tumUrunler.Clear();

            urunListesi.Add(new Urun
            {
                UrunAdi = "Muz",
                ResimYolu = "Resimler/muz.png",
                Fiyat = 50,
                Kategori = "Meyve",
                Renk = "Sarı",
               
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Süt",
                ResimYolu = "Resimler/sut.png",
                Fiyat = 45,
                Kategori = "Süt Ürünü",
                Renk = "Beyaz",
                
                AmbalajliMi = true
            });
            urunListesi.Add(new Urun
            {
                UrunAdi = "Elma",
                ResimYolu = "Resimler/elma.png",
                Fiyat = 45,
                Kategori = "Meyve",
                Renk = "Kırmızı",
                AmbalajliMi = false
            });
            urunListesi.Add(new Urun
            {
                UrunAdi = "Peynir",
                ResimYolu = "Resimler/peynir.png",
                Fiyat = 55,
                Kategori = "Süt Ürünü",
                Renk = "Beyaz",
                AmbalajliMi = true
            });
            urunListesi.Add(new Urun
            {
                UrunAdi = "Portakal",
                ResimYolu = "Resimler/portakal.png",
                Fiyat = 60,
                Kategori = "Meyve",
                Renk = "Turuncu",
                AmbalajliMi = false
            });
            urunListesi.Add(new Urun
            {
                UrunAdi = "Domates",
                ResimYolu = "Resimler/domates.png",
                Fiyat = 50,
                Kategori = "Sebze",
                Renk = "Kırmızı",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Salatalık",
                ResimYolu = "Resimler/salatalik.png",
                Fiyat = 40,
                Kategori = "Sebze",
                Renk = "Yeşil",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Yoğurt",
                ResimYolu = "Resimler/yogurt.png",
                Fiyat = 65,
                Kategori = "Süt Ürünü",
                Renk = "Beyaz",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Meyve Suyu",
                ResimYolu = "Resimler/meyvesuyu.png",
                Fiyat = 35,
                Kategori = "İçecek",
                Renk = "Turuncu",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Su",
                ResimYolu = "Resimler/su.png",
                Fiyat = 20,
                Kategori = "İçecek",
                Renk = "Mavi",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Çikolata",
                ResimYolu = "Resimler/cikolata.png",
                Fiyat = 45,
                Kategori = "Yiyecek",
                Renk = "Kahverengi",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Makarna",
                ResimYolu = "Resimler/makarna.png",
                Fiyat = 50,
                Kategori = "Yiyecek",
                Renk = "Sarı",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Bisküvi",
                ResimYolu = "Resimler/biskuvi.png",
                Fiyat = 40,
                Kategori = "Yiyecek",
                Renk = "Kahverengi",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Ekmek",
                ResimYolu = "Resimler/ekmek.png",
                Fiyat = 35,
                Kategori = "Yiyecek",
                Renk = "Kahverengi",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Çilek",
                ResimYolu = "Resimler/cilek.png",
                Fiyat = 55,
                Kategori = "Meyve",
                Renk = "Kırmızı",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Limon",
                ResimYolu = "Resimler/limon.png",
                Fiyat = 45,
                Kategori = "Meyve",
                Renk = "Sarı",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Ayran",
                ResimYolu = "Resimler/ayran.png",
                Fiyat = 30,
                Kategori = "İçecek",
                Renk = "Beyaz",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Tereyağı",
                ResimYolu = "Resimler/tereyagi.png",
                Fiyat = 70,
                Kategori = "Süt Ürünü",
                Renk = "Sarı",
                AmbalajliMi = true
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Patates",
                ResimYolu = "Resimler/patates.png",
                Fiyat = 50,
                Kategori = "Sebze",
                Renk = "Kahverengi",
                AmbalajliMi = false
            });

            urunListesi.Add(new Urun
            {
                UrunAdi = "Kola",
                ResimYolu = "Resimler/kola.png",
                Fiyat = 40,
                Kategori = "İçecek",
                Renk = "Siyah",
                AmbalajliMi = true
            });
            urunListesi.Add(new Urun { UrunAdi = "Armut", Fiyat = 45, Kategori = "Meyve", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/armut.png" });
            urunListesi.Add(new Urun { UrunAdi = "Karpuz", Fiyat = 65, Kategori = "Meyve", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/karpuz.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kiraz", Fiyat = 55, Kategori = "Meyve", Renk = "Kırmızı", AmbalajliMi = false, ResimYolu = "Resimler/kiraz.png" });
            urunListesi.Add(new Urun { UrunAdi = "Üzüm", Fiyat = 40, Kategori = "Meyve", Renk = "Mor", AmbalajliMi = false, ResimYolu = "Resimler/uzum.png" });
            urunListesi.Add(new Urun { UrunAdi = "Ananas", Fiyat = 75, Kategori = "Meyve", Renk = "Sarı", AmbalajliMi = false, ResimYolu = "Resimler/ananas.png" });
            urunListesi.Add(new Urun { UrunAdi = "Şeftali", Fiyat = 50, Kategori = "Meyve", Renk = "Turuncu", AmbalajliMi = false, ResimYolu = "Resimler/seftali.png" });

            urunListesi.Add(new Urun { UrunAdi = "Havuç", Fiyat = 45, Kategori = "Sebze", Renk = "Turuncu", AmbalajliMi = false, ResimYolu = "Resimler/havuc.png" });
            urunListesi.Add(new Urun { UrunAdi = "Brokoli", Fiyat = 50, Kategori = "Sebze", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/brokoli.png" });
            urunListesi.Add(new Urun { UrunAdi = "Patlıcan", Fiyat = 60, Kategori = "Sebze", Renk = "Mor", AmbalajliMi = false, ResimYolu = "Resimler/patlican.png" });
            urunListesi.Add(new Urun { UrunAdi = "Soğan", Fiyat = 35, Kategori = "Sebze", Renk = "Beyaz", AmbalajliMi = false, ResimYolu = "Resimler/sogan.png" });
            urunListesi.Add(new Urun { UrunAdi = "Biber", Fiyat = 40, Kategori = "Sebze", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/biber.png" });
            urunListesi.Add(new Urun { UrunAdi = "Marul", Fiyat = 45, Kategori = "Sebze", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/marul.png" });
            urunListesi.Add(new Urun { UrunAdi = "Mısır", Fiyat = 55, Kategori = "Sebze", Renk = "Sarı", AmbalajliMi = false, ResimYolu = "Resimler/misir.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kivi", Fiyat = 42, Kategori = "Meyve", Renk = "Yeşil", AmbalajliMi = false, ResimYolu = "Resimler/kivi.png" });
            urunListesi.Add(new Urun { UrunAdi = "Mandalina", Fiyat = 48, Kategori = "Meyve", Renk = "Turuncu", AmbalajliMi = false, ResimYolu = "Resimler/mandalina.png" });

            urunListesi.Add(new Urun { UrunAdi = "Dondurma", Fiyat = 65, Kategori = "Süt Ürünü", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/dondurma.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kaşar Peyniri", Fiyat = 75, Kategori = "Süt Ürünü", Renk = "Sarı", AmbalajliMi = true, ResimYolu = "Resimler/kasarpeyniri.png" });
            urunListesi.Add(new Urun { UrunAdi = "Krema", Fiyat = 40, Kategori = "Süt Ürünü", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/krema.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kefir", Fiyat = 45, Kategori = "Süt Ürünü", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/kefir.png" });
            urunListesi.Add(new Urun { UrunAdi = "Labne", Fiyat = 50, Kategori = "Süt Ürünü", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/labne.png" });

            urunListesi.Add(new Urun { UrunAdi = "Sütlü Çikolata", Fiyat = 45, Kategori = "Yiyecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/sutlucikolata.png" });
            urunListesi.Add(new Urun { UrunAdi = "Pirinç", Fiyat = 50, Kategori = "Yiyecek", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/pirinc.png" });
            urunListesi.Add(new Urun { UrunAdi = "Un", Fiyat = 40, Kategori = "Yiyecek", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/un.png" });
            urunListesi.Add(new Urun { UrunAdi = "Tuz", Fiyat = 35, Kategori = "Yiyecek", Renk = "Beyaz", AmbalajliMi = true, ResimYolu = "Resimler/tuz.png" });
            urunListesi.Add(new Urun { UrunAdi = "Zeytin", Fiyat = 55, Kategori = "Yiyecek", Renk = "Siyah", AmbalajliMi = true, ResimYolu = "Resimler/zeytin.png" });
            urunListesi.Add(new Urun { UrunAdi = "Bal", Fiyat = 80, Kategori = "Yiyecek", Renk = "Sarı", AmbalajliMi = true, ResimYolu = "Resimler/bal.png" });
            urunListesi.Add(new Urun { UrunAdi = "Reçel", Fiyat = 60, Kategori = "Yiyecek", Renk = "Kırmızı", AmbalajliMi = true, ResimYolu = "Resimler/recel.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kraker", Fiyat = 45, Kategori = "Yiyecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/kraker.png" });
            urunListesi.Add(new Urun { UrunAdi = "Mısır Gevreği", Fiyat = 50, Kategori = "Yiyecek", Renk = "Sarı", AmbalajliMi = true, ResimYolu = "Resimler/misirgevegi.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kek", Fiyat = 55, Kategori = "Yiyecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/kek.png" });
            urunListesi.Add(new Urun { UrunAdi = "Türk Kahvesi", Fiyat = 65, Kategori = "Yiyecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/turkkahvesi.png" });
            urunListesi.Add(new Urun { UrunAdi = "Çay", Fiyat = 45, Kategori = "Yiyecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/cay.png" });

            urunListesi.Add(new Urun { UrunAdi = "Gazoz", Fiyat = 40, Kategori = "İçecek", Renk = "Yeşil", AmbalajliMi = true, ResimYolu = "Resimler/gazoz.png" });
            urunListesi.Add(new Urun { UrunAdi = "Limonata", Fiyat = 35, Kategori = "İçecek", Renk = "Sarı", AmbalajliMi = true, ResimYolu = "Resimler/limonata.png" });
            urunListesi.Add(new Urun { UrunAdi = "Kahve", Fiyat = 50, Kategori = "İçecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/kahve.png" });
            urunListesi.Add(new Urun { UrunAdi = "Soğuk Çay", Fiyat = 45, Kategori = "İçecek", Renk = "Turuncu", AmbalajliMi = true, ResimYolu = "Resimler/sogukcay.png" });
            urunListesi.Add(new Urun { UrunAdi = "Enerji İçeceği", Fiyat = 70, Kategori = "İçecek", Renk = "Siyah", AmbalajliMi = true, ResimYolu = "Resimler/enerjiicecegi.png" });
            urunListesi.Add(new Urun { UrunAdi = "Soda", Fiyat = 30, Kategori = "İçecek", Renk = "Yeşil", AmbalajliMi = true, ResimYolu = "Resimler/soda.png" });
            urunListesi.Add(new Urun { UrunAdi = "Sıcak Çikolata", Fiyat = 50, Kategori = "İçecek", Renk = "Kahverengi", AmbalajliMi = true, ResimYolu = "Resimler/sicakcikolata.png" });
            urunListesi.Add(new Urun { UrunAdi = "Vişne Suyu", Fiyat = 40, Kategori = "İçecek", Renk = "Kırmızı", AmbalajliMi = true, ResimYolu = "Resimler/visnesuyu.png" });
            tumUrunler.AddRange(urunListesi);
        }
        private void UrunleriRastgeleSec()
        {
            urunListesi.Clear();

            int secilecekSayi = mevcutSeviye == 1 ? 15 :
                     mevcutSeviye == 2 ? 20 :
                     mevcutSeviye == 3 ? 25 : 30;
            List<Urun> secenekler = new List<Urun>(tumUrunler);

            for (int i = 0; i < secilecekSayi; i++)
            {
                int secilenIndex = rastgele.Next(secenekler.Count);

                urunListesi.Add(secenekler[secilenIndex]);

                secenekler.RemoveAt(secilenIndex);
            }
        }
        private void UrunFiyatlariniRastgeleBelirle()
        {
            for (int i = 0; i < urunListesi.Count; i++)
            {
                if (i % 2 == 0)
                {
                    urunListesi[i].Fiyat = rastgele.Next(40, 57);
                }
                else
                {
                    if (rastgele.Next(2) == 0)
                        urunListesi[i].Fiyat = rastgele.Next(10, 31);
                    else
                        urunListesi[i].Fiyat = rastgele.Next(98, 111);
                }
            }
        }
        private void UrunleriKontrolEt()
        {
            foreach (Urun urun in urunListesi)
            {
                List<string> ihlaller = new List<string>();

                if (urun.Renk == "Sarı" || urun.Renk == "Kırmızı" || urun.Renk == "Mavi")
                {
                    if (urun.Fiyat < 17 || urun.Fiyat > 89)
                        ihlaller.Add("Ana renk fiyat kuralı (17-89 TL)");
                }
                else
                {
                    if (urun.Fiyat < 34 || urun.Fiyat > 56)
                        ihlaller.Add("Diğer renkler fiyat kuralı (34-56 TL)");
                }
                if (urun.Kategori == "Meyve" || urun.Kategori == "Sebze" || urun.Kategori == "Yiyecek")
                {
                    if (urun.Fiyat < 38 || urun.Fiyat > 97)
                        ihlaller.Add("Yiyecek fiyat kuralı (38-97 TL)");
                }
                else if (urun.Kategori == "Süt Ürünü")
                {
                    if (urun.Fiyat < 30 || urun.Fiyat > 80)
                        ihlaller.Add("Süt ürünleri fiyat kuralı (30-80 TL)");
                }
                else if (urun.Kategori == "İçecek")
                {
                    if (urun.Fiyat < 15 || urun.Fiyat > 65)
                        ihlaller.Add("İçecek fiyat kuralı (15-65 TL)");
                }

                if (urun.AmbalajliMi)
                {
                    if (urun.Fiyat < 20 || urun.Fiyat > 90)
                        ihlaller.Add("Ambalajlı ürün fiyat kuralı (20-90 TL)");
                }

                urun.AykiriMi = ihlaller.Count > 0;

                if (urun.AykiriMi)
                    urun.Aciklama = "İhlal edilen kurallar: " + string.Join(", ", ihlaller);
                else
                    urun.Aciklama = "Ürün tüm fiyat kurallarına uygun.";
            }
        }
        private void UrunKartlariniOlustur()
        {
            pnlProductCards.Controls.Clear();
            pnlProductCards.AutoScroll = true;
            urunKartlari.Clear();
            for (int i = 0; i < urunListesi.Count; i++)
            {
                Urun urun = urunListesi[i];
                Panel kart = new Panel();
                PictureBox urunResmi = new PictureBox();
                urunResmi.Size = new Size(65, 50);
                urunResmi.Location = new Point(22, 5);
                urunResmi.SizeMode = PictureBoxSizeMode.Zoom;
                urunResmi.Image = Image.FromFile(urun.ResimYolu);
                kart.Controls.Add(urunResmi);
                kart.Tag = urun;
                int sutun = i % 6;
                int satir = i / 6;
                kart.Location = new Point(10 + sutun * 125, 10 + satir * 105);
                kart.Size = new Size(110, 100);
                kart.Margin = new Padding(5);
                kart.BackColor = Color.WhiteSmoke;
                kart.AllowDrop = false;
                kart.MouseDown += Kart_MouseDown;
                kart.MouseMove += Kart_MouseMove;
                kart.MouseUp += Kart_MouseUp;
                Label urunAdi = new Label();
                urunAdi.Text = urun.UrunAdi;
                urunAdi.Location = new Point(5, 52);
                urunAdi.Size = new Size(140, 30);
                urunAdi.TextAlign = ContentAlignment.MiddleCenter;
                urunAdi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                urunAdi.Width = kart.Width;

                Label urunFiyati = new Label();
                urunFiyati.Text = "Fiyat: " + urun.Fiyat + " TL";
                urunFiyati.Location = new Point(5, 78);
                urunFiyati.Size = new Size(140, 25);
                urunFiyati.TextAlign = ContentAlignment.MiddleCenter;
                urunFiyati.Width = kart.Width;

                kart.Controls.Add(urunAdi);
                kart.Controls.Add(urunFiyati);
                urunAdi.MouseDown += Kart_MouseDown;
                urunFiyati.MouseDown += Kart_MouseDown;
                urunResmi.MouseDown += Kart_MouseDown;

                urunAdi.MouseMove += Kart_MouseMove;
                urunFiyati.MouseMove += Kart_MouseMove;
                urunResmi.MouseMove += Kart_MouseMove;

                urunAdi.MouseUp += Kart_MouseUp;
                urunFiyati.MouseUp += Kart_MouseUp;
                urunResmi.MouseUp += Kart_MouseUp;
                kart.BorderStyle = BorderStyle.FixedSingle;

                urunKartlari.Add(kart);
                pnlProductCards.Controls.Add(kart);
            }

        }
      

        private void pnlCorrectBasket_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Panel)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }
        private void Kart_MouseDown(object sender, MouseEventArgs e)
        {
            Control kaynak = sender as Control;
            Panel kart = kaynak as Panel ?? kaynak.Parent as Panel;

            if (kart != null)
            {
                suruklenenKart = kart;
                kartinEskiPaneli = kart.Parent;
                kartinEskiKonumu = kart.Location;

                Point ekranKonumu = kart.Parent.PointToScreen(kart.Location);

                fareBaslangicNoktasi = new Point(
                    Cursor.Position.X - ekranKonumu.X,
                    Cursor.Position.Y - ekranKonumu.Y
                );

                kart.Parent = this;
                kart.BringToFront();
                kart.Location = this.PointToClient(ekranKonumu);
                kart.BringToFront();
                kart.Visible = true;
                kaynak.Capture = true;
               
            }
        }

        private void Kart_MouseMove(object sender, MouseEventArgs e)
        {
            if (suruklenenKart == null || e.Button != MouseButtons.Left)
                return;

            Point yeniKonum = this.PointToClient(Cursor.Position);

            suruklenenKart.Location = new Point(
                yeniKonum.X - fareBaslangicNoktasi.X,
                yeniKonum.Y - fareBaslangicNoktasi.Y
            );
        }

        private void Kart_MouseUp(object sender, MouseEventArgs e)
        {
         
            if (suruklenenKart == null)
                return;

            suruklenenKart.Capture = false;

            Point fareKonumu = Cursor.Position;

            bool dogruSepeteBirakildi =
     pnlCorrectBasket.RectangleToScreen(
         pnlCorrectBasket.ClientRectangle).Contains(fareKonumu)
     || picCorrectBasket.RectangleToScreen(
         picCorrectBasket.ClientRectangle).Contains(fareKonumu);

            bool aykiriSepeteBirakildi =
      pnlOutlierBasket.RectangleToScreen(
          pnlOutlierBasket.ClientRectangle).Contains(fareKonumu)
      || picOutlierBasket.RectangleToScreen(
          picOutlierBasket.ClientRectangle).Contains(fareKonumu);
            Panel kart = suruklenenKart;

            if (dogruSepeteBirakildi || aykiriSepeteBirakildi)
            {
                Urun urun = (Urun)kart.Tag;

                bool dogruMu = aykiriSepeteBirakildi
                    ? urun.AykiriMi
                    : !urun.AykiriMi;

                if (dogruMu)
                {
                    dogruSayisi++;
                    puan += 10;
                    lblBildirim.Text = "Doğru sınıflandırma! +10 puan";
                    lblBildirim.Visible = true;
                    lblBildirim.BringToFront();
                    timerBildirim.Stop();
                    timerBildirim.Start();
                }
                else
                {
                    yanlisSayisi++;
                    puan -= 5;
                    lblBildirim.Text = "Yanlış sınıflandırma! -5 puan";
                    lblBildirim.Visible = true;
                    lblBildirim.BringToFront();
                    timerBildirim.Stop();
                    timerBildirim.Start();
                }

                lblScore.Text = "PUAN: " + puan;
                lblCorrectCount.Text = "Doğru: " + dogruSayisi;
                lblWrongCount.Text = "Yanlış: " + yanlisSayisi;

                int toplamCevap = dogruSayisi + yanlisSayisi;
                double basari = (double)dogruSayisi / toplamCevap * 100;

                lblSuccessRate.Text = "Başarı: %" + basari.ToString("0");

                urunKartlari.Remove(kart);
                kart.Dispose();
                if (urunKartlari.Count == 0)
                {
                    timerGame.Stop();
                    SeviyeyiBitir(true);
                }
            }
            else
            {
                kart.Parent = kartinEskiPaneli;
                kart.Location = kartinEskiKonumu;
            }

            suruklenenKart = null;
        }
        private void pnlOutlierBasket_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Panel)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

private void pnlCorrectBasket_DragDrop(object sender, DragEventArgs e)
        {
            Panel kart = (Panel)e.Data.GetData(typeof(Panel));

            if (kart != null)
            {
                if (!urunKartlari.Contains(kart))
                {
                    return;
                }
                Urun urun = (Urun)kart.Tag;

                if (urun.AykiriMi == false)
                {        
                    dogruSayisi++;
                    puan += 10;
                    MessageBox.Show("Doğru sınıflandırma! +10 puan");
                }
                else
                {
                    yanlisSayisi++;
                    puan -= 5;
                    MessageBox.Show("Yanlış sınıflandırma! " + urun.Aciklama);
                }
                lblScore.Text = "PUAN: " + puan;
                lblCorrectCount.Text = "Doğru: " + dogruSayisi;
                lblWrongCount.Text = "Yanlış: " + yanlisSayisi;

                int toplamCevap = dogruSayisi + yanlisSayisi;

                double basari = (double)dogruSayisi / toplamCevap * 100;

                lblSuccessRate.Text = "Başarı: %" + basari.ToString("0");
                urunKartlari.Remove(kart);
                pnlProductCards.Controls.Remove(kart);
            }
        }

        private void pnlOutlierBasket_DragDrop(object sender, DragEventArgs e)
        {
            Panel kart = (Panel)e.Data.GetData(typeof(Panel));

            if (kart != null)
            {
                if (!urunKartlari.Contains(kart))
                {
                    return;
                }
                Urun urun = (Urun)kart.Tag;
                if (urun.AykiriMi == true)
                {
                    dogruSayisi++;
                    puan += 10;
                    MessageBox.Show("Doğru sınıflandırma! +10 puan");
                }
                else
                {
                    yanlisSayisi++;
                    puan -= 5;
                    MessageBox.Show("Yanlış sınıflandırma! " + urun.Aciklama);
                }
                lblScore.Text = "PUAN: " + puan;
                lblCorrectCount.Text = "Doğru: " + dogruSayisi;
                lblWrongCount.Text = "Yanlış: " + yanlisSayisi;

                int toplamCevap = dogruSayisi + yanlisSayisi;

                double basari = (double)dogruSayisi / toplamCevap * 100;

                lblSuccessRate.Text = "Başarı: %" + basari.ToString("0");
                urunKartlari.Remove(kart);
                pnlProductCards.Controls.Remove(kart);
            }
        }

        private void timerBildirim_Tick(object sender, EventArgs e)
        {
            lblBildirim.Visible = false;
            timerBildirim.Stop();
        }

        private void lblProductsTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
