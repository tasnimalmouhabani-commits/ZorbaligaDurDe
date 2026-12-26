using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ZorbaligaDurDe.Forms
{
    public class MainMenuForm : Form
    {
        private int userId;
        private string username;

        private PictureBox pictureElin;

        public MainMenuForm() : this(0, "Oyuncu")
        {
        }

        public MainMenuForm(int userId, string username)
        {
            this.userId = userId;
            this.username = username;

            CreateDesign();
        }

        private void CreateDesign()
        {
            Text = "Zorbalığa Dur De! - Ana Menü";

            ClientSize = new Size(1000, 650);

            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.FromArgb(221, 242, 252);

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            Font = new Font("Segoe UI", 11);

            Color darkBlue = Color.FromArgb(52, 71, 106);

            // Menü çubuğu
            MenuStrip menuStrip = new MenuStrip();

            ToolStripMenuItem oyunMenu =
                new ToolStripMenuItem("Oyun");

            oyunMenu.DropDownItems.Add(
                "Oyuna Başla", null, BtnPlay_Click);

            oyunMenu.DropDownItems.Add(
                "Seviyeler", null, BtnLevels_Click);

            oyunMenu.DropDownItems.Add(
                "Çıkış Yap", null, BtnExit_Click);

            ToolStripMenuItem profilMenu =
                new ToolStripMenuItem("Profil");

            profilMenu.DropDownItems.Add(
                "Başarılarım", null, BtnAchievements_Click);

            profilMenu.DropDownItems.Add(
                "İstatistiklerim", null, BtnStatistics_Click);

            ToolStripMenuItem yardimMenu =
                new ToolStripMenuItem("Yardım");

            yardimMenu.DropDownItems.Add(
                "Nasıl Oynanır?", null, BtnHelp_Click);

            menuStrip.Items.Add(oyunMenu);
            menuStrip.Items.Add(profilMenu);
            menuStrip.Items.Add(yardimMenu);

            MainMenuStrip = menuStrip;

            Controls.Add(menuStrip);

            // Oyun başlığı
            Label title = new Label();

            title.Text = "ZORBALIĞA DUR DE!";

            title.Font = new Font(
                "Segoe UI", 30, FontStyle.Bold);

            title.ForeColor = darkBlue;

            title.SetBounds(0, 35, 1000, 60);

            title.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(title);

            // Kullanıcı karşılama mesajı
            Label subtitle = new Label();

            subtitle.Text =
                "Hoş geldin, " + username + "!";

            subtitle.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);

            subtitle.ForeColor =
                Color.FromArgb(120, 87, 165);

            subtitle.SetBounds(0, 95, 1000, 40);

            subtitle.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(subtitle);

            // Elin karakter paneli
            Panel characterPanel = new Panel();

            characterPanel.BackColor =
                Color.FromArgb(255, 243, 212);

            characterPanel.SetBounds(
                50, 155, 410, 410);

            Controls.Add(characterPanel);

            // Elin karakter resmi
            pictureElin = new PictureBox();

            pictureElin.SetBounds(
                25, 10, 360, 315);

            pictureElin.SizeMode =
                PictureBoxSizeMode.Zoom;

            string imagePath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "elin.png");

            if (File.Exists(imagePath))
            {
                using (Image image =
                    Image.FromFile(imagePath))
                {
                    pictureElin.Image =
                        new Bitmap(image);
                }
            }

            characterPanel.Controls.Add(pictureElin);

            // Elin konuşma metni
            Label welcome = new Label();

            welcome.Text =
                "Merhaba! Ben Elin.\n" +
                "İyilik maceramız başlıyor!";

            welcome.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            welcome.ForeColor = darkBlue;

            welcome.SetBounds(
                10, 325, 390, 75);

            welcome.TextAlign =
                ContentAlignment.MiddleCenter;

            characterPanel.Controls.Add(welcome);

            // Ana menü paneli
            Panel menuPanel = new Panel();

            menuPanel.BackColor = Color.White;

            menuPanel.SetBounds(
                500, 155, 450, 410);

            Controls.Add(menuPanel);

            // Oyuna Başla
            Button btnPlay = CreateButton(
                "OYUNA BAŞLA",
                Color.FromArgb(168, 230, 207),
                20);

            btnPlay.Click += BtnPlay_Click;

            menuPanel.Controls.Add(btnPlay);

            // Seviyeler
            Button btnLevels = CreateButton(
                "SEVİYELER",
                Color.FromArgb(255, 217, 102),
                85);

            btnLevels.Click += BtnLevels_Click;

            menuPanel.Controls.Add(btnLevels);

            // Başarılarım
            Button btnAchievements = CreateButton(
                "BAŞARILARIM",
                Color.FromArgb(225, 211, 241),
                150);

            btnAchievements.Click +=
                BtnAchievements_Click;

            menuPanel.Controls.Add(btnAchievements);

            // İstatistiklerim
            Button btnStatistics = CreateButton(
                "İSTATİSTİKLERİM",
                Color.FromArgb(185, 219, 247),
                215);

            btnStatistics.Click +=
                BtnStatistics_Click;

            menuPanel.Controls.Add(btnStatistics);

            // Nasıl Oynanır?
            Button btnHelp = CreateButton(
                "NASIL OYNANIR?",
                Color.FromArgb(255, 232, 190),
                280);

            btnHelp.Click += BtnHelp_Click;

            menuPanel.Controls.Add(btnHelp);

            // Çıkış Yap
            Button btnExit = CreateButton(
                "ÇIKIŞ YAP",
                Color.FromArgb(245, 195, 195),
                345);

            btnExit.Click += BtnExit_Click;

            menuPanel.Controls.Add(btnExit);

            // Alt mesaj
            Label footer = new Label();

            footer.Text =
                "Küçük bir iyilik, büyük bir değişim!";

            footer.Font = new Font(
                "Segoe UI", 14, FontStyle.Italic);

            footer.ForeColor = darkBlue;

            footer.SetBounds(
                0, 590, 1000, 40);

            footer.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(footer);
        }

        // Ortak buton tasarımı
        private Button CreateButton(
            string text, Color color, int y)
        {
            Button button = new Button();

            button.Text = text;

            button.SetBounds(35, y, 380, 50);

            button.BackColor = color;

            button.ForeColor =
                Color.FromArgb(52, 71, 106);

            button.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.Cursor = Cursors.Hand;

            return button;
        }

        // Oyuna başla
        private void BtnPlay_Click(
            object sender, EventArgs e)
        {
            using (GameForm gameForm =
                new GameForm(userId, username))
            {
                Hide();

                try
                {
                    gameForm.ShowDialog();
                }
                finally
                {
                    Show();
                }
            }
        }

        // Seviyeler
        private void BtnLevels_Click(
            object sender, EventArgs e)
        {
            MessageBox.Show(
                "OYUN SEVİYELERİ\n\n" +

                "Seviye 1: Okulda İyilik\n" +
                "5 görev - Maksimum 50 puan\n\n" +

                "Seviye 2: Zorbalığa Karşı Birlik\n" +
                "5 görev - Maksimum 100 puan\n\n" +

                "İkinci seviyeyi açmak için " +
                "birinci seviyede en az 40 puan almalısın.",

                "Seviyeler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Başarılar ekranını aç
        private void BtnAchievements_Click(
            object sender, EventArgs e)
        {
            using (AchievementsForm achievementsForm =
                new AchievementsForm(userId, username))
            {
                Hide();

                try
                {
                    achievementsForm.ShowDialog();
                }
                finally
                {
                    Show();
                }
            }
        }

        // İstatistikler ekranını aç
        private void BtnStatistics_Click(
            object sender, EventArgs e)
        {
            using (StatisticsForm statisticsForm =
                new StatisticsForm(userId, username))
            {
                Hide();

                try
                {
                    statisticsForm.ShowDialog();
                }
                finally
                {
                    Show();
                }
            }
        }

        // Oyun kuralları
        private void BtnHelp_Click(
            object sender, EventArgs e)
        {
            MessageBox.Show(
                "OYUN KURALLARI\n\n" +

                "1. Elin ile iyilik macerasına katıl.\n\n" +

                "2. Karşına çıkan durumlarda doğru " +
                "kararlar ver.\n\n" +

                "3. Birinci seviyede doğru cevaplar " +
                "10 puan kazandırır.\n\n" +

                "4. İkinci seviyede doğru cevaplar " +
                "20 puan kazandırır.\n\n" +

                "5. İlk seviyede en az 40 puan alarak " +
                "ikinci seviyeye geç.\n\n" +

                "6. Arkadaşlarına destek ol ve " +
                "zorbalığa karşı dur!",

                "Nasıl Oynanır?",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Hesaptan çıkış
        private void BtnExit_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Hesabından çıkmak istiyor musun?",
                "Çıkış Yap",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        // Resim belleğini temizle
        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (pictureElin != null &&
                pictureElin.Image != null)
            {
                pictureElin.Image.Dispose();

                pictureElin.Image = null;
            }

            base.OnFormClosed(e);
        }
    }
}