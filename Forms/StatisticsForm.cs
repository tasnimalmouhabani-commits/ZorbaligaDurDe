using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ZorbaligaDurDe.Services;

namespace ZorbaligaDurDe.Forms
{
    public class StatisticsForm : Form
    {
        private readonly int userId;
        private readonly string username;

        private DataTable results;
        private DataGridView gridResults;

        private Chart chartScores;
        private Chart chartAnswers;

        private Label lblGames;
        private Label lblBestScore;
        private Label lblCorrect;
        private Label lblWrong;

        private readonly Color backgroundColor =
            Color.FromArgb(220, 242, 252);

        private readonly Color darkBlue =
            Color.FromArgb(35, 57, 85);

        private readonly Color mint =
            Color.FromArgb(166, 226, 207);

        private readonly Color yellow =
            Color.FromArgb(255, 240, 195);

        private readonly Color purple =
            Color.FromArgb(225, 211, 242);

        private readonly Color pink =
            Color.FromArgb(245, 195, 195);

        public StatisticsForm(int userId, string username)
        {
            this.userId = userId;
            this.username = username;

            InitializeScreen();
            LoadStatistics();
        }

        private void InitializeScreen()
        {
            Text = "Zorbalığa Dur De! - İstatistiklerim";
            StartPosition = FormStartPosition.CenterScreen;

            ClientSize = new Size(1180, 780);
            MinimumSize = new Size(900, 600);

            WindowState = FormWindowState.Maximized;

            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 11);

            // Ana ekran düzeni
            TableLayoutPanel mainLayout =
                new TableLayoutPanel();

            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Padding = new Padding(20);
            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 5;

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 65));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 35));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60));

            Controls.Add(mainLayout);

            // Başlık alanı
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;

            Label title = new Label();

            title.Text = "İSTATİSTİKLERİM";
            title.Font = new Font(
                "Segoe UI", 28, FontStyle.Bold);

            title.ForeColor = darkBlue;
            title.Dock = DockStyle.Top;
            title.Height = 48;
            title.TextAlign =
                ContentAlignment.MiddleCenter;

            Label subtitle = new Label();

            subtitle.Text =
                username +
                ", iyilik yolculuğundaki gelişimin!";

            subtitle.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            subtitle.ForeColor =
                Color.FromArgb(130, 85, 170);

            subtitle.Dock = DockStyle.Fill;

            subtitle.TextAlign =
                ContentAlignment.MiddleCenter;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);

            mainLayout.Controls.Add(header, 0, 0);

            // Özet kartları
            TableLayoutPanel cards =
                new TableLayoutPanel();

            cards.Dock = DockStyle.Fill;
            cards.ColumnCount = 4;
            cards.RowCount = 1;

            cards.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            for (int i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 25));
            }

            cards.Controls.Add(
                CreateCard(
                    "Oynanan Seviye",
                    yellow,
                    out lblGames), 0, 0);

            cards.Controls.Add(
                CreateCard(
                    "En Yüksek Seviye Puanı",
                    purple,
                    out lblBestScore), 1, 0);

            cards.Controls.Add(
                CreateCard(
                    "Doğru Cevap",
                    mint,
                    out lblCorrect), 2, 0);

            cards.Controls.Add(
                CreateCard(
                    "Yanlış Cevap",
                    pink,
                    out lblWrong), 3, 0);

            mainLayout.Controls.Add(cards, 0, 1);

            // Grafik alanı
            TableLayoutPanel chartLayout =
                new TableLayoutPanel();

            chartLayout.Dock = DockStyle.Fill;
            chartLayout.ColumnCount = 2;
            chartLayout.RowCount = 1;

            chartLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            chartLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 55));

            chartLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 45));

            chartScores = CreateScoreChart();
            chartAnswers = CreateAnswerChart();

            chartLayout.Controls.Add(
                chartScores, 0, 0);

            chartLayout.Controls.Add(
                chartAnswers, 1, 0);

            mainLayout.Controls.Add(
                chartLayout, 0, 2);

            // Oyun geçmişi
            Panel historyPanel = new Panel();

            historyPanel.Dock = DockStyle.Fill;
            historyPanel.Padding = new Padding(5);

            Label historyTitle = new Label();

            historyTitle.Text = "OYUN GEÇMİŞİ";

            historyTitle.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            historyTitle.ForeColor = darkBlue;
            historyTitle.Dock = DockStyle.Top;
            historyTitle.Height = 30;

            gridResults = new DataGridView();

            gridResults.Dock = DockStyle.Fill;
            gridResults.BackgroundColor = Color.White;
            gridResults.BorderStyle = BorderStyle.None;

            gridResults.ReadOnly = true;
            gridResults.AllowUserToAddRows = false;
            gridResults.AllowUserToDeleteRows = false;
            gridResults.RowHeadersVisible = false;

            gridResults.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            gridResults.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            gridResults.EnableHeadersVisualStyles =
                false;

            gridResults.ColumnHeadersDefaultCellStyle
                .BackColor = darkBlue;

            gridResults.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            gridResults.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold);

            gridResults.ColumnHeadersHeight = 35;
            gridResults.RowTemplate.Height = 28;

            gridResults.AlternatingRowsDefaultCellStyle
                .BackColor =
                    Color.FromArgb(235, 248, 252);

            gridResults.DefaultCellStyle
                .SelectionBackColor = mint;

            gridResults.DefaultCellStyle
                .SelectionForeColor = darkBlue;

            historyPanel.Controls.Add(gridResults);
            historyPanel.Controls.Add(historyTitle);

            mainLayout.Controls.Add(
                historyPanel, 0, 3);

            // Alt butonlar
            TableLayoutPanel buttonLayout =
                new TableLayoutPanel();

            buttonLayout.Dock = DockStyle.Fill;
            buttonLayout.ColumnCount = 3;
            buttonLayout.RowCount = 1;

            buttonLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            buttonLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33));

            buttonLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 34));

            buttonLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33));

            Button btnBack = CreateButton(
                "Ana Menüye Dön", pink);

            Button btnRefresh = CreateButton(
                "Yenile", yellow);

            Button btnExport = CreateButton(
                "CSV Dosyasına Kaydet", mint);

            btnBack.Click +=
                (sender, e) => Close();

            btnRefresh.Click +=
                (sender, e) => LoadStatistics();

            btnExport.Click += BtnExport_Click;

            buttonLayout.Controls.Add(
                btnBack, 0, 0);

            buttonLayout.Controls.Add(
                btnRefresh, 1, 0);

            buttonLayout.Controls.Add(
                btnExport, 2, 0);

            mainLayout.Controls.Add(
                buttonLayout, 0, 4);
        }

        // İstatistik kartı oluşturma
        private Panel CreateCard(
            string caption,
            Color color,
            out Label valueLabel)
        {
            Panel panel = new Panel();

            panel.Dock = DockStyle.Fill;
            panel.BackColor = color;
            panel.Margin = new Padding(6);

            Label captionLabel = new Label();

            captionLabel.Text = caption;

            captionLabel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            captionLabel.ForeColor = darkBlue;
            captionLabel.Dock = DockStyle.Top;
            captionLabel.Height = 35;

            captionLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            valueLabel = new Label();

            valueLabel.Text = "0";

            valueLabel.Font = new Font(
                "Segoe UI", 24, FontStyle.Bold);

            valueLabel.ForeColor = darkBlue;
            valueLabel.Dock = DockStyle.Fill;

            valueLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(valueLabel);
            panel.Controls.Add(captionLabel);

            return panel;
        }

        // Buton oluşturma
        private Button CreateButton(
            string text, Color color)
        {
            Button button = new Button();

            button.Text = text;
            button.BackColor = color;
            button.ForeColor = darkBlue;

            button.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(6, 5, 6, 5);

            button.Cursor = Cursors.Hand;

            return button;
        }

        // Seviye puan grafiği
        private Chart CreateScoreChart()
        {
            Chart chart = new Chart();

            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.White;
            chart.Margin = new Padding(6);

            chart.AntiAliasing =
                AntiAliasingStyles.All;

            ChartArea area =
                new ChartArea("ScoreArea");

            area.BackColor = Color.White;

            // Grafik konumu ve boyutu
            area.Position =
                new ElementPosition(3, 15, 94, 80);

            area.InnerPlotPosition =
                new ElementPosition(13, 5, 83, 72);

            area.AxisX.Title = "Seviyeler";
            area.AxisY.Title = "Puan";

            area.AxisX.TitleFont =
                new Font("Segoe UI", 10);

            area.AxisY.TitleFont =
                new Font("Segoe UI", 10);

            area.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 10);

            area.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 10);

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = 110;
            area.AxisY.Interval = 20;

            area.AxisX.Interval = 1;
            area.AxisX.IsMarginVisible = true;

            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.MajorGrid.LineColor =
                Color.Gainsboro;

            chart.ChartAreas.Add(area);

            Title title = new Title(
                "Seviyelere Göre En Yüksek Puan");

            title.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            title.ForeColor = darkBlue;

            chart.Titles.Add(title);

            Series series = new Series("Puan");

            series.ChartArea = "ScoreArea";

            series.ChartType =
                SeriesChartType.Column;

            series.IsValueShownAsLabel = true;

            series.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            series["PointWidth"] = "0.55";

            chart.Series.Add(series);

            return chart;
        }

        // Doğru ve yanlış cevap grafiği
        private Chart CreateAnswerChart()
        {
            Chart chart = new Chart();

            chart.Dock = DockStyle.Fill;
            chart.BackColor = Color.White;
            chart.Margin = new Padding(6);

            chart.AntiAliasing =
                AntiAliasingStyles.All;

            ChartArea area =
                new ChartArea("AnswerArea");

            area.BackColor = Color.White;

            // Dairesel grafiğin tamamını göster
            area.Position =
                new ElementPosition(5, 16, 90, 65);

            area.InnerPlotPosition.Auto = true;

            chart.ChartAreas.Add(area);

            Title title = new Title(
                "Cevap Başarı Oranı");

            title.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            title.ForeColor = darkBlue;

            chart.Titles.Add(title);

            // Grafik açıklamaları
            Legend legend = new Legend("AnswerLegend");

            legend.Docking = Docking.Bottom;

            legend.Alignment =
                StringAlignment.Center;

            legend.LegendStyle =
                LegendStyle.Row;

            legend.Font =
                new Font("Segoe UI", 10);

            legend.Position =
                new ElementPosition(5, 83, 90, 15);

            chart.Legends.Add(legend);

            Series series = new Series("Cevaplar");

            series.ChartArea = "AnswerArea";
            series.Legend = "AnswerLegend";

            series.ChartType =
                SeriesChartType.Doughnut;

            series.IsValueShownAsLabel = true;

            series.Label = "#PERCENT{P0}";

            series.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            series["DoughnutRadius"] = "60";
            series["PieLabelStyle"] = "Inside";

            chart.Series.Add(series);

            return chart;
        }

        // Veritabanından istatistikleri yükleme
        private void LoadStatistics()
        {
            try
            {
                results =
                    GameService.GetGameResults(userId);

                int gameCount = results.Rows.Count;

                int bestScore = 0;
                int correct = 0;
                int totalTasks = 0;

                int levelOneBest = 0;
                int levelTwoBest = 0;

                foreach (DataRow row in results.Rows)
                {
                    int level =
                        Convert.ToInt32(row["Level"]);

                    int score =
                        Convert.ToInt32(row["Score"]);

                    correct += Convert.ToInt32(
                        row["CorrectAnswers"]);

                    totalTasks += Convert.ToInt32(
                        row["TotalTasks"]);

                    if (score > bestScore)
                        bestScore = score;

                    if (level == 1 &&
                        score > levelOneBest)
                    {
                        levelOneBest = score;
                    }

                    if (level == 2 &&
                        score > levelTwoBest)
                    {
                        levelTwoBest = score;
                    }
                }

                int wrong = totalTasks - correct;

                lblGames.Text = gameCount.ToString();

                lblBestScore.Text =
                    bestScore.ToString();

                lblCorrect.Text = correct.ToString();

                lblWrong.Text = wrong.ToString();

                // Puan grafiğini güncelle
                Series scoreSeries =
                    chartScores.Series["Puan"];

                scoreSeries.Points.Clear();

                int point1 =
                    scoreSeries.Points.AddXY(
                        "Seviye 1", levelOneBest);

                scoreSeries.Points[point1].Color =
                    Color.FromArgb(245, 190, 65);

                int point2 =
                    scoreSeries.Points.AddXY(
                        "Seviye 2", levelTwoBest);

                scoreSeries.Points[point2].Color =
                    Color.FromArgb(75, 190, 155);

                // Başarı grafiğini güncelle
                Series answerSeries =
                    chartAnswers.Series["Cevaplar"];

                answerSeries.Points.Clear();

                if (totalTasks > 0)
                {
                    int correctPoint =
                        answerSeries.Points.AddXY(
                            "Doğru", correct);

                    answerSeries.Points[correctPoint]
                        .Color =
                            Color.FromArgb(75, 190, 155);

                    answerSeries.Points[correctPoint]
                        .LegendText = "Doğru Cevap";

                    if (correct == 0)
                    {
                        answerSeries.Points[correctPoint]
                            .Label = " ";
                    }

                    int wrongPoint =
                        answerSeries.Points.AddXY(
                            "Yanlış", wrong);

                    answerSeries.Points[wrongPoint]
                        .Color =
                            Color.FromArgb(230, 120, 130);

                    answerSeries.Points[wrongPoint]
                        .LegendText = "Yanlış Cevap";

                    if (wrong == 0)
                    {
                        answerSeries.Points[wrongPoint]
                            .Label = " ";
                    }
                }
                else
                {
                    int emptyPoint =
                        answerSeries.Points.AddXY(
                            "Henüz veri yok", 1);

                    answerSeries.Points[emptyPoint]
                        .Color = Color.LightGray;

                    answerSeries.Points[emptyPoint]
                        .Label = "Veri yok";

                    answerSeries.Points[emptyPoint]
                        .LegendText = "Henüz veri yok";
                }

                // Oyun geçmişini göster
                gridResults.DataSource = results;

                gridResults.Columns["Level"].HeaderText =
                    "Seviye";

                gridResults.Columns["Score"].HeaderText =
                    "Puan";

                gridResults.Columns["CorrectAnswers"]
                    .HeaderText = "Doğru Cevap";

                gridResults.Columns["TotalTasks"]
                    .HeaderText = "Toplam Görev";

                gridResults.Columns["Duration"]
                    .HeaderText = "Süre (sn)";

                gridResults.Columns["PlayedAt"]
                    .HeaderText = "Oynama Tarihi";

                chartScores.Invalidate();
                chartAnswers.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İstatistikler yüklenemedi.\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CSV değerlerini güvenli biçimlendirme
        private string EscapeCsv(string value)
        {
            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        // Sonuçları CSV dosyasına kaydetme
        private void BtnExport_Click(
            object sender, EventArgs e)
        {
            if (results == null ||
                results.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek oyun sonucu bulunamadı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (SaveFileDialog dialog =
                new SaveFileDialog())
            {
                dialog.Title =
                    "Oyun Sonuçlarını Kaydet";

                dialog.Filter =
                    "CSV Dosyası (*.csv)|*.csv";

                dialog.DefaultExt = "csv";
                dialog.AddExtension = true;

                dialog.FileName =
                    "Oyun_Istatistikleri_" +
                    DateTime.Now.ToString("yyyyMMdd") +
                    ".csv";

                if (dialog.ShowDialog() !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    StringBuilder csv =
                        new StringBuilder();

                    csv.AppendLine(
                        "Seviye;Puan;Doğru Cevap;" +
                        "Toplam Görev;Süre (sn);" +
                        "Oynama Tarihi");

                    foreach (DataRow row in results.Rows)
                    {
                        csv.AppendLine(
                            EscapeCsv(
                                row["Level"].ToString())
                            + ";" +

                            EscapeCsv(
                                row["Score"].ToString())
                            + ";" +

                            EscapeCsv(
                                row["CorrectAnswers"]
                                    .ToString())
                            + ";" +

                            EscapeCsv(
                                row["TotalTasks"]
                                    .ToString())
                            + ";" +

                            EscapeCsv(
                                row["Duration"].ToString())
                            + ";" +

                            EscapeCsv(
                                row["PlayedAt"].ToString()));
                    }

                    File.WriteAllText(
                        dialog.FileName,
                        csv.ToString(),
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        "Oyun sonuçların başarıyla " +
                        "kaydedildi!\n\n" +
                        dialog.FileName,
                        "Dosya Kaydedildi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Dosya kaydedilemedi.\n" +
                        ex.Message,
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}