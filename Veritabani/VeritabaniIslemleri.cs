using System;
using System.Data.SQLite;
using System.IO;

namespace AkilliSepet
{
    public class VeritabaniIslemleri
    {
        static string dbYolu = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "MarketDedektifi.db");

        static string baglantiMetni =
            "Data Source=" + dbYolu + ";Version=3;";

        public static void VeritabaniOlustur()
        {
            if (!File.Exists(dbYolu))
            {
                SQLiteConnection.CreateFile(dbYolu);
            }

            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiMetni))
            {
                baglanti.Open();

                string sorgu = @"CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    AdSoyad TEXT,
                    KullaniciAdi TEXT UNIQUE,
                    Sifre TEXT,
                    KayitTarihi TEXT
                )";
                string oyunTablosu = @"CREATE TABLE IF NOT EXISTS OyunSonuclari (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    KullaniciAdi TEXT,
    ToplamPuan INTEGER,
    DogruSayisi INTEGER,
    YanlisSayisi INTEGER,
    Tarih TEXT
)";

                using (SQLiteCommand komut = new SQLiteCommand(oyunTablosu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                using (SQLiteCommand komut =
                    new SQLiteCommand(sorgu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

               bool adSoyadVar = false;

                using (SQLiteCommand komut =
                    new SQLiteCommand(
                        "PRAGMA table_info(Kullanicilar)", baglanti))
                using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        if (okuyucu["name"].ToString() == "AdSoyad")
                            adSoyadVar = true;
                    }
                }

                if (!adSoyadVar)
                {
                    using (SQLiteCommand komut =
                        new SQLiteCommand(
                            "ALTER TABLE Kullanicilar ADD COLUMN AdSoyad TEXT",
                            baglanti))
                    {
                        komut.ExecuteNonQuery();
                    }
                }
            }
        }

        public static bool KullaniciEkle(
            string adSoyad, string eposta, string sifre)
        {
            try
            {
                using (SQLiteConnection baglanti =
                    new SQLiteConnection(baglantiMetni))
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO Kullanicilar
                        (AdSoyad, KullaniciAdi, Sifre, KayitTarihi)
                        VALUES (@adSoyad, @eposta, @sifre, @tarih)";

                    using (SQLiteCommand komut =
                        new SQLiteCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@adSoyad", adSoyad);
                        komut.Parameters.AddWithValue("@eposta", eposta);
                        komut.Parameters.AddWithValue("@sifre", sifre);
                        komut.Parameters.AddWithValue(
                            "@tarih", DateTime.Now.ToString());

                        komut.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool KullaniciDogrula(
            string eposta, string sifre)
        {
            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiMetni))
            {
                baglanti.Open();

                string sorgu = @"SELECT COUNT(*) FROM Kullanicilar
                    WHERE KullaniciAdi = @eposta AND Sifre = @sifre";

                using (SQLiteCommand komut =
                    new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@eposta", eposta);
                    komut.Parameters.AddWithValue("@sifre", sifre);

                    return Convert.ToInt32(
                        komut.ExecuteScalar()) > 0;
                }
            }
        }
        public static void OyunSonucuKaydet(string eposta, int puan, int dogru, int yanlis)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiMetni))
            {
                baglanti.Open();

                string sorgu = @"INSERT INTO OyunSonuclari
            (KullaniciAdi, ToplamPuan, DogruSayisi, YanlisSayisi, Tarih)
            VALUES (@eposta, @puan, @dogru, @yanlis, @tarih)";

                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@eposta", eposta);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@dogru", dogru);
                    komut.Parameters.AddWithValue("@yanlis", yanlis);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString());

                    komut.ExecuteNonQuery();
                }
            }
        }
        public static void KullaniciIstatistikleriniGetir(
    string eposta, out int puan, out int dogru, out int yanlis)
        {
            puan = 0;
            dogru = 0;
            yanlis = 0;

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiMetni))
            {
                baglanti.Open();

                string sorgu = @"SELECT
            COALESCE(SUM(ToplamPuan), 0),
            COALESCE(SUM(DogruSayisi), 0),
            COALESCE(SUM(YanlisSayisi), 0)
            FROM OyunSonuclari
            WHERE KullaniciAdi = @eposta";

                using (SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@eposta", eposta);

                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            puan = Convert.ToInt32(okuyucu[0]);
                            dogru = Convert.ToInt32(okuyucu[1]);
                            yanlis = Convert.ToInt32(okuyucu[2]);
                        }
                    }
                }
            }
        }
    }
}