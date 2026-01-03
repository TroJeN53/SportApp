namespace SportApp
{
    partial class Login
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            title_label = new Label();
            nicknameTextbox = new TextBox();
            nicknameLabel = new Label();
            passwordLabel = new Label();
            passwordTextbox = new TextBox();
            loginButton = new Button();
            exceptionLabel = new Label();
            closeButton = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)closeButton).BeginInit();
            SuspendLayout();
            // 
            // title_label
            // 
            title_label.AutoSize = true;
            title_label.Font = new Font("Elephant", 23.9999962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            title_label.Location = new Point(79, 9);
            title_label.Name = "title_label";
            title_label.Size = new Size(180, 41);
            title_label.TabIndex = 0;
            title_label.Text = "Sport App";
            // 
            // nicknameTextbox
            // 
            nicknameTextbox.Font = new Font("Modern No. 20", 11.9999981F);
            nicknameTextbox.Location = new Point(164, 98);
            nicknameTextbox.MaxLength = 11;
            nicknameTextbox.Name = "nicknameTextbox";
            nicknameTextbox.Size = new Size(162, 25);
            nicknameTextbox.TabIndex = 1;
            // 
            // nicknameLabel
            // 
            nicknameLabel.AutoSize = true;
            nicknameLabel.Font = new Font("MS Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            nicknameLabel.Location = new Point(16, 103);
            nicknameLabel.Name = "nicknameLabel";
            nicknameLabel.Size = new Size(142, 15);
            nicknameLabel.TabIndex = 2;
            nicknameLabel.Text = "T.C Kimlik NO :";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("MS Gothic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            passwordLabel.Location = new Point(79, 140);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(79, 15);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Parola :";
            // 
            // passwordTextbox
            // 
            passwordTextbox.Font = new Font("Modern No. 20", 11.9999981F);
            passwordTextbox.Location = new Point(164, 138);
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.PasswordChar = '*';
            passwordTextbox.Size = new Size(162, 25);
            passwordTextbox.TabIndex = 2;
            // 
            // loginButton
            // 
            loginButton.Font = new Font("Modern No. 20", 11.9999981F);
            loginButton.Location = new Point(229, 167);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(97, 26);
            loginButton.TabIndex = 3;
            loginButton.Text = "Giriş Yap";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // exceptionLabel
            // 
            exceptionLabel.AutoSize = true;
            exceptionLabel.BackColor = Color.DarkGoldenrod;
            exceptionLabel.Font = new Font("Modern No. 20", 11.9999981F);
            exceptionLabel.Location = new Point(79, 197);
            exceptionLabel.Name = "exceptionLabel";
            exceptionLabel.Size = new Size(130, 18);
            exceptionLabel.TabIndex = 6;
            exceptionLabel.Text = "Exception Message";
            exceptionLabel.Visible = false;
            // 
            // closeButton
            // 
            closeButton.Image = (Image)resources.GetObject("closeButton.Image");
            closeButton.Location = new Point(304, 9);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(31, 28);
            closeButton.SizeMode = PictureBoxSizeMode.StretchImage;
            closeButton.TabIndex = 7;
            closeButton.TabStop = false;
            closeButton.Click += closeButton_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(347, 233);
            Controls.Add(closeButton);
            Controls.Add(exceptionLabel);
            Controls.Add(loginButton);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextbox);
            Controls.Add(nicknameLabel);
            Controls.Add(nicknameTextbox);
            Controls.Add(title_label);
            ForeColor = Color.FromArgb(37, 43, 54);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sport App | Login";
            Load += login_Load;
            ((System.ComponentModel.ISupportInitialize)closeButton).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label title_label;
        private TextBox nicknameTextbox;
        private Label nicknameLabel;
        private Label passwordLabel;
        private TextBox passwordTextbox;
        private Button loginButton;
        private Label exceptionLabel;
        private PictureBox closeButton;
    }
}
