namespace SportApp
{
    partial class userList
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(userList));
            userlistDatagrid = new DataGridView();
            pictureBox1 = new PictureBox();
            title = new Label();
            surnameTextbox = new TextBox();
            surnameLabel = new Label();
            nameTextbox = new TextBox();
            nameLabel = new Label();
            passwordTextbox = new TextBox();
            passwordLabel = new Label();
            tcknTextbox = new TextBox();
            tcknLabel = new Label();
            cardID = new TextBox();
            cardIDLabel = new Label();
            tcnoAraButton = new TextBox();
            araButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            refreshButton = new Button();
            gunTextbox = new TextBox();
            gunLabel = new Label();
            IDLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // userlistDatagrid
            // 
            userlistDatagrid.AllowUserToAddRows = false;
            userlistDatagrid.AllowUserToDeleteRows = false;
            userlistDatagrid.BackgroundColor = Color.DarkKhaki;
            userlistDatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.NavajoWhite;
            dataGridViewCellStyle1.Font = new Font("Calibri", 18F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(37, 43, 54);
            dataGridViewCellStyle1.SelectionBackColor = Color.Olive;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            userlistDatagrid.DefaultCellStyle = dataGridViewCellStyle1;
            userlistDatagrid.GridColor = SystemColors.InfoText;
            userlistDatagrid.Location = new Point(12, 12);
            userlistDatagrid.Name = "userlistDatagrid";
            userlistDatagrid.ReadOnly = true;
            userlistDatagrid.Size = new Size(889, 603);
            userlistDatagrid.TabIndex = 0;
            userlistDatagrid.Click += userlistDatagrid_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(936, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(297, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            title.Location = new Point(970, 217);
            title.Name = "title";
            title.Size = new Size(234, 59);
            title.TabIndex = 2;
            title.Text = "Üye Listesi";
            // 
            // surnameTextbox
            // 
            surnameTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            surnameTextbox.Location = new Point(1062, 455);
            surnameTextbox.MaxLength = 50;
            surnameTextbox.Name = "surnameTextbox";
            surnameTextbox.Size = new Size(195, 37);
            surnameTextbox.TabIndex = 12;
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            surnameLabel.Location = new Point(960, 458);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(107, 29);
            surnameLabel.TabIndex = 14;
            surnameLabel.Text = "SOYİSİM :";
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            nameTextbox.Location = new Point(1062, 403);
            nameTextbox.MaxLength = 50;
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(195, 37);
            nameTextbox.TabIndex = 11;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(998, 406);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(69, 29);
            nameLabel.TabIndex = 13;
            nameLabel.Text = "İSİM :";
            // 
            // passwordTextbox
            // 
            passwordTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            passwordTextbox.Location = new Point(1062, 348);
            passwordTextbox.MaxLength = 50;
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.Size = new Size(195, 37);
            passwordTextbox.TabIndex = 9;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passwordLabel.Location = new Point(961, 351);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(106, 29);
            passwordLabel.TabIndex = 10;
            passwordLabel.Text = "PAROLA :";
            // 
            // tcknTextbox
            // 
            tcknTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            tcknTextbox.Location = new Point(1062, 294);
            tcknTextbox.MaxLength = 11;
            tcknTextbox.Name = "tcknTextbox";
            tcknTextbox.Size = new Size(195, 37);
            tcknTextbox.TabIndex = 8;
            // 
            // tcknLabel
            // 
            tcknLabel.AutoSize = true;
            tcknLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tcknLabel.Location = new Point(907, 297);
            tcknLabel.Name = "tcknLabel";
            tcknLabel.Size = new Size(160, 29);
            tcknLabel.TabIndex = 7;
            tcknLabel.Text = "TC KİMLİK NO :";
            // 
            // cardID
            // 
            cardID.Font = new Font("Calibri", 18F, FontStyle.Bold);
            cardID.Location = new Point(1008, 507);
            cardID.MaxLength = 50;
            cardID.Name = "cardID";
            cardID.Size = new Size(249, 37);
            cardID.TabIndex = 15;
            // 
            // cardIDLabel
            // 
            cardIDLabel.AutoSize = true;
            cardIDLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cardIDLabel.Location = new Point(907, 510);
            cardIDLabel.Name = "cardIDLabel";
            cardIDLabel.Size = new Size(105, 29);
            cardIDLabel.TabIndex = 16;
            cardIDLabel.Text = "KART ID :";
            // 
            // tcnoAraButton
            // 
            tcnoAraButton.Font = new Font("Calibri", 18F, FontStyle.Bold);
            tcnoAraButton.Location = new Point(12, 632);
            tcnoAraButton.MaxLength = 11;
            tcnoAraButton.Name = "tcnoAraButton";
            tcnoAraButton.PlaceholderText = "TC NO GİRİNİZ";
            tcnoAraButton.Size = new Size(780, 37);
            tcnoAraButton.TabIndex = 17;
            // 
            // araButton
            // 
            araButton.Location = new Point(795, 632);
            araButton.Name = "araButton";
            araButton.Size = new Size(106, 37);
            araButton.TabIndex = 18;
            araButton.Text = "Ara";
            araButton.UseVisualStyleBackColor = true;
            araButton.Click += araButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(1146, 595);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(106, 74);
            saveButton.TabIndex = 19;
            saveButton.Text = "Kaydet";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(909, 595);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(106, 74);
            deleteButton.TabIndex = 20;
            deleteButton.Text = "Üye Sil";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // refreshButton
            // 
            refreshButton.Location = new Point(1021, 595);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(119, 74);
            refreshButton.TabIndex = 21;
            refreshButton.Text = "Listeyi Güncelle";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += refreshButton_Click;
            // 
            // gunTextbox
            // 
            gunTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            gunTextbox.Location = new Point(1093, 552);
            gunTextbox.MaxLength = 50;
            gunTextbox.Name = "gunTextbox";
            gunTextbox.PlaceholderText = "* GÜN KALDI";
            gunTextbox.Size = new Size(164, 37);
            gunTextbox.TabIndex = 22;
            // 
            // gunLabel
            // 
            gunLabel.AutoSize = true;
            gunLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gunLabel.Location = new Point(907, 555);
            gunLabel.Name = "gunLabel";
            gunLabel.Size = new Size(190, 29);
            gunLabel.TabIndex = 23;
            gunLabel.Text = "EKLENECEK GÜN :";
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IDLabel.Location = new Point(1115, 262);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(142, 29);
            IDLabel.TabIndex = 24;
            IDLabel.Text = "ID not visible";
            IDLabel.Visible = false;
            // 
            // userList
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(1264, 681);
            Controls.Add(IDLabel);
            Controls.Add(gunTextbox);
            Controls.Add(gunLabel);
            Controls.Add(refreshButton);
            Controls.Add(deleteButton);
            Controls.Add(saveButton);
            Controls.Add(araButton);
            Controls.Add(tcnoAraButton);
            Controls.Add(cardID);
            Controls.Add(cardIDLabel);
            Controls.Add(surnameTextbox);
            Controls.Add(surnameLabel);
            Controls.Add(nameTextbox);
            Controls.Add(nameLabel);
            Controls.Add(passwordTextbox);
            Controls.Add(passwordLabel);
            Controls.Add(tcknTextbox);
            Controls.Add(tcknLabel);
            Controls.Add(title);
            Controls.Add(pictureBox1);
            Controls.Add(userlistDatagrid);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            MaximumSize = new Size(1280, 720);
            MinimumSize = new Size(1280, 720);
            Name = "userList";
            Text = " ";
            Load += userList_Load;
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView userlistDatagrid;
        private PictureBox pictureBox1;
        private Label title;
        private TextBox surnameTextbox;
        private Label surnameLabel;
        private TextBox nameTextbox;
        private Label nameLabel;
        private TextBox passwordTextbox;
        private Label passwordLabel;
        private TextBox tcknTextbox;
        private Label tcknLabel;
        private TextBox cardID;
        private Label cardIDLabel;
        private TextBox tcnoAraButton;
        private Button araButton;
        private Button saveButton;
        private Button deleteButton;
        private Button refreshButton;
        private TextBox gunTextbox;
        private Label gunLabel;
        private Label IDLabel;
    }
}