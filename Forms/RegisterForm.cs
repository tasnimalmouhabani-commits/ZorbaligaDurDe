using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ZorbaligaDurDe.Services;

namespace ZorbaligaDurDe.Forms
{
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnRegister;
        private Button btnBack;

        public RegisterForm()
        {
            CreateDesign();
        }

        private void CreateDesign()
        {
            Text = "Zorbalığa Dur De! - Kayıt Ol";
            ClientSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(221, 242, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 11);

            // Başlık
            Label title = new Label();
            title.Text = "İYİLİK MACERASINA KATIL!";
            title.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(52, 71, 106);
            title.SetBounds(0, 20, 1000, 65);
            title.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(title);

            // Alt başlık
            Label subtitle = new Label();
            subtitle.Text = "Birlikte daha güzel bir dünya!";
            subtitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            subtitle.ForeColor = Color.FromArgb(120, 87, 165);
            subtitle.SetBounds(0, 85, 1000, 40);
            subtitle.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(subtitle);

            // Elin karakter paneli
            Panel characterPanel = new Panel();
            characterPanel.BackColor = Color.FromArgb(255, 243, 212);
            characterPanel.SetBounds(40, 145, 410, 440);
            Controls.Add(characterPanel);

            PictureBox pictureElin = new PictureBox();
            pictureElin.SetBounds(25, 10, 360, 345);
            pictureElin.SizeMode = PictureBoxSizeMode.Zoom;

            string imagePath = Path.Combine(
                Application.StartupPath,
                "Assets",
                "elin.png");

            if (File.Exists(imagePath))
            {
                using (Image image = Image.FromFile(imagePath))
                {
                    pictureElin.Image = new Bitmap(image);
                }

                pictureElin.Disposed += (sender, e) =>
                {
                    if (pictureElin.Image != null)
                        pictureElin.Image.Dispose();
                };
            }

            characterPanel.Controls.Add(pictureElin);

            Label welcome = new Label();
            welcome.Text =
                "Merhaba! Ben Elin.\n" +
                "İyilik takımımıza hoş geldin!";

            welcome.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            welcome.ForeColor = Color.FromArgb(52, 71, 106);
            welcome.SetBounds(10, 360, 390, 70);
            welcome.TextAlign = ContentAlignment.MiddleCenter;
            characterPanel.Controls.Add(welcome);

            // Kayıt paneli
            Panel registerPanel = new Panel();
            registerPanel.BackColor = Color.White;
            registerPanel.SetBounds(490, 145, 470, 440);
            Controls.Add(registerPanel);

            // Kayıt başlığı
            Label registerTitle = new Label();
            registerTitle.Text = "Yeni Hesap Oluştur";
            registerTitle.Font = new Font(
                "Segoe UI", 23, FontStyle.Bold);

            registerTitle.ForeColor =
                Color.FromArgb(52, 71, 106);

            registerTitle.SetBounds(0, 15, 470, 55);
            registerTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            registerPanel.Controls.Add(registerTitle);

            // Kullanıcı adı
            Label lblUsername = new Label();
            lblUsername.Text = "Kullanıcı Adı";
            lblUsername.SetBounds(40, 75, 390, 25);
            registerPanel.Controls.Add(lblUsername);

            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 14);
            txtUsername.SetBounds(40, 105, 390, 35);
            txtUsername.MaxLength = 40;
            registerPanel.Controls.Add(txtUsername);

            // Şifre
            Label lblPassword = new Label();
            lblPassword.Text = "Şifre";
            lblPassword.SetBounds(40, 150, 390, 25);
            registerPanel.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 14);
            txtPassword.SetBounds(40, 180, 390, 35);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;
            registerPanel.Controls.Add(txtPassword);

            // Şifre tekrar
            Label lblConfirmPassword = new Label();
            lblConfirmPassword.Text = "Şifre Tekrar";
            lblConfirmPassword.SetBounds(40, 225, 390, 25);
            registerPanel.Controls.Add(lblConfirmPassword);

            txtConfirmPassword = new TextBox();
            txtConfirmPassword.Font =
                new Font("Segoe UI", 14);

            txtConfirmPassword.SetBounds(40, 255, 390, 35);
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.MaxLength = 128;
            registerPanel.Controls.Add(txtConfirmPassword);

            // Kayıt ol butonu
            btnRegister = new Button();
            btnRegister.Text = "Kayıt Ol";
            btnRegister.SetBounds(40, 310, 390, 50);
            btnRegister.BackColor =
                Color.FromArgb(168, 230, 207);

            btnRegister.ForeColor =
                Color.FromArgb(40, 89, 75);

            btnRegister.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += BtnRegister_Click;
            registerPanel.Controls.Add(btnRegister);

            // Giriş ekranına dön butonu
            btnBack = new Button();
            btnBack.Text = "Giriş Ekranına Dön";
            btnBack.SetBounds(40, 375, 390, 50);
            btnBack.BackColor =
                Color.FromArgb(255, 217, 102);

            btnBack.ForeColor =
                Color.FromArgb(116, 87, 31);

            btnBack.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += BtnBack_Click;
            registerPanel.Controls.Add(btnBack);

            // Alt mesaj
            Label footer = new Label();
            footer.Text =
                "Her çocuk değerlidir, her iyilik önemlidir!";

            footer.Font =
                new Font("Segoe UI", 14, FontStyle.Italic);

            footer.ForeColor =
                Color.FromArgb(52, 71, 106);

            footer.SetBounds(0, 600, 1000, 40);
            footer.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(footer);

            AcceptButton = btnRegister;
            CancelButton = btnBack;
        }

        // Kullanıcı kayıt işlemi
        private void BtnRegister_Click(
            object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldur.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kullanıcı adı kontrolü
            if (username.Length < 3)
            {
                MessageBox.Show(
                    "Kullanıcı adı en az 3 karakter olmalı.");

                return;
            }

            // Şifre uzunluğu kontrolü
            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Şifre en az 8 karakter olmalı.");

                return;
            }

            // Şifre eşleşme kontrolü
            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Şifreler birbiriyle eşleşmiyor.");

                return;
            }

            try
            {
                // SQLite veritabanına kayıt
                bool success = AuthService.Register(
                    username, password);

                if (success)
                {
                    MessageBox.Show(
                        "Kaydın başarıyla oluşturuldu!\n" +
                        "İyilik takımına hoş geldin!",
                        "Kayıt Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Kayıt oluşturulamadı.\n" +
                        "Farklı bir kullanıcı adı dene.",
                        "Kayıt Başarısız",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt sırasında hata oluştu:\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Giriş ekranına dön
        private void BtnBack_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}