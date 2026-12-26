using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ZorbaligaDurDe.Services;

namespace ZorbaligaDurDe.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;

        public LoginForm()
        {
            CreateDesign();
        }

        private void CreateDesign()
        {
            Text = "Zorbalığa Dur De!";
            ClientSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(221, 242, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 11);

            // Oyun başlığı
            Label title = new Label();
            title.Text = "ZORBALIĞA DUR DE!";
            title.Font = new Font(
                "Segoe UI", 30, FontStyle.Bold);

            title.ForeColor = Color.FromArgb(52, 71, 106);
            title.SetBounds(0, 25, 1000, 65);
            title.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(title);

            // Alt başlık
            Label subtitle = new Label();
            subtitle.Text = "Birlikte Güçlüyüz";
            subtitle.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);

            subtitle.ForeColor = Color.FromArgb(120, 87, 165);
            subtitle.SetBounds(0, 90, 1000, 40);
            subtitle.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(subtitle);

            // Elin karakter paneli
            Panel characterPanel = new Panel();

            characterPanel.BackColor =
                Color.FromArgb(255, 243, 212);

            characterPanel.SetBounds(50, 155, 410, 410);
            Controls.Add(characterPanel);

            // Elin karakter görseli
            PictureBox pictureElin = new PictureBox();

            pictureElin.SetBounds(25, 10, 360, 315);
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
            }

            characterPanel.Controls.Add(pictureElin);

            // Karakter karşılama mesajı
            Label welcome = new Label();

            welcome.Text =
                "Merhaba! Ben Elin.\n" +
                "Haydi, iyilik maceramıza başlayalım!";

            welcome.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            welcome.ForeColor =
                Color.FromArgb(52, 71, 106);

            welcome.SetBounds(10, 325, 390, 75);

            welcome.TextAlign =
                ContentAlignment.MiddleCenter;

            characterPanel.Controls.Add(welcome);

            // Giriş paneli
            Panel loginPanel = new Panel();

            loginPanel.BackColor = Color.White;
            loginPanel.SetBounds(500, 155, 450, 410);

            Controls.Add(loginPanel);

            // Giriş başlığı
            Label loginTitle = new Label();

            loginTitle.Text = "Hoş Geldin!";

            loginTitle.Font = new Font(
                "Segoe UI", 24, FontStyle.Bold);

            loginTitle.ForeColor =
                Color.FromArgb(52, 71, 106);

            loginTitle.SetBounds(0, 20, 450, 55);

            loginTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            loginPanel.Controls.Add(loginTitle);

            // Kullanıcı adı etiketi
            Label lblUsername = new Label();

            lblUsername.Text = "Kullanıcı Adı";
            lblUsername.SetBounds(45, 95, 350, 25);

            loginPanel.Controls.Add(lblUsername);

            // Kullanıcı adı kutusu
            txtUsername = new TextBox();

            txtUsername.Font = new Font("Segoe UI", 14);
            txtUsername.SetBounds(45, 125, 360, 35);
            txtUsername.MaxLength = 40;

            loginPanel.Controls.Add(txtUsername);

            // Şifre etiketi
            Label lblPassword = new Label();

            lblPassword.Text = "Şifre";
            lblPassword.SetBounds(45, 175, 350, 25);

            loginPanel.Controls.Add(lblPassword);

            // Şifre kutusu
            txtPassword = new TextBox();

            txtPassword.Font = new Font("Segoe UI", 14);
            txtPassword.SetBounds(45, 205, 360, 35);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;

            loginPanel.Controls.Add(txtPassword);

            // Giriş Yap butonu
            btnLogin = new Button();

            btnLogin.Text = "Giriş Yap";
            btnLogin.SetBounds(45, 270, 360, 50);

            btnLogin.BackColor =
                Color.FromArgb(168, 230, 207);

            btnLogin.ForeColor =
                Color.FromArgb(40, 89, 75);

            btnLogin.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;

            btnLogin.Click += BtnLogin_Click;

            loginPanel.Controls.Add(btnLogin);

            // Kayıt Ol butonu
            btnRegister = new Button();

            btnRegister.Text = "Kayıt Ol";
            btnRegister.SetBounds(45, 335, 360, 50);

            btnRegister.BackColor =
                Color.FromArgb(255, 217, 102);

            btnRegister.ForeColor =
                Color.FromArgb(116, 87, 31);

            btnRegister.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Cursor = Cursors.Hand;

            btnRegister.Click += BtnRegister_Click;

            loginPanel.Controls.Add(btnRegister);

            // Alt slogan
            Label footer = new Label();

            footer.Text =
                "Küçük bir iyilik, büyük bir değişim!";

            footer.Font = new Font(
                "Segoe UI", 14, FontStyle.Italic);

            footer.ForeColor =
                Color.FromArgb(52, 71, 106);

            footer.SetBounds(0, 590, 1000, 40);

            footer.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(footer);

            // Enter tuşuyla giriş yap
            AcceptButton = btnLogin;

            ActiveControl = txtUsername;
        }

        // Kullanıcı giriş işlemi
        private void BtnLogin_Click(
            object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adı ve şifreni gir.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Veritabanından kullanıcı kontrolü
                int userId = AuthService.Login(
                    username,
                    password);

                if (userId > 0)
                {
                    // Giriş ekranını gizle
                    Hide();

                    try
                    {
                        // Ana menüyü aç
                        using (MainMenuForm mainMenu =
                            new MainMenuForm(
                                userId,
                                username))
                        {
                            mainMenu.ShowDialog();
                        }
                    }
                    finally
                    {
                        // Ana menü kapatılınca girişe dön
                        txtPassword.Clear();
                        Show();
                        txtUsername.Focus();
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Kullanıcı adı veya şifre hatalı.",
                        "Tekrar Dene",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş sırasında hata oluştu:\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Kayıt ekranını aç
        private void BtnRegister_Click(
            object sender, EventArgs e)
        {
            using (RegisterForm registerForm =
                new RegisterForm())
            {
                registerForm.ShowDialog(this);
            }
        }
    }
}