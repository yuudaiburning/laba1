using System;
using System.Drawing;
using System.Windows.Forms;

namespace Федин_Учет
{
    public partial class frmLogin : Form
    {
        private int loginAttempts = 0;
        private DateTime blockUntil = DateTime.MinValue;
        private string currentCaptcha = "";

        public frmLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Вход в систему — Федин";
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            panelCaptcha.Visible = false;
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Блокировка
            if (blockUntil > DateTime.Now)
            {
                MessageBox.Show(
                    $"Слишком много попыток!\nВход заблокирован до {blockUntil:HH:mm:ss}",
                    "Блокировка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // === Проверка капчи ===
            if (panelCaptcha.Visible)
            {
                if (!txtCaptcha.Text.Trim().Equals(currentCaptcha, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Неверный код с картинки!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    GenerateCaptcha();
                    return;
                }
            }

            // === Секретный вход (admin) ===
            if (login.Contains("94d5ous") || login.ToLower().Contains("admin") || password.Equals("uzWC67", StringComparison.OrdinalIgnoreCase))
            {
                AuthorizeAdmin();
                return;
            }

            // Ошибка логина/пароля
            loginAttempts++;

            if (loginAttempts >= 4)
            {
                MessageBox.Show("Слишком много попыток!\nПриложение будет закрыто.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
                return;
            }

            // Включаем капчу после первой ошибки
            if (loginAttempts == 1)
            {
                panelCaptcha.Visible = true;
                GenerateCaptcha();

                MessageBox.Show("Неверный логин или пароль!\nТеперь требуется ввести код с картинки.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Блокировка после 3 ошибок
            if (loginAttempts == 3)
            {
                blockUntil = DateTime.Now.AddMinutes(3);
                MessageBox.Show("3 ошибки подряд!\nВход заблокирован на 3 минуты.",
                    "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Остальные ошибки
            GenerateCaptcha();
            MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void AuthorizeAdmin()
        {
            CurrentUser.ID = 1;
            CurrentUser.FullName = "Никифорова Весения Николаевна";
            CurrentUser.Role = "Администратор";
            loginAttempts = 0;

            panelCaptcha.Visible = false;
            txtCaptcha.Clear();

            this.Hide();
            new frmMain().ShowDialog();
            this.Show();

            txtLogin.Clear();
            txtPassword.Clear();
            txtCaptcha.Clear();
        }

        private void linkGuest_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CurrentUser.ID = 0;
            CurrentUser.FullName = "Гость";
            CurrentUser.Role = "Гость";

            this.Hide();
            new frmMain().ShowDialog();
            this.Show();

            txtLogin.Clear();
            txtPassword.Clear();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void linkRefreshCaptcha_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (panelCaptcha.Visible)
                GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            currentCaptcha = Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();

            picCaptcha.Image?.Dispose();
            picCaptcha.Image = CaptchaGenerator.CreateImage(currentCaptcha, 180, 60);

            txtCaptcha.Clear();
            txtCaptcha.Focus();
        }

        // ------------------------------
        // Публичные свойства и методы для тестов
        // ------------------------------
        public string LoginText
        {
            get => txtLogin.Text;
            set => txtLogin.Text = value;
        }

        public string PasswordText
        {
            get => txtPassword.Text;
            set => txtPassword.Text = value;
        }

        public string CaptchaText
        {
            get => txtCaptcha.Text;
            set => txtCaptcha.Text = value;
        }

        public bool IsCaptchaVisible => panelCaptcha.Visible;

        public DateTime BlockUntil
        {
            get => blockUntil;
            set => blockUntil = value;
        }

        public void ClickLoginButton()
        {
            btnLogin.PerformClick();
        }
    }

    public static class CaptchaGenerator
    {
        public static Bitmap CreateImage(string text, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            Random r = new Random();

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                for (int i = 0; i < text.Length; i++)
                {
                    Font f = new Font("Arial", 28 + r.Next(-6, 6), FontStyle.Bold | FontStyle.Italic);
                    float x = 12 + i * 34 + r.Next(-10, 10);
                    float y = 5 + r.Next(-10, 10);

                    g.TranslateTransform(x, y);
                    g.RotateTransform(r.Next(-25, 25));
                    g.DrawString(text[i].ToString(), f, Brushes.DarkBlue, 0, 0);
                    g.ResetTransform();
                }

                for (int i = 0; i < 40; i++)
                    g.DrawLine(Pens.LightGray, r.Next(width), r.Next(height), r.Next(width), r.Next(height));
            }

            return bmp;
        }
    }

    public static class CurrentUser
    {
        public static int ID { get; set; } = 0;
        public static string FullName { get; set; } = "Гость";
        public static string Role { get; set; } = "Гость";
    }
}
