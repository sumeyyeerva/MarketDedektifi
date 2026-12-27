namespace AkilliSepet
{
    partial class GameForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlStandards = new System.Windows.Forms.Panel();
            this.lblRules = new System.Windows.Forms.Label();
            this.lblStandardsInfo = new System.Windows.Forms.Label();
            this.lblStandardsTitle = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.pnlProducts = new System.Windows.Forms.Panel();
            this.lblBildirim = new System.Windows.Forms.Label();
            this.pnlProductCards = new System.Windows.Forms.Panel();
            this.lblProductsTitle = new System.Windows.Forms.Label();
            this.pnlCorrectBasket = new System.Windows.Forms.Panel();
            this.lblCorrectBasket = new System.Windows.Forms.Label();
            this.picCorrectBasket = new System.Windows.Forms.PictureBox();
            this.pnlOutlierBasket = new System.Windows.Forms.Panel();
            this.lblOutlierBasket = new System.Windows.Forms.Label();
            this.picOutlierBasket = new System.Windows.Forms.PictureBox();
            this.lblCorrectCount = new System.Windows.Forms.Label();
            this.lblWrongCount = new System.Windows.Forms.Label();
            this.lblSuccessRate = new System.Windows.Forms.Label();
            this.timerGame = new System.Windows.Forms.Timer(this.components);
            this.timerBildirim = new System.Windows.Forms.Timer(this.components);
            this.pnlStandards.SuspendLayout();
            this.pnlProducts.SuspendLayout();
            this.pnlCorrectBasket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrectBasket)).BeginInit();
            this.pnlOutlierBasket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOutlierBasket)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlStandards
            // 
            this.pnlStandards.BackColor = System.Drawing.Color.White;
            this.pnlStandards.Controls.Add(this.lblRules);
            this.pnlStandards.Controls.Add(this.lblStandardsInfo);
            this.pnlStandards.Controls.Add(this.lblStandardsTitle);
            this.pnlStandards.Location = new System.Drawing.Point(27, 112);
            this.pnlStandards.Margin = new System.Windows.Forms.Padding(4);
            this.pnlStandards.Name = "pnlStandards";
            this.pnlStandards.Size = new System.Drawing.Size(347, 770);
            this.pnlStandards.TabIndex = 0;
            // 
            // lblRules
            // 
            this.lblRules.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRules.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblRules.Location = new System.Drawing.Point(13, 168);
            this.lblRules.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRules.Name = "lblRules";
            this.lblRules.Size = new System.Drawing.Size(320, 560);
            this.lblRules.TabIndex = 2;
            this.lblRules.Text = "Kurallar burada gösterilecek.";
            this.lblRules.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblStandardsInfo
            // 
            this.lblStandardsInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStandardsInfo.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblStandardsInfo.Location = new System.Drawing.Point(13, 112);
            this.lblStandardsInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStandardsInfo.Name = "lblStandardsInfo";
            this.lblStandardsInfo.Size = new System.Drawing.Size(320, 42);
            this.lblStandardsInfo.TabIndex = 1;
            this.lblStandardsInfo.Text = "OYUN KURALLARI";
            // 
            // lblStandardsTitle
            // 
            this.lblStandardsTitle.AutoSize = true;
            this.lblStandardsTitle.Location = new System.Drawing.Point(4, 18);
            this.lblStandardsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStandardsTitle.Name = "lblStandardsTitle";
            this.lblStandardsTitle.Size = new System.Drawing.Size(311, 28);
            this.lblStandardsTitle.TabIndex = 0;
            this.lblStandardsTitle.Text = "FİYAT VE ÜRÜN STANDARTLARI";
            this.lblStandardsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLevel.Location = new System.Drawing.Point(150, 15);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(160, 35);
            this.lblLevel.TabIndex = 1;
            this.lblLevel.Text = "SEVİYE: 1";
            // 
            // lblTime
            // 
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTime.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTime.Location = new System.Drawing.Point(350, 15);
            this.lblTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(160, 35);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "\tSÜRE: 120";
            // 
            // lblScore
            // 
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblScore.Location = new System.Drawing.Point(550, 15);
            this.lblScore.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(160, 35);
            this.lblScore.TabIndex = 3;
            this.lblScore.Text = "PUAN: 0";
            // 
            // pnlProducts
            // 
            this.pnlProducts.BackColor = System.Drawing.Color.White;
            this.pnlProducts.Controls.Add(this.lblBildirim);
            this.pnlProducts.Controls.Add(this.pnlProductCards);
            this.pnlProducts.Controls.Add(this.lblProductsTitle);
            this.pnlProducts.Location = new System.Drawing.Point(413, 112);
            this.pnlProducts.Margin = new System.Windows.Forms.Padding(4);
            this.pnlProducts.Name = "pnlProducts";
            this.pnlProducts.Size = new System.Drawing.Size(1013, 560);
            this.pnlProducts.TabIndex = 4;
            // 
            // lblBildirim
            // 
            this.lblBildirim.Location = new System.Drawing.Point(300, 500);
            this.lblBildirim.Name = "lblBildirim";
            this.lblBildirim.Size = new System.Drawing.Size(400, 28);
            this.lblBildirim.TabIndex = 2;
            this.lblBildirim.Visible = false;
            // 
            // pnlProductCards
            // 
            this.pnlProductCards.AutoScroll = true;
            this.pnlProductCards.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlProductCards.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductCards.Location = new System.Drawing.Point(27, 60);
            this.pnlProductCards.Margin = new System.Windows.Forms.Padding(4);
            this.pnlProductCards.Name = "pnlProductCards";
            this.pnlProductCards.Size = new System.Drawing.Size(960, 420);
            this.pnlProductCards.TabIndex = 1;
            // 
            // lblProductsTitle
            // 
            this.lblProductsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblProductsTitle.Location = new System.Drawing.Point(13, 14);
            this.lblProductsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductsTitle.Name = "lblProductsTitle";
            this.lblProductsTitle.Size = new System.Drawing.Size(987, 49);
            this.lblProductsTitle.TabIndex = 0;
            this.lblProductsTitle.Text = "ÜRÜNLERİ İNCELE VE SINIFLANDIR";
            this.lblProductsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblProductsTitle.Click += new System.EventHandler(this.lblProductsTitle_Click);
            // 
            // pnlCorrectBasket
            // 
            this.pnlCorrectBasket.AllowDrop = true;
            this.pnlCorrectBasket.AutoSize = true;
            this.pnlCorrectBasket.BackColor = System.Drawing.Color.Transparent;
            this.pnlCorrectBasket.Controls.Add(this.lblCorrectBasket);
            this.pnlCorrectBasket.Controls.Add(this.picCorrectBasket);
            this.pnlCorrectBasket.Location = new System.Drawing.Point(500, 610);
            this.pnlCorrectBasket.Margin = new System.Windows.Forms.Padding(4);
            this.pnlCorrectBasket.Name = "pnlCorrectBasket";
            this.pnlCorrectBasket.Size = new System.Drawing.Size(209, 250);
            this.pnlCorrectBasket.TabIndex = 5;
            this.pnlCorrectBasket.DragDrop += new System.Windows.Forms.DragEventHandler(this.pnlCorrectBasket_DragDrop);
            this.pnlCorrectBasket.DragEnter += new System.Windows.Forms.DragEventHandler(this.pnlCorrectBasket_DragEnter);
            // 
            // lblCorrectBasket
            // 
            this.lblCorrectBasket.AutoSize = true;
            this.lblCorrectBasket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCorrectBasket.Location = new System.Drawing.Point(0, 0);
            this.lblCorrectBasket.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorrectBasket.Name = "lblCorrectBasket";
            this.lblCorrectBasket.Size = new System.Drawing.Size(209, 28);
            this.lblCorrectBasket.TabIndex = 0;
            this.lblCorrectBasket.Text = "DOĞRU FİYAT SEPETİ";
            this.lblCorrectBasket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picCorrectBasket
            // 
            this.picCorrectBasket.Image = global::AkilliSepet.Properties.Resources.yeşilsepet;
            this.picCorrectBasket.Location = new System.Drawing.Point(16, 31);
            this.picCorrectBasket.Name = "picCorrectBasket";
            this.picCorrectBasket.Size = new System.Drawing.Size(178, 200);
            this.picCorrectBasket.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCorrectBasket.TabIndex = 1;
            this.picCorrectBasket.TabStop = false;
            // 
            // pnlOutlierBasket
            // 
            this.pnlOutlierBasket.AllowDrop = true;
            this.pnlOutlierBasket.BackColor = System.Drawing.Color.Transparent;
            this.pnlOutlierBasket.Controls.Add(this.lblOutlierBasket);
            this.pnlOutlierBasket.Controls.Add(this.picOutlierBasket);
            this.pnlOutlierBasket.Location = new System.Drawing.Point(980, 610);
            this.pnlOutlierBasket.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOutlierBasket.Name = "pnlOutlierBasket";
            this.pnlOutlierBasket.Size = new System.Drawing.Size(200, 250);
            this.pnlOutlierBasket.TabIndex = 6;
            this.pnlOutlierBasket.DragDrop += new System.Windows.Forms.DragEventHandler(this.pnlOutlierBasket_DragDrop);
            this.pnlOutlierBasket.DragEnter += new System.Windows.Forms.DragEventHandler(this.pnlOutlierBasket_DragEnter);
            // 
            // lblOutlierBasket
            // 
            this.lblOutlierBasket.AutoSize = true;
            this.lblOutlierBasket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOutlierBasket.Location = new System.Drawing.Point(0, 0);
            this.lblOutlierBasket.Name = "lblOutlierBasket";
            this.lblOutlierBasket.Size = new System.Drawing.Size(200, 28);
            this.lblOutlierBasket.TabIndex = 0;
            this.lblOutlierBasket.Text = "AYKIRI FİYAT SEPETİ";
            this.lblOutlierBasket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picOutlierBasket
            // 
            this.picOutlierBasket.Image = global::AkilliSepet.Properties.Resources.kırmızısepet;
            this.picOutlierBasket.Location = new System.Drawing.Point(0, 30);
            this.picOutlierBasket.Name = "picOutlierBasket";
            this.picOutlierBasket.Size = new System.Drawing.Size(200, 200);
            this.picOutlierBasket.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOutlierBasket.TabIndex = 1;
            this.picOutlierBasket.TabStop = false;
            // 
            // lblCorrectCount
            // 
            this.lblCorrectCount.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.lblCorrectCount.Location = new System.Drawing.Point(750, 15);
            this.lblCorrectCount.Name = "lblCorrectCount";
            this.lblCorrectCount.Size = new System.Drawing.Size(160, 35);
            this.lblCorrectCount.TabIndex = 7;
            this.lblCorrectCount.Text = "Doğru: 0";
            // 
            // lblWrongCount
            // 
            this.lblWrongCount.ForeColor = System.Drawing.Color.Maroon;
            this.lblWrongCount.Location = new System.Drawing.Point(950, 15);
            this.lblWrongCount.Name = "lblWrongCount";
            this.lblWrongCount.Size = new System.Drawing.Size(160, 35);
            this.lblWrongCount.TabIndex = 8;
            this.lblWrongCount.Text = "Yanlış: 0";
            // 
            // lblSuccessRate
            // 
            this.lblSuccessRate.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblSuccessRate.Location = new System.Drawing.Point(1100, 15);
            this.lblSuccessRate.Name = "lblSuccessRate";
            this.lblSuccessRate.Size = new System.Drawing.Size(160, 35);
            this.lblSuccessRate.TabIndex = 9;
            this.lblSuccessRate.Text = "Başarı: %0";
            // 
            // timerGame
            // 
            this.timerGame.Interval = 1000;
            this.timerGame.Tick += new System.EventHandler(this.timerGame_Tick);
            // 
            // timerBildirim
            // 
            this.timerBildirim.Interval = 2000;
            this.timerBildirim.Tick += new System.EventHandler(this.timerBildirim_Tick);
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1437, 902);
            this.Controls.Add(this.lblSuccessRate);
            this.Controls.Add(this.lblWrongCount);
            this.Controls.Add(this.lblCorrectCount);
            this.Controls.Add(this.pnlOutlierBasket);
            this.Controls.Add(this.pnlCorrectBasket);
            this.Controls.Add(this.pnlProducts);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.pnlStandards);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlStandards.ResumeLayout(false);
            this.pnlStandards.PerformLayout();
            this.pnlProducts.ResumeLayout(false);
            this.pnlCorrectBasket.ResumeLayout(false);
            this.pnlCorrectBasket.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCorrectBasket)).EndInit();
            this.pnlOutlierBasket.ResumeLayout(false);
            this.pnlOutlierBasket.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOutlierBasket)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlStandards;
        private System.Windows.Forms.Label lblStandardsTitle;
        private System.Windows.Forms.Label lblRules;
        private System.Windows.Forms.Label lblStandardsInfo;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Panel pnlProducts;
        private System.Windows.Forms.Label lblProductsTitle;
        private System.Windows.Forms.Panel pnlProductCards;
        private System.Windows.Forms.Panel pnlCorrectBasket;
        private System.Windows.Forms.Label lblCorrectBasket;
        private System.Windows.Forms.Panel pnlOutlierBasket;
        private System.Windows.Forms.Label lblOutlierBasket;
        private System.Windows.Forms.Label lblCorrectCount;
        private System.Windows.Forms.Label lblWrongCount;
        private System.Windows.Forms.Label lblSuccessRate;
        private System.Windows.Forms.Timer timerGame;
        private System.Windows.Forms.Label lblBildirim;
        private System.Windows.Forms.Timer timerBildirim;
        private System.Windows.Forms.PictureBox picCorrectBasket;
        private System.Windows.Forms.PictureBox picOutlierBasket;
    }
}