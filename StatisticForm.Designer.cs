namespace AkilliSepet
{
    partial class StatisticForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalScore = new System.Windows.Forms.Label();
            this.lblCorrect = new System.Windows.Forms.Label();
            this.lblWrong = new System.Windows.Forms.Label();
            this.lblSuccesRate = new System.Windows.Forms.Label();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            this.chartStatistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(27, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(181, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "OYUN İSTATİSTİKLERİ";
            // 
            // lblTotalScore
            // 
            this.lblTotalScore.AutoSize = true;
            this.lblTotalScore.Location = new System.Drawing.Point(31, 79);
            this.lblTotalScore.Name = "lblTotalScore";
            this.lblTotalScore.Size = new System.Drawing.Size(119, 20);
            this.lblTotalScore.TabIndex = 1;
            this.lblTotalScore.Text = "Toplam Puan: 0";
            // 
            // lblCorrect
            // 
            this.lblCorrect.AutoSize = true;
            this.lblCorrect.Location = new System.Drawing.Point(31, 130);
            this.lblCorrect.Name = "lblCorrect";
            this.lblCorrect.Size = new System.Drawing.Size(115, 20);
            this.lblCorrect.TabIndex = 2;
            this.lblCorrect.Text = "Doğru Sayısı: 0";
            // 
            // lblWrong
            // 
            this.lblWrong.AutoSize = true;
            this.lblWrong.Location = new System.Drawing.Point(31, 171);
            this.lblWrong.Name = "lblWrong";
            this.lblWrong.Size = new System.Drawing.Size(114, 20);
            this.lblWrong.TabIndex = 3;
            this.lblWrong.Text = "Yanlış Sayısı: 0";
            // 
            // lblSuccesRate
            // 
            this.lblSuccesRate.AutoSize = true;
            this.lblSuccesRate.Location = new System.Drawing.Point(31, 212);
            this.lblSuccesRate.Name = "lblSuccesRate";
            this.lblSuccesRate.Size = new System.Drawing.Size(127, 20);
            this.lblSuccesRate.TabIndex = 4;
            this.lblSuccesRate.Text = "Başarı Oranı: %0";
            // 
            // btnBackToMenu
            // 
            this.btnBackToMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBackToMenu.Location = new System.Drawing.Point(334, 350);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(213, 45);
            this.btnBackToMenu.TabIndex = 5;
            this.btnBackToMenu.Text = "ANA MENÜYE DÖN";
            this.btnBackToMenu.UseVisualStyleBackColor = true;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click_1);
            // 
            // chartStatistics
            // 
            chartArea3.Name = "ChartArea1";
            this.chartStatistics.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartStatistics.Legends.Add(legend3);
            this.chartStatistics.Location = new System.Drawing.Point(334, 35);
            this.chartStatistics.Name = "chartStatistics";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartStatistics.Series.Add(series3);
            this.chartStatistics.Size = new System.Drawing.Size(300, 300);
            this.chartStatistics.TabIndex = 6;
            this.chartStatistics.Text = "chart1";
            this.chartStatistics.Click += new System.EventHandler(this.chart1_Click);
            // 
            // StatisticForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chartStatistics);
            this.Controls.Add(this.btnBackToMenu);
            this.Controls.Add(this.lblSuccesRate);
            this.Controls.Add(this.lblWrong);
            this.Controls.Add(this.lblCorrect);
            this.Controls.Add(this.lblTotalScore);
            this.Controls.Add(this.lblTitle);
            this.Name = "StatisticForm";
            this.Text = "StatisticForm";
            this.Load += new System.EventHandler(this.StatisticForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalScore;
        private System.Windows.Forms.Label lblCorrect;
        private System.Windows.Forms.Label lblWrong;
        private System.Windows.Forms.Label lblSuccesRate;
        private System.Windows.Forms.Button btnBackToMenu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics;
    }
}