namespace SportApp
{
    partial class hareketListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hareketListesi));
            userlistDatagrid = new DataGridView();
            title = new Label();
            pictureBox1 = new PictureBox();
            hareketAdiText = new TextBox();
            hareketadiLabel = new Label();
            bolgeLabel = new Label();
            bolgeCombobox = new ComboBox();
            hareketUygulanisiTextbox = new RichTextBox();
            hareketUygulanisiLabel = new Label();
            refreshButton = new Button();
            deleteButton = new Button();
            saveButton = new Button();
            fotografCarpi = new PictureBox();
            hareketPicture = new PictureBox();
            fotografyukleButton = new Button();
            IDLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fotografCarpi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).BeginInit();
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
            userlistDatagrid.Size = new Size(501, 641);
            userlistDatagrid.TabIndex = 1;
            userlistDatagrid.Click += userlistDatagrid_Click;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            title.Location = new Point(602, 217);
            title.Name = "title";
            title.Size = new Size(314, 59);
            title.TabIndex = 4;
            title.Text = "Hareket Listesi";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(602, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(297, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // hareketAdiText
            // 
            hareketAdiText.Location = new Point(688, 279);
            hareketAdiText.Name = "hareketAdiText";
            hareketAdiText.Size = new Size(197, 37);
            hareketAdiText.TabIndex = 5;
            // 
            // hareketadiLabel
            // 
            hareketadiLabel.AutoSize = true;
            hareketadiLabel.Location = new Point(539, 282);
            hareketadiLabel.Name = "hareketadiLabel";
            hareketadiLabel.Size = new Size(143, 29);
            hareketadiLabel.TabIndex = 6;
            hareketadiLabel.Text = "Hareket Adı :";
            // 
            // bolgeLabel
            // 
            bolgeLabel.AutoSize = true;
            bolgeLabel.Location = new Point(602, 331);
            bolgeLabel.Name = "bolgeLabel";
            bolgeLabel.Size = new Size(80, 29);
            bolgeLabel.TabIndex = 25;
            bolgeLabel.Text = "Bölge :";
            bolgeLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // bolgeCombobox
            // 
            bolgeCombobox.FormattingEnabled = true;
            bolgeCombobox.Items.AddRange(new object[] { "Göğüs", "Sırt", "Omuz", "Bacak", "Triceps", "Biceps", "Karın", "Kardiyo", "Tüm Vücut", "Süper set" });
            bolgeCombobox.Location = new Point(688, 328);
            bolgeCombobox.Name = "bolgeCombobox";
            bolgeCombobox.Size = new Size(151, 37);
            bolgeCombobox.TabIndex = 24;
            bolgeCombobox.Text = "Seçiniz...";
            // 
            // hareketUygulanisiTextbox
            // 
            hareketUygulanisiTextbox.Location = new Point(688, 383);
            hareketUygulanisiTextbox.Name = "hareketUygulanisiTextbox";
            hareketUygulanisiTextbox.Size = new Size(245, 96);
            hareketUygulanisiTextbox.TabIndex = 23;
            hareketUygulanisiTextbox.Text = "";
            // 
            // hareketUygulanisiLabel
            // 
            hareketUygulanisiLabel.AutoSize = true;
            hareketUygulanisiLabel.Location = new Point(559, 383);
            hareketUygulanisiLabel.Name = "hareketUygulanisiLabel";
            hareketUygulanisiLabel.Size = new Size(124, 58);
            hareketUygulanisiLabel.TabIndex = 22;
            hareketUygulanisiLabel.Text = "Hareket \r\nUygulanışı:\r\n";
            hareketUygulanisiLabel.TextAlign = ContentAlignment.TopRight;
            hareketUygulanisiLabel.Click += hareketUygulanisiLabel_Click;
            // 
            // refreshButton
            // 
            refreshButton.Location = new Point(668, 602);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(136, 74);
            refreshButton.TabIndex = 28;
            refreshButton.Text = "Listeyi Güncelle";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += refreshButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(539, 602);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(123, 74);
            deleteButton.TabIndex = 27;
            deleteButton.Text = "Hareket Sil";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(810, 602);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(123, 74);
            saveButton.TabIndex = 26;
            saveButton.Text = "Kaydet";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // fotografCarpi
            // 
            fotografCarpi.Image = (Image)resources.GetObject("fotografCarpi.Image");
            fotografCarpi.Location = new Point(602, 548);
            fotografCarpi.Name = "fotografCarpi";
            fotografCarpi.Size = new Size(34, 35);
            fotografCarpi.SizeMode = PictureBoxSizeMode.StretchImage;
            fotografCarpi.TabIndex = 31;
            fotografCarpi.TabStop = false;
            fotografCarpi.Click += fotografCarpi_Click;
            // 
            // hareketPicture
            // 
            hareketPicture.Image = Properties.Resources.dont_have_picture;
            hareketPicture.Location = new Point(708, 485);
            hareketPicture.Name = "hareketPicture";
            hareketPicture.Size = new Size(208, 111);
            hareketPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            hareketPicture.TabIndex = 30;
            hareketPicture.TabStop = false;
            // 
            // fotografyukleButton
            // 
            fotografyukleButton.Location = new Point(539, 507);
            fotografyukleButton.Name = "fotografyukleButton";
            fotografyukleButton.Size = new Size(168, 35);
            fotografyukleButton.TabIndex = 29;
            fotografyukleButton.Text = "Fotoğraf Yükle";
            fotografyukleButton.UseVisualStyleBackColor = true;
            fotografyukleButton.Click += fotografyukleButton_Click;
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IDLabel.Location = new Point(810, 199);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(142, 29);
            IDLabel.TabIndex = 32;
            IDLabel.Text = "ID not visible";
            IDLabel.Visible = false;
            // 
            // hareketListesi
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(951, 688);
            Controls.Add(IDLabel);
            Controls.Add(fotografCarpi);
            Controls.Add(hareketPicture);
            Controls.Add(fotografyukleButton);
            Controls.Add(refreshButton);
            Controls.Add(deleteButton);
            Controls.Add(saveButton);
            Controls.Add(bolgeLabel);
            Controls.Add(bolgeCombobox);
            Controls.Add(hareketUygulanisiTextbox);
            Controls.Add(hareketUygulanisiLabel);
            Controls.Add(hareketadiLabel);
            Controls.Add(hareketAdiText);
            Controls.Add(title);
            Controls.Add(pictureBox1);
            Controls.Add(userlistDatagrid);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            Name = "hareketListesi";
            Text = "Hareket Listesi";
            Load += hareketListesi_Load;
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)fotografCarpi).EndInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView userlistDatagrid;
        private Label title;
        private PictureBox pictureBox1;
        private TextBox hareketAdiText;
        private Label hareketadiLabel;
        private Label bolgeLabel;
        private ComboBox bolgeCombobox;
        private RichTextBox hareketUygulanisiTextbox;
        private Label hareketUygulanisiLabel;
        private Button refreshButton;
        private Button deleteButton;
        private Button saveButton;
        private PictureBox fotografCarpi;
        private PictureBox hareketPicture;
        private Button fotografyukleButton;
        private Label IDLabel;
    }
}