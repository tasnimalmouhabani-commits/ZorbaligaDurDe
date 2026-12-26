using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using ZorbaligaDurDe.Services;

namespace ZorbaligaDurDe.Forms
{
    public class GameForm : Form
    {
        private int userId;
        private string username;

        private int level = 1;
        private int questionIndex = 0;
        private int score = 0;
        private int levelScore = 0;
        private int correctAnswers = 0;

        private Stopwatch levelTimer = new Stopwatch();

        private Label lblLevel;
        private Label lblScore;
        private Label lblQuestion;
        private Label lblProgress;
        private Label lblFeedback;
        private Label characterText;

        private PictureBox pictureElin;
        private ProgressBar progressBar;
        private Button[] answerButtons;
        private Button btnNext;

        private bool answered = false;
        private bool saving = false;

        private class TaskAnswer
        {
            public int TaskId;
            public string SelectedAnswer;
            public int Points;
        }

        private List<TaskAnswer> taskAnswers =
            new List<TaskAnswer>();

        private class Scenario
        {
            public string Question;
            public string[] Answers;
            public int CorrectAnswer;
            public string Explanation;

            public Scenario(
                string question,
                string[] answers,
                int correctAnswer,
                string explanation)
            {
                Question = question;
                Answers = answers;
                CorrectAnswer = correctAnswer;
                Explanation = explanation;
            }
        }

        // SEVİYE 1
        private Scenario[] level1 =
        {
            new Scenario(
                "Elin, bir öğrencinin teneffüste yalnız kaldığını görüyor. Ne yapmalı?",
                new string[]
                {
                    "Onu görmezden gelmeli.",
                    "Onu oyuna davet etmeli.",
                    "Onunla dalga geçmeli."
                },
                1,
                "Herkes arkadaşlığa ve saygıya layıktır."
            ),

            new Scenario(
                "Bir öğrenci sınıf arkadaşının kalemini izinsiz alıyor. Elin ne yapmalı?",
                new string[]
                {
                    "İzin alması gerektiğini söylemeli.",
                    "O da başkasının kalemini almalı.",
                    "Öğrenciye gülmeli."
                },
                0,
                "Başkalarının eşyalarına saygı göstermeliyiz."
            ),

            new Scenario(
                "Yeni öğrenci okulda kimseyi tanımıyor. Elin nasıl davranmalı?",
                new string[]
                {
                    "Ondan uzak durmalı.",
                    "Onu yalnız bırakmalı.",
                    "Onunla tanışıp arkadaş olmalı."
                },
                2,
                "Yeni arkadaşlarımızın kendilerini güvende hissetmelerine yardımcı olabiliriz."
            ),

            new Scenario(
                "Bir öğrenci yanlış cevap verdiği için herkes ona gülüyor. Elin ne yapmalı?",
                new string[]
                {
                    "Arkadaşına destek olmalı.",
                    "Herkesle birlikte gülmeli.",
                    "Onu küçümsemeli."
                },
                0,
                "Hata yapmak öğrenmenin doğal bir parçasıdır."
            ),

            new Scenario(
                "Bir öğrenci üzgün görünüyor. Elin ne yapmalı?",
                new string[]
                {
                    "Onu rahatsız etmeli.",
                    "Nasıl olduğunu sorup dinlemeli.",
                    "Onunla alay etmeli."
                },
                1,
                "Empati kurmak ve arkadaşlarımızı dinlemek önemlidir."
            )
        };

        // SEVİYE 2
        private Scenario[] level2 =
        {
            new Scenario(
                "Bir öğrenci sürekli başka bir öğrenciye kötü sözler söylüyor. Elin ne yapmalı?",
                new string[]
                {
                    "Kötü sözlerle karşılık vermeli.",
                    "Güvendiği bir öğretmenden yardım istemeli.",
                    "Zorbalığa katılmalı."
                },
                1,
                "Zorbalık karşısında güvenilir bir yetişkinden yardım istemeliyiz."
            ),

            new Scenario(
                "Bir öğrencinin fotoğrafı izinsiz olarak internette paylaşılıyor. Elin ne yapmalı?",
                new string[]
                {
                    "Fotoğrafı başkalarına göndermeli.",
                    "Fotoğrafla dalga geçmeli.",
                    "Paylaşmamalı ve bir yetişkine bildirmeli."
                },
                2,
                "İnternette kişisel gizliliğe saygı göstermeliyiz."
            ),

            new Scenario(
                "Bir öğrenci arkadaşını tehdit ediyor. Elin ne yapmalı?",
                new string[]
                {
                    "Güvenli bir yere gidip öğretmene haber vermeli.",
                    "Kavga etmeli.",
                    "Tehdide katılmalı."
                },
                0,
                "Güvenliğimizi korumalı ve yetişkinlerden yardım istemeliyiz."
            ),

            new Scenario(
                "Sınıf grubunda bir öğrenciye sürekli kötü mesajlar gönderiliyor. Elin ne yapmalı?",
                new string[]
                {
                    "Kötü mesajlar göndermeli.",
                    "Mesajları yaymadan bir yetişkine bildirmeli.",
                    "Mesajları eğlenceli bulmalı."
                },
                1,
                "Siber zorbalığa katılmamalı ve güvenilir kişilerden destek almalıyız."
            ),

            new Scenario(
                "Bir öğrenci zorbalığa uğradığını Elin'e anlatıyor. Elin nasıl davranmalı?",
                new string[]
                {
                    "Kimseye anlatmamasını söylemeli.",
                    "Onu suçlamalı.",
                    "Onu dinleyip güvenilir bir yetişkinden destek almasına yardımcı olmalı."
                },
                2,
                "Zorbalığa uğrayan kişiyi dinlemek ve desteklemek çok önemlidir."
            )
        };

        public GameForm() : this(0, "Oyuncu")
        {
        }

        public GameForm(int userId, string username)
        {
            this.userId = userId;
            this.username = username;

            CreateDesign();
            LoadQuestion();

            levelTimer.Start();
        }

        // OYUN EKRANI TASARIMI
        private void CreateDesign()
        {
            Text = "Zorbalığa Dur De! - İyilik Macerası";

            ClientSize = new Size(1000, 650);

            StartPosition =
                FormStartPosition.CenterScreen;

            BackColor =
                Color.FromArgb(221, 242, 252);

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            Font = new Font("Segoe UI", 11);

            Color darkBlue =
                Color.FromArgb(52, 71, 106);

            Label title = new Label();

            title.Text = "İYİLİK MACERASI";

            title.Font = new Font(
                "Segoe UI", 26, FontStyle.Bold);

            title.ForeColor = darkBlue;

            title.SetBounds(0, 15, 1000, 50);

            title.TextAlign =
                ContentAlignment.MiddleCenter;

            Controls.Add(title);

            // Seviye bilgisi
            lblLevel = new Label();

            lblLevel.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            lblLevel.ForeColor =
                Color.FromArgb(120, 87, 165);

            lblLevel.SetBounds(30, 75, 650, 35);

            Controls.Add(lblLevel);

            // Puan bilgisi
            lblScore = new Label();

            lblScore.Font = new Font(
                "Segoe UI", 16, FontStyle.Bold);

            lblScore.ForeColor = darkBlue;

            lblScore.SetBounds(750, 75, 220, 35);

            lblScore.TextAlign =
                ContentAlignment.MiddleRight;

            Controls.Add(lblScore);

            // İlerleme çubuğu
            progressBar = new ProgressBar();

            progressBar.Minimum = 0;
            progressBar.Maximum = 5;

            progressBar.SetBounds(
                30, 120, 940, 20);

            Controls.Add(progressBar);

            // Elin karakter paneli
            Panel characterPanel = new Panel();

            characterPanel.BackColor =
                Color.FromArgb(255, 243, 212);

            characterPanel.SetBounds(
                30, 165, 310, 410);

            Controls.Add(characterPanel);

            // Karakter resmi
            pictureElin = new PictureBox();

            pictureElin.SetBounds(
                15, 10, 280, 320);

            pictureElin.SizeMode =
                PictureBoxSizeMode.Zoom;

            pictureElin.BackColor =
                Color.Transparent;

            characterPanel.Controls.Add(pictureElin);

            // Karakter konuşması
            characterText = new Label();

            characterText.Text =
                "Birlikte doğru kararı verelim!";

            characterText.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            characterText.ForeColor = darkBlue;

            characterText.SetBounds(
                10, 335, 290, 60);

            characterText.TextAlign =
                ContentAlignment.MiddleCenter;

            characterPanel.Controls.Add(
                characterText);

            // Görev paneli
            Panel gamePanel = new Panel();

            gamePanel.BackColor = Color.White;

            gamePanel.SetBounds(
                360, 165, 610, 410);

            Controls.Add(gamePanel);

            // Görev numarası
            lblProgress = new Label();

            lblProgress.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            lblProgress.ForeColor =
                Color.FromArgb(120, 87, 165);

            lblProgress.SetBounds(
                20, 10, 570, 30);

            gamePanel.Controls.Add(lblProgress);

            // Soru
            lblQuestion = new Label();

            lblQuestion.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            lblQuestion.ForeColor = darkBlue;

            lblQuestion.SetBounds(
                20, 45, 570, 85);

            gamePanel.Controls.Add(lblQuestion);

            // Cevap butonları
            answerButtons = new Button[3];

            for (int i = 0; i < 3; i++)
            {
                Button btn = new Button();

                btn.SetBounds(
                    20, 135 + i * 60, 570, 52);

                btn.Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold);

                btn.BackColor =
                    Color.FromArgb(255, 243, 212);

                btn.ForeColor = darkBlue;

                btn.FlatStyle = FlatStyle.Flat;

                btn.FlatAppearance.BorderSize = 0;

                btn.Cursor = Cursors.Hand;

                btn.Tag = i;

                btn.Click += Answer_Click;

                answerButtons[i] = btn;

                gamePanel.Controls.Add(btn);
            }

            // Cevap açıklaması
            lblFeedback = new Label();

            lblFeedback.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            lblFeedback.SetBounds(
                20, 320, 570, 80);

            lblFeedback.TextAlign =
                ContentAlignment.MiddleCenter;

            gamePanel.Controls.Add(lblFeedback);

            // Ana menü butonu
            Button btnBack = new Button();

            btnBack.Text = "Ana Menüye Dön";

            btnBack.SetBounds(
                30, 590, 220, 45);

            btnBack.BackColor =
                Color.FromArgb(245, 195, 195);

            btnBack.FlatStyle = FlatStyle.Flat;

            btnBack.FlatAppearance.BorderSize = 0;

            btnBack.Click += BtnBack_Click;

            Controls.Add(btnBack);

            // Sonraki görev butonu
            btnNext = new Button();

            btnNext.Text = "Sonraki Görev";

            btnNext.SetBounds(
                750, 590, 220, 45);

            btnNext.BackColor =
                Color.FromArgb(168, 230, 207);

            btnNext.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);

            btnNext.FlatStyle = FlatStyle.Flat;

            btnNext.FlatAppearance.BorderSize = 0;

            btnNext.Enabled = false;

            btnNext.Click += BtnNext_Click;

            Controls.Add(btnNext);
        }

        // ELİN KARAKTERİNİN TEPKİLERİ
        private void ChangeElinImage(
            string fileName,
            string message)
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                "Assets",
                fileName);

            // Resim bulunamazsa normal resmi kullan
            if (!File.Exists(imagePath))
            {
                imagePath = Path.Combine(
                    Application.StartupPath,
                    "Assets",
                    "elin.png");
            }

            if (File.Exists(imagePath))
            {
                try
                {
                    Image newImage;

                    using (Image image =
                        Image.FromFile(imagePath))
                    {
                        newImage = new Bitmap(image);
                    }

                    Image oldImage = pictureElin.Image;

                    pictureElin.Image = newImage;

                    if (oldImage != null)
                    {
                        oldImage.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            }

            characterText.Text = message;

            pictureElin.Refresh();
            characterText.Refresh();
        }

        // Normal karakter
        private void ShowNormalElin()
        {
            ChangeElinImage(
                "elin.png",
                "Birlikte doğru kararı verelim!");
        }

        // Mutlu karakter
        private void ShowHappyElin()
        {
            ChangeElinImage(
                "elin_happy.png",
                "Harikasın! Seninle gurur duyuyorum!");
        }

        // Üzgün karakter
        private void ShowSadElin()
        {
            ChangeElinImage(
                "elin_sad.png",
                "Üzülme, hatalarımızdan öğreniriz!");
        }

        // Destekleyici karakter
        private void ShowSupportElin()
        {
            ChangeElinImage(
                "elin_support.png",
                "Sana inanıyorum! Birlikte başarabiliriz!");
        }

        // Kazanan karakter
        private void ShowWinnerElin()
        {
            ChangeElinImage(
                "elin_win.png",
                "Tebrikler! Sen bir iyilik kahramanısın!");
        }

        // Aktif seviyenin sorularını getir
        private Scenario[] GetScenarios()
        {
            return level == 1 ? level1 : level2;
        }

        // Soruyu ekrana yükle
        private void LoadQuestion()
        {
            Scenario current =
                GetScenarios()[questionIndex];

            answered = false;

            // Her yeni soruda normal karakter
            ShowNormalElin();

            lblLevel.Text = level == 1
                ? "Seviye 1 - Okulda İyilik"
                : "Seviye 2 - Zorbalığa Karşı Birlik";

            lblScore.Text = "Puan: " + score;

            lblProgress.Text =
                "Görev " + (questionIndex + 1) +
                " / " + GetScenarios().Length;

            lblQuestion.Text = current.Question;

            progressBar.Maximum =
                GetScenarios().Length;

            progressBar.Value = questionIndex;

            lblFeedback.Text = "";

            btnNext.Enabled = false;

            btnNext.Text =
                questionIndex == GetScenarios().Length - 1
                ? "Seviyeyi Bitir"
                : "Sonraki Görev";

            for (int i = 0; i < 3; i++)
            {
                answerButtons[i].Text =
                    current.Answers[i];

                answerButtons[i].Enabled = true;

                answerButtons[i].BackColor =
                    Color.FromArgb(255, 243, 212);
            }
        }

        // Cevap kontrolü
        private void Answer_Click(
            object sender, EventArgs e)
        {
            if (answered)
                return;

            answered = true;

            Button selectedButton = (Button)sender;

            int selectedAnswer =
                (int)selectedButton.Tag;

            Scenario current =
                GetScenarios()[questionIndex];

            int earnedPoints = 0;

            if (selectedAnswer ==
                current.CorrectAnswer)
            {
                earnedPoints = level == 1 ? 10 : 20;

                score += earnedPoints;

                levelScore += earnedPoints;

                correctAnswers++;

                // Doğru cevapta Elin mutlu olur
                ShowHappyElin();

                selectedButton.BackColor =
                    Color.FromArgb(168, 230, 207);

                lblFeedback.ForeColor =
                    Color.SeaGreen;

                lblFeedback.Text =
                    "Harika! +" + earnedPoints +
                    " puan\n" +
                    current.Explanation;
            }
            else
            {
                // Yanlış cevapta Elin üzgün olur
                ShowSadElin();

                selectedButton.BackColor =
                    Color.FromArgb(245, 195, 195);

                answerButtons[
                    current.CorrectAnswer].BackColor =
                    Color.FromArgb(168, 230, 207);

                lblFeedback.ForeColor =
                    Color.Firebrick;

                lblFeedback.Text =
                    "Birlikte öğreniyoruz!\n" +
                    current.Explanation;
            }

            // Seçilen cevabı geçici olarak sakla
            taskAnswers.Add(new TaskAnswer
            {
                TaskId = level == 1
                    ? questionIndex + 1
                    : level1.Length + questionIndex + 1,

                SelectedAnswer =
                    current.Answers[selectedAnswer],

                Points = earnedPoints
            });

            foreach (Button btn in answerButtons)
            {
                btn.Enabled = false;
            }

            lblScore.Text = "Puan: " + score;

            progressBar.Value = questionIndex + 1;

            btnNext.Enabled = true;
        }

        // Seviye sonucunu SQLite'a kaydet
        private bool SaveLevelResult()
        {
            if (userId <= 0)
            {
                MessageBox.Show(
                    "Oyun sonucunu kaydetmek için " +
                    "hesabına giriş yapmalısın.",
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            levelTimer.Stop();

            int duration =
                (int)levelTimer.Elapsed.TotalSeconds;

            try
            {
                int gameResultId =
                    GameService.SaveGameResult(
                        userId,
                        level,
                        levelScore,
                        correctAnswers,
                        GetScenarios().Length,
                        duration);

                // Her görevin sonucunu kaydet
                foreach (TaskAnswer task in taskAnswers)
                {
                    GameService.SaveTaskResult(
                        gameResultId,
                        task.TaskId,
                        task.SelectedAnswer,
                        task.Points);
                }

                // Başarı rozetlerini kaydet
                if (level == 1 && levelScore >= 40)
                {
                    GameService.AddAchievement(
                        userId,
                        "İyilik Kahramanı");
                }

                if (level == 2)
                {
                    GameService.AddAchievement(
                        userId,
                        "Zorbalıkla Mücadele Kahramanı");
                }

                if (level == 2 && score == 150)
                {
                    GameService.AddAchievement(
                        userId,
                        "Mükemmel Oyuncu");
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Oyun sonucu kaydedilirken " +
                    "bir hata oluştu.\n\n" +
                    ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // Yeni seviye için değerleri sıfırla
        private void ResetLevel()
        {
            questionIndex = 0;

            levelScore = 0;

            correctAnswers = 0;

            taskAnswers.Clear();

            answered = false;

            LoadQuestion();

            levelTimer.Restart();
        }

        // Sonraki görev ve seviye geçişi
        private void BtnNext_Click(
            object sender, EventArgs e)
        {
            if (!answered || saving)
                return;

            if (questionIndex <
                GetScenarios().Length - 1)
            {
                questionIndex++;

                LoadQuestion();

                return;
            }

            saving = true;

            btnNext.Enabled = false;

            // Seviye tamamlandığında sonucu kaydet
            if (!SaveLevelResult())
            {
                MessageBox.Show(
                    "Kayıt işlemi tamamlanamadı. " +
                    "Tekrarlanan kayıtları önlemek için " +
                    "ana menüye dönülecek.",
                    "Kayıt Tamamlanamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();

                return;
            }

            if (level == 1)
            {
                if (levelScore >= 40)
                {
                    // Birinci seviyenin başarısı
                    ChangeElinImage(
                        "elin_happy.png",
                        "Harika! İkinci seviyeye hazırız!");

                    MessageBox.Show(
                        "Tebrikler " + username + "!\n\n" +
                        "Birinci seviyeyi tamamladın.\n" +
                        "Puanın: " + levelScore + " / 50\n" +
                        "Doğru cevap: " +
                        correctAnswers + " / 5\n\n" +
                        "İkinci seviyenin kilidi açıldı!\n" +
                        "İyilik Kahramanı rozeti kazandın!",
                        "Seviye Tamamlandı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    level = 2;

                    ResetLevel();
                }
                else
                {
                    // Başarısızlıkta destekleyici karakter
                    ShowSupportElin();

                    MessageBox.Show(
                        "İkinci seviyeye geçmek için " +
                        "en az 40 puan almalısın.\n\n" +
                        "Puanın: " + levelScore + " / 50\n" +
                        "Haydi tekrar deneyelim!",
                        "Tekrar Dene",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    score = 0;

                    ResetLevel();
                }

                saving = false;
            }
            else
            {
                // Oyun sonunda Elin kupasını kaldırır
                ShowWinnerElin();

                string message =
                    "Tebrikler " + username + "!\n\n" +
                    "İyilik macerasını tamamladın!\n\n" +
                    "Toplam puanın: " + score +
                    " / 150\n" +
                    "İkinci seviye puanın: " +
                    levelScore + " / 100\n\n" +
                    "Zorbalıkla Mücadele Kahramanı " +
                    "rozeti kazandın!\n";

                if (score == 150)
                {
                    message +=
                        "Mükemmel Oyuncu rozeti kazandın!\n";
                }

                message +=
                    "\nSonuçların başarıyla kaydedildi.\n\n" +
                    "Küçük bir iyilik, büyük bir değişim!";

                MessageBox.Show(
                    message,
                    "Oyun Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
        }

        // Ana menüye dön
        private void BtnBack_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Oyundan çıkmak istiyor musun?\n\n" +
                "Tamamlanmamış seviyenin sonucu " +
                "kaydedilmeyecektir.",
                "Ana Menüye Dön",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        // Form kapatıldığında kaynakları temizle
        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            levelTimer.Stop();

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