namespace SportApp
{
    partial class hareketEkle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hareketEkle));
            hareketAdiTextbox = new TextBox();
            fotografyukleButton = new Button();
            hareketAdiLabel = new Label();
            hareketUygulanisiLabel = new Label();
            hareketUygulanisiTextbox = new RichTextBox();
            title = new Label();
            logoPicture = new PictureBox();
            hareketPicture = new PictureBox();
            hareketikaydetButton = new Button();
            fotografCarpi = new PictureBox();
            bolgeCombobox = new ComboBox();
            bolgeLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)logoPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fotografCarpi).BeginInit();
            SuspendLayout();
            // 
            // hareketAdiTextbox
            // 
            hareketAdiTextbox.Location = new Point(160, 222);
            hareketAdiTextbox.Name = "hareketAdiTextbox";
            hareketAdiTextbox.Size = new Size(245, 37);
            hareketAdiTextbox.TabIndex = 0;
            // 
            // fotografyukleButton
            // 
            fotografyukleButton.Location = new Point(31, 442);
            fotografyukleButton.Name = "fotografyukleButton";
            fotografyukleButton.Size = new Size(168, 35);
            fotografyukleButton.TabIndex = 2;
            fotografyukleButton.Text = "Fotoğraf Yükle";
            fotografyukleButton.UseVisualStyleBackColor = true;
            fotografyukleButton.Click += fotografyukleButton_Click;
            // 
            // hareketAdiLabel
            // 
            hareketAdiLabel.AutoSize = true;
            hareketAdiLabel.Location = new Point(12, 222);
            hareketAdiLabel.Name = "hareketAdiLabel";
            hareketAdiLabel.Size = new Size(143, 29);
            hareketAdiLabel.TabIndex = 3;
            hareketAdiLabel.Text = "Hareket Adı :";
            hareketAdiLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // hareketUygulanisiLabel
            // 
            hareketUygulanisiLabel.AutoSize = true;
            hareketUygulanisiLabel.Location = new Point(31, 326);
            hareketUygulanisiLabel.Name = "hareketUygulanisiLabel";
            hareketUygulanisiLabel.Size = new Size(124, 58);
            hareketUygulanisiLabel.TabIndex = 4;
            hareketUygulanisiLabel.Text = "Hareket \r\nUygulanışı:\r\n";
            hareketUygulanisiLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // hareketUygulanisiTextbox
            // 
            hareketUygulanisiTextbox.Location = new Point(160, 326);
            hareketUygulanisiTextbox.Name = "hareketUygulanisiTextbox";
            hareketUygulanisiTextbox.Size = new Size(245, 96);
            hareketUygulanisiTextbox.TabIndex = 5;
            hareketUygulanisiTextbox.Text = "";
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            title.Location = new Point(160, 157);
            title.Name = "title";
            title.Size = new Size(195, 59);
            title.TabIndex = 16;
            title.Text = "Üye Ekle";
            // 
            // logoPicture
            // 
            logoPicture.Image = (Image)resources.GetObject("logoPicture.Image");
            logoPicture.Location = new Point(126, -21);
            logoPicture.Name = "logoPicture";
            logoPicture.Size = new Size(257, 220);
            logoPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            logoPicture.TabIndex = 15;
            logoPicture.TabStop = false;
            // 
            // hareketPicture
            // 
            hareketPicture.Image = Properties.Resources.dont_have_picture;
            hareketPicture.Location = new Point(31, 483);
            hareketPicture.Name = "hareketPicture";
            hareketPicture.Size = new Size(208, 136);
            hareketPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            hareketPicture.TabIndex = 17;
            hareketPicture.TabStop = false;
            // 
            // hareketikaydetButton
            // 
            hareketikaydetButton.Location = new Point(290, 500);
            hareketikaydetButton.Name = "hareketikaydetButton";
            hareketikaydetButton.Size = new Size(141, 69);
            hareketikaydetButton.TabIndex = 18;
            hareketikaydetButton.Text = "Hareketi Kaydet";
            hareketikaydetButton.UseVisualStyleBackColor = true;
            hareketikaydetButton.Click += hareketikaydetButton_Click;
            // 
            // fotografCarpi
            // 
            fotografCarpi.Image = (Image)resources.GetObject("fotografCarpi.Image");
            fotografCarpi.Location = new Point(205, 442);
            fotografCarpi.Name = "fotografCarpi";
            fotografCarpi.Size = new Size(34, 35);
            fotografCarpi.SizeMode = PictureBoxSizeMode.StretchImage;
            fotografCarpi.TabIndex = 19;
            fotografCarpi.TabStop = false;
            fotografCarpi.Click += fotografCarpi_Click;
            // 
            // bolgeCombobox
            // 
            bolgeCombobox.FormattingEnabled = true;
            bolgeCombobox.Items.AddRange(new object[] { "Göğüs", "Sırt", "Omuz", "Bacak", "Triceps", "Biceps", "Karın", "Kardiyo", "Tüm Vücut", "Süper set" });
            bolgeCombobox.Location = new Point(160, 271);
            bolgeCombobox.Name = "bolgeCombobox";
            bolgeCombobox.Size = new Size(151, 37);
            bolgeCombobox.TabIndex = 20;
            bolgeCombobox.Text = "Seçiniz...";
            // 
            // bolgeLabel
            // 
            bolgeLabel.AutoSize = true;
            bolgeLabel.Location = new Point(74, 274);
            bolgeLabel.Name = "bolgeLabel";
            bolgeLabel.Size = new Size(80, 29);
            bolgeLabel.TabIndex = 21;
            bolgeLabel.Text = "Bölge :";
            bolgeLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // hareketEkle
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(478, 631);
            Controls.Add(bolgeLabel);
            Controls.Add(bolgeCombobox);
            Controls.Add(fotografCarpi);
            Controls.Add(hareketikaydetButton);
            Controls.Add(hareketPicture);
            Controls.Add(title);
            Controls.Add(logoPicture);
            Controls.Add(hareketUygulanisiTextbox);
            Controls.Add(hareketUygulanisiLabel);
            Controls.Add(hareketAdiLabel);
            Controls.Add(fotografyukleButton);
            Controls.Add(hareketAdiTextbox);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            Name = "hareketEkle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hareket Ekle";
            Load += hareketEkle_Load;
            ((System.ComponentModel.ISupportInitialize)logoPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)fotografCarpi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox hareketAdiTextbox;
        private Button fotografyukleButton;
        private Label hareketAdiLabel;
        private Label hareketUygulanisiLabel;
        private RichTextBox hareketUygulanisiTextbox;
        private Label title;
        private PictureBox logoPicture;
        private PictureBox hareketPicture;
        private Button hareketikaydetButton;
        private PictureBox fotografCarpi;
        private ComboBox bolgeCombobox;
        private Label bolgeLabel;
    }
}