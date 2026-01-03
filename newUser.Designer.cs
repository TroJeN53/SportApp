namespace SportApp
{
    partial class newUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(newUser));
            tcknLabel = new Label();
            tcknTextbox = new TextBox();
            passwordTextbox = new TextBox();
            passwordLabel = new Label();
            nameTextbox = new TextBox();
            nameLabel = new Label();
            surnameTextbox = new TextBox();
            surnameLabel = new Label();
            adminRadial = new RadioButton();
            coachRadial = new RadioButton();
            memberTextbox = new RadioButton();
            saveButton = new Button();
            cardID = new TextBox();
            label1 = new Label();
            dayNumbers = new TextBox();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tcknLabel
            // 
            tcknLabel.AutoSize = true;
            tcknLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tcknLabel.Location = new Point(35, 239);
            tcknLabel.Name = "tcknLabel";
            tcknLabel.Size = new Size(160, 29);
            tcknLabel.TabIndex = 0;
            tcknLabel.Text = "TC KİMLİK NO :";
            // 
            // tcknTextbox
            // 
            tcknTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            tcknTextbox.Location = new Point(190, 236);
            tcknTextbox.MaxLength = 11;
            tcknTextbox.Name = "tcknTextbox";
            tcknTextbox.Size = new Size(262, 37);
            tcknTextbox.TabIndex = 1;
            // 
            // passwordTextbox
            // 
            passwordTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            passwordTextbox.Location = new Point(190, 290);
            passwordTextbox.MaxLength = 50;
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.Size = new Size(262, 37);
            passwordTextbox.TabIndex = 2;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passwordLabel.Location = new Point(89, 293);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(106, 29);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "PAROLA :";
            // 
            // nameTextbox
            // 
            nameTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            nameTextbox.Location = new Point(190, 345);
            nameTextbox.MaxLength = 50;
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(262, 37);
            nameTextbox.TabIndex = 3;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(126, 348);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(69, 29);
            nameLabel.TabIndex = 4;
            nameLabel.Text = "İSİM :";
            // 
            // surnameTextbox
            // 
            surnameTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            surnameTextbox.Location = new Point(190, 397);
            surnameTextbox.MaxLength = 50;
            surnameTextbox.Name = "surnameTextbox";
            surnameTextbox.Size = new Size(262, 37);
            surnameTextbox.TabIndex = 4;
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            surnameLabel.Location = new Point(88, 400);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(107, 29);
            surnameLabel.TabIndex = 6;
            surnameLabel.Text = "SOYİSİM :";
            // 
            // adminRadial
            // 
            adminRadial.AutoSize = true;
            adminRadial.Font = new Font("Calibri", 18F, FontStyle.Bold);
            adminRadial.Location = new Point(58, 546);
            adminRadial.Name = "adminRadial";
            adminRadial.Size = new Size(109, 33);
            adminRadial.TabIndex = 7;
            adminRadial.TabStop = true;
            adminRadial.Text = "Yönetici";
            adminRadial.UseVisualStyleBackColor = true;
            adminRadial.CheckedChanged += adminRadial_CheckedChanged;
            // 
            // coachRadial
            // 
            coachRadial.AutoSize = true;
            coachRadial.Font = new Font("Calibri", 18F, FontStyle.Bold);
            coachRadial.Location = new Point(190, 546);
            coachRadial.Name = "coachRadial";
            coachRadial.Size = new Size(123, 33);
            coachRadial.TabIndex = 8;
            coachRadial.TabStop = true;
            coachRadial.Text = "Antrenör";
            coachRadial.UseVisualStyleBackColor = true;
            coachRadial.CheckedChanged += coachRadial_CheckedChanged;
            // 
            // memberTextbox
            // 
            memberTextbox.AutoSize = true;
            memberTextbox.Font = new Font("Calibri", 18F, FontStyle.Bold);
            memberTextbox.Location = new Point(344, 546);
            memberTextbox.Name = "memberTextbox";
            memberTextbox.Size = new Size(70, 33);
            memberTextbox.TabIndex = 9;
            memberTextbox.TabStop = true;
            memberTextbox.Text = "Üye";
            memberTextbox.UseVisualStyleBackColor = true;
            memberTextbox.CheckedChanged += memberTextbox_CheckedChanged;
            // 
            // saveButton
            // 
            saveButton.Font = new Font("Calibri", 18F, FontStyle.Bold);
            saveButton.Location = new Point(164, 594);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(137, 50);
            saveButton.TabIndex = 10;
            saveButton.Text = "Kaydet";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // cardID
            // 
            cardID.Font = new Font("Calibri", 18F, FontStyle.Bold);
            cardID.Location = new Point(120, 449);
            cardID.MaxLength = 50;
            cardID.Name = "cardID";
            cardID.Size = new Size(332, 37);
            cardID.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 452);
            label1.Name = "label1";
            label1.Size = new Size(105, 29);
            label1.TabIndex = 10;
            label1.Text = "KART ID :";
            // 
            // dayNumbers
            // 
            dayNumbers.Font = new Font("Calibri", 18F, FontStyle.Bold);
            dayNumbers.Location = new Point(388, 497);
            dayNumbers.MaxLength = 50;
            dayNumbers.Name = "dayNumbers";
            dayNumbers.Size = new Size(64, 37);
            dayNumbers.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(255, 499);
            label2.Name = "label2";
            label2.Size = new Size(136, 29);
            label2.TabIndex = 12;
            label2.Text = "GÜN SAYISI :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(153, 165);
            label3.Name = "label3";
            label3.Size = new Size(195, 59);
            label3.TabIndex = 14;
            label3.Text = "Üye Ekle";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(126, -21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(257, 220);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // newUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(478, 648);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(dayNumbers);
            Controls.Add(label2);
            Controls.Add(cardID);
            Controls.Add(label1);
            Controls.Add(saveButton);
            Controls.Add(memberTextbox);
            Controls.Add(coachRadial);
            Controls.Add(adminRadial);
            Controls.Add(surnameTextbox);
            Controls.Add(surnameLabel);
            Controls.Add(nameTextbox);
            Controls.Add(nameLabel);
            Controls.Add(passwordTextbox);
            Controls.Add(passwordLabel);
            Controls.Add(tcknTextbox);
            Controls.Add(tcknLabel);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "newUser";
            Text = "Üye Ekle";
            Load += newUser_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label tcknLabel;
        private TextBox tcknTextbox;
        private TextBox passwordTextbox;
        private Label passwordLabel;
        private TextBox nameTextbox;
        private Label nameLabel;
        private TextBox surnameTextbox;
        private Label surnameLabel;
        private RadioButton adminRadial;
        private RadioButton coachRadial;
        private RadioButton memberTextbox;
        private Button saveButton;
        private TextBox cardID;
        private Label label1;
        private TextBox dayNumbers;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
    }
}