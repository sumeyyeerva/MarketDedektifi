using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace AkilliSepet
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string adSoyad = txtFullName.Text.Trim();
            string eposta = txtEmail.Text.Trim();
            string sifre = txtRegisterPassword.Text;
            string sifreTekrar = txtConfirmPassword.Text;

            if (adSoyad == "" || eposta == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            string desen = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

            if (!Regex.IsMatch(eposta, desen))
            {
                MessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.");
                return;
            }

            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler eşleşmiyor!");
                return;
            }

            bool kayitBasarili = VeritabaniIslemleri.KullaniciEkle(adSoyad, eposta, sifre);

            if (kayitBasarili)
            {
                MessageBox.Show("Hesabınız başarıyla oluşturuldu!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Kayıt oluşturulamadı. Bu e-posta daha önce kullanılmış olabilir.");
            }
        }
    }
}