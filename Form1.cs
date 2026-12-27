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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string eposta = txtUsername.Text.Trim();
            string sifre = txtPassword.Text;

            if (eposta == "" || sifre == "")
            {
                MessageBox.Show("E-posta ve şifrenizi girin.");
                return;
            }
            bool girisBasarili =
                VeritabaniIslemleri.KullaniciDogrula(eposta, sifre);

            if (girisBasarili)
            {
                MessageBox.Show("Giriş başarılı!");

                MainMenuForm menu = new MainMenuForm(eposta);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("E-posta veya şifre hatalı!");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm kayit = new RegisterForm();
            kayit.ShowDialog();
        }
    }
}