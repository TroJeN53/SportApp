namespace SportApp
{
    partial class entryPanel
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(entryPanel));
            pictureBox1 = new PictureBox();
            title_label = new Label();
            cardIDTextbox = new TextBox();
            panel1 = new Panel();
            permission = new Label();
            remainingTimeLabel = new Label();
            remainingDaysLabel = new Label();
            nameSurnameLabel = new Label();
            pictureBox2 = new PictureBox();
            enterTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-108, -57);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(968, 1032);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // title_label
            // 
            title_label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            title_label.AutoSize = true;
            title_label.Font = new Font("Engravers MT", 72F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            title_label.Location = new Point(31, 833);
            title_label.Name = "title_label";
            title_label.Size = new Size(761, 112);
            title_label.TabIndex = 4;
            title_label.Text = "Sport App";
            // 
            // cardIDTextbox
            // 
            cardIDTextbox.Location = new Point(12, 981);
            cardIDTextbox.Name = "cardIDTextbox";
            cardIDTextbox.PlaceholderText = "Kart ID NO";
            cardIDTextbox.Size = new Size(827, 37);
            cardIDTextbox.TabIndex = 1;
            cardIDTextbox.Enter += cardIDTextbox_Enter;
            cardIDTextbox.KeyDown += cardIDTextbox_KeyDown;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(37, 43, 54);
            panel1.Controls.Add(permission);
            panel1.Controls.Add(remainingTimeLabel);
            panel1.Controls.Add(remainingDaysLabel);
            panel1.Controls.Add(nameSurnameLabel);
            panel1.Location = new Point(817, 145);
            panel1.Name = "panel1";
            panel1.Size = new Size(1047, 654);
            panel1.TabIndex = 6;
            panel1.Visible = false;
            // 
            // permission
            // 
            permission.AutoSize = true;
            permission.Font = new Font("Calibri", 100F, FontStyle.Bold);
            permission.ForeColor = Color.FromArgb(245, 199, 33);
            permission.Location = new Point(425, 490);
            permission.Name = "permission";
            permission.Size = new Size(337, 164);
            permission.TabIndex = 18;
            permission.Text = "Yetki";
            // 
            // remainingTimeLabel
            // 
            remainingTimeLabel.AutoSize = true;
            remainingTimeLabel.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            remainingTimeLabel.ForeColor = Color.FromArgb(245, 199, 33);
            remainingTimeLabel.Location = new Point(49, 260);
            remainingTimeLabel.Name = "remainingTimeLabel";
            remainingTimeLabel.Size = new Size(392, 59);
            remainingTimeLabel.TabIndex = 17;
            remainingTimeLabel.Text = "Üyelik Bitiş Tarihi :";
            // 
            // remainingDaysLabel
            // 
            remainingDaysLabel.AutoSize = true;
            remainingDaysLabel.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            remainingDaysLabel.ForeColor = Color.FromArgb(245, 199, 33);
            remainingDaysLabel.Location = new Point(64, 174);
            remainingDaysLabel.Name = "remainingDaysLabel";
            remainingDaysLabel.Size = new Size(377, 59);
            remainingDaysLabel.TabIndex = 16;
            remainingDaysLabel.Text = "Kalan Gün Sayısı :";
            // 
            // nameSurnameLabel
            // 
            nameSurnameLabel.AutoSize = true;
            nameSurnameLabel.Font = new Font("Calibri", 48F, FontStyle.Bold, GraphicsUnit.Point, 162);
            nameSurnameLabel.ForeColor = Color.FromArgb(245, 199, 33);
            nameSurnameLabel.Location = new Point(374, 54);
            nameSurnameLabel.Name = "nameSurnameLabel";
            nameSurnameLabel.Size = new Size(362, 78);
            nameSurnameLabel.TabIndex = 15;
            nameSurnameLabel.Text = "İsim Soyisim";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1850, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 54);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // enterTimer
            // 
            enterTimer.Interval = 5000;
            enterTimer.Tick += enterTimer_Tick;
            // 
            // entryPanel
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(1918, 1030);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(cardIDTextbox);
            Controls.Add(title_label);
            Controls.Add(pictureBox1);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MinimumSize = new Size(1918, 1030);
            Name = "entryPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş Paneli";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label title_label;
        private TextBox cardIDTextbox;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Label remainingTimeLabel;
        private Label remainingDaysLabel;
        private Label nameSurnameLabel;
        private Label permission;
        private System.Windows.Forms.Timer enterTimer;
    }
}