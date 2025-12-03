namespace Федин_Учет
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private void InitializeComponent()
        {
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            chkShowPassword = new CheckBox();
            label1 = new Label();
            panelCaptcha = new Panel();
            linkRefreshCaptcha = new LinkLabel();
            txtCaptcha = new TextBox();
            picCaptcha = new PictureBox();
            linkGuest = new LinkLabel();
            label2 = new Label();
            panelCaptcha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCaptcha).BeginInit();
            SuspendLayout();
            // 
            // txtLogin
            // 
            txtLogin.Font = new Font("Segoe UI", 12F);
            txtLogin.Location = new Point(44, 90);
            txtLogin.Margin = new Padding(3, 2, 3, 2);
            txtLogin.Name = "txtLogin";
            txtLogin.PlaceholderText = "Логин";
            txtLogin.Size = new Size(391, 29);
            txtLogin.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(44, 135);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Пароль";
            txtPassword.Size = new Size(391, 29);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 120, 215);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(44, 240);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(391, 41);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "ВОЙТИ";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.Location = new Point(44, 172);
            chkShowPassword.Margin = new Padding(3, 2, 3, 2);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(135, 23);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Показать пароль";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(44, 38);
            label1.Name = "label1";
            label1.Size = new Size(415, 32);
            label1.TabIndex = 5;
            label1.Text = "Вход в систему учёта материалов";
            // 
            // panelCaptcha
            // 
            panelCaptcha.BorderStyle = BorderStyle.FixedSingle;
            panelCaptcha.Controls.Add(linkRefreshCaptcha);
            panelCaptcha.Controls.Add(txtCaptcha);
            panelCaptcha.Controls.Add(picCaptcha);
            panelCaptcha.Location = new Point(44, 292);
            panelCaptcha.Margin = new Padding(3, 2, 3, 2);
            panelCaptcha.Name = "panelCaptcha";
            panelCaptcha.Size = new Size(391, 76);
            panelCaptcha.TabIndex = 6;
            panelCaptcha.Visible = false;
            // 
            // linkRefreshCaptcha
            // 
            linkRefreshCaptcha.AutoSize = true;
            linkRefreshCaptcha.Location = new Point(325, 46);
            linkRefreshCaptcha.Name = "linkRefreshCaptcha";
            linkRefreshCaptcha.Size = new Size(61, 15);
            linkRefreshCaptcha.TabIndex = 2;
            linkRefreshCaptcha.TabStop = true;
            linkRefreshCaptcha.Text = "Обновить";
            linkRefreshCaptcha.LinkClicked += linkRefreshCaptcha_LinkClicked;
            // 
            // txtCaptcha
            // 
            txtCaptcha.Font = new Font("Segoe UI", 12F);
            txtCaptcha.Location = new Point(175, 15);
            txtCaptcha.Margin = new Padding(3, 2, 3, 2);
            txtCaptcha.Name = "txtCaptcha";
            txtCaptcha.Size = new Size(211, 29);
            txtCaptcha.TabIndex = 1;
            // 
            // picCaptcha
            // 
            picCaptcha.Location = new Point(9, 8);
            picCaptcha.Margin = new Padding(3, 2, 3, 2);
            picCaptcha.Name = "picCaptcha";
            picCaptcha.Size = new Size(158, 45);
            picCaptcha.SizeMode = PictureBoxSizeMode.StretchImage;
            picCaptcha.TabIndex = 0;
            picCaptcha.TabStop = false;
            // 
            // linkGuest
            // 
            linkGuest.AutoSize = true;
            linkGuest.Font = new Font("Segoe UI", 10F);
            linkGuest.Location = new Point(44, 382);
            linkGuest.Name = "linkGuest";
            linkGuest.Size = new Size(124, 19);
            linkGuest.TabIndex = 7;
            linkGuest.TabStop = true;
            linkGuest.Text = "→ Войти как гость";
            linkGuest.LinkClicked += linkGuest_LinkClicked;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(44, 75);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 0;
            label2.Text = "Федин © 2025";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(477, 412);
            Controls.Add(label2);
            Controls.Add(linkGuest);
            Controls.Add(panelCaptcha);
            Controls.Add(label1);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Вход";
            Load += frmLogin_Load;
            panelCaptcha.ResumeLayout(false);
            panelCaptcha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCaptcha).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelCaptcha;
        private System.Windows.Forms.PictureBox picCaptcha;
        private System.Windows.Forms.TextBox txtCaptcha;
        private System.Windows.Forms.LinkLabel linkRefreshCaptcha;
        private System.Windows.Forms.LinkLabel linkGuest;
        private System.Windows.Forms.Label label2;
    }
}