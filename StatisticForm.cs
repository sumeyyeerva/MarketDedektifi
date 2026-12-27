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
    public partial class StatisticForm : Form
    {
        public static int ToplamDogru = 0;
        public static int ToplamYanlis = 0;
        public static int ToplamPuan = 0;
        public StatisticForm()
        {
            InitializeComponent();
            IstatistikGrafiginiOlustur();
        }
        public StatisticForm(int puan, int dogru, int yanlis)
        {
            InitializeComponent();

            ToplamPuan = puan;
            ToplamDogru = dogru;
            ToplamYanlis = yanlis;

            IstatistikGrafiginiOlustur();
        }
        private void StatisticForm_Load(object sender, EventArgs e)
        {
            lblTotalScore.Text = "TOPLAM PUAN: " + ToplamPuan;
            lblCorrect.Text = "DOĞRU SAYISI: " + ToplamDogru;
            lblWrong.Text = "YANLIŞ SAYISI: " + ToplamYanlis;

            int toplam = ToplamDogru + ToplamYanlis;

            double basari = toplam == 0 ? 0 :
                (double)ToplamDogru / toplam * 100;

            lblSuccesRate.Text = "BAŞARI ORANI: %" + basari.ToString("0");
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
        private void IstatistikGrafiginiOlustur()
        {
            chartStatistics.Series.Clear();

            chartStatistics.Series.Add("Oyun Sonucu");

            chartStatistics.Series["Oyun Sonucu"].ChartType =
                System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            chartStatistics.Series["Oyun Sonucu"].Points.AddXY(
                "Doğru", ToplamDogru);

            chartStatistics.Series["Oyun Sonucu"].Points.AddXY(
                "Yanlış", ToplamYanlis);
        }
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBackToMenu_Click_1(object sender, EventArgs e)
        {
            this.Close();

            foreach (Form form in Application.OpenForms)
            {
                if (form is MainMenuForm)
                {
                    form.Show();
                    break;
                }
            }
        }
    }

}
