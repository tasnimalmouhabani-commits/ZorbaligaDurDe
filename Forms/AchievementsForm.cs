using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using ZorbaligaDurDe.Services;

namespace ZorbaligaDurDe.Forms
{
    public class AchievementsForm : Form
    {
        private readonly int userId;
        private readonly string username;

        private Label lblProgress;
        private ProgressBar progressBar;

        private readonly Color navy =
            Color.FromArgb(35, 59, 89);

        private readonly Color purple =
            Color.FromArgb(128, 86, 165);

        private readonly Color background =
            Color.FromArgb(221, 242, 252);

        private readonly Dictionary<string, string> badges =
            new Dictionary<string, string>();

        public AchievementsForm(int userId, string username)
        {
            this.userId = userId;
            this.username = username;

            LoadAchievements();
            BuildInterface();
        }

        // Veritabanından rozetleri getir
        private void LoadAchievements()
        {
            DataTable table =
                GameService.GetAchievements(userId);

            foreach (DataRow row in table.Rows)
            {
                string badgeName =
                    row["BadgeName"].ToString();

                string earnedAt =
                    row["EarnedAt"].ToString();

                badges[badgeName] = earnedAt;
            }
        }

        // Form tasarımı
        private void BuildInterface()
        {
            Text = "Zorbalığa Dur De! - Başarılarım";

            ClientSize = new Size(1000, 650);

            StartPosition =
                FormStartPosition.CenterScreen;

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor = background;

            Font = new Font("Segoe UI", 11);

            // Başlık
            Label lblTitle = new Label();

            lblTitle.Text = "BAŞARILARIM";
            lblTitle.Font =
                new Font("Segoe UI", 30, FontStyle.Bold);

            lblTitle.ForeColor = navy;
            lblTitle.Location = new Point(0, 20);
            lblTitle.Size = new Size(1000, 60);

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(lblTitle);

            // Kullanıcı mesajı
            Label lblWelcome = new Label();

            lblWelcome.Text =
                username + ", iyilik yolculuğundaki başarıların!";

            lblWelcome.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblWelcome.ForeColor = purple;
            lblWelcome.Location = new Point(0, 85);
            lblWelcome.Size = new Size(1000, 45);

            lblWelcome.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(lblWelcome);

            // Birinci rozet
            CreateBadgeCard(
                "İyilik Kahramanı",
                "Birinci seviyeyi başarıyla tamamla.",
                "\U0001F3C5",
                Color.FromArgb(255, 242, 208),
                35,
                155
            );

            // İkinci rozet
            CreateBadgeCard(
                "Zorbalıkla Mücadele Kahramanı",
                "İkinci seviyeyi başarıyla tamamla.",
                "\U0001F6E1",
                Color.FromArgb(168, 229, 209),
                350,
                155
            );

            // Üçüncü rozet
            CreateBadgeCard(
                "Mükemmel Oyuncu",
                "Oyunu 150 puanla tamamla.",
                "\U0001F3C6",
                Color.FromArgb(229, 215, 243),
                665,
                155
            );

            // Kazanılan rozet sayısı
            int earnedCount = 0;

            if (badges.ContainsKey("İyilik Kahramanı"))
                earnedCount++;

            if (badges.ContainsKey(
                "Zorbalıkla Mücadele Kahramanı"))
                earnedCount++;

            if (badges.ContainsKey("Mükemmel Oyuncu"))
                earnedCount++;

            lblProgress = new Label();

            lblProgress.Text =
                "Kazanılan Rozetler: " +
                earnedCount + " / 3";

            lblProgress.Font =
                new Font("Segoe UI", 15, FontStyle.Bold);

            lblProgress.ForeColor = navy;

            lblProgress.Location = new Point(35, 470);
            lblProgress.Size = new Size(930, 40);

            lblProgress.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(lblProgress);

            // Başarı ilerleme çubuğu
            progressBar = new ProgressBar();

            progressBar.Location = new Point(100, 520);
            progressBar.Size = new Size(800, 22);

            progressBar.Minimum = 0;
            progressBar.Maximum = 3;
            progressBar.Value = earnedCount;

            Controls.Add(progressBar);

            // Ana menüye dön butonu
            Button btnBack = new Button();

            btnBack.Text = "Ana Menüye Dön";

            btnBack.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            btnBack.ForeColor = navy;

            btnBack.BackColor =
                Color.FromArgb(243, 197, 197);

            btnBack.Location = new Point(350, 575);
            btnBack.Size = new Size(300, 50);

            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;

            btnBack.Cursor = Cursors.Hand;

            btnBack.Click += BtnBack_Click;

            Controls.Add(btnBack);
        }

        // Rozet kartı oluşturma
        private void CreateBadgeCard(
            string badgeName,
            string description,
            string symbol,
            Color cardColor,
            int x,
            int y)
        {
            bool earned =
                badges.ContainsKey(badgeName);

            Panel panel = new Panel();

            panel.Location = new Point(x, y);
            panel.Size = new Size(300, 300);

            panel.BackColor = earned
                ? cardColor
                : Color.FromArgb(225, 225, 225);

            // Rozet simgesi
            Label lblIcon = new Label();

            lblIcon.Text = earned
                ? symbol
                : "\U0001F512";

            lblIcon.Font =
                new Font("Segoe UI Emoji", 52);

            lblIcon.Location = new Point(0, 10);
            lblIcon.Size = new Size(300, 100);

            lblIcon.ForeColor = earned
                ? Color.DarkGoldenrod
                : Color.Gray;

            lblIcon.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(lblIcon);

            // Rozet adı
            Label lblName = new Label();

            lblName.Text = badgeName;

            lblName.Font =
                new Font("Segoe UI", 15, FontStyle.Bold);

            lblName.ForeColor = navy;
            lblName.Location = new Point(10, 115);
            lblName.Size = new Size(280, 65);

            lblName.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(lblName);

            // Rozet açıklaması
            Label lblDescription = new Label();

            lblDescription.Text = description;

            lblDescription.Font =
                new Font("Segoe UI", 11);

            lblDescription.ForeColor = navy;

            lblDescription.Location =
                new Point(15, 185);

            lblDescription.Size =
                new Size(270, 50);

            lblDescription.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(lblDescription);

            // Kazanılma durumu
            Label lblStatus = new Label();

            lblStatus.Text = earned
                ? "KAZANILDI"
                : "HENÜZ KİLİTLİ";

            lblStatus.Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            lblStatus.ForeColor = earned
                ? Color.SeaGreen
                : Color.DimGray;

            lblStatus.Location = new Point(0, 235);
            lblStatus.Size = new Size(300, 30);

            lblStatus.TextAlign =
                ContentAlignment.MiddleCenter;

            panel.Controls.Add(lblStatus);

            // Rozetin kazanılma tarihi
            if (earned)
            {
                Label lblDate = new Label();

                DateTime date;

                if (DateTime.TryParse(
                    badges[badgeName], out date))
                {
                    lblDate.Text =
                        date.ToString("dd.MM.yyyy");
                }
                else
                {
                    lblDate.Text = badges[badgeName];
                }

                lblDate.Font =
                    new Font("Segoe UI", 10);

                lblDate.ForeColor = navy;

                lblDate.Location =
                    new Point(0, 265);

                lblDate.Size =
                    new Size(300, 25);

                lblDate.TextAlign =
                    ContentAlignment.MiddleCenter;

                panel.Controls.Add(lblDate);
            }

            Controls.Add(panel);
        }

        // Ana menüye dön
        private void BtnBack_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}