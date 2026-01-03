namespace SportApp
{
    partial class antrenmanolustur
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(antrenmanolustur));
            antrenmanData = new DataGridView();
            hareketData = new DataGridView();
            hareketlistesiLabel = new Label();
            antrenmanLabel = new Label();
            ekleButton = new Button();
            cikarButton = new Button();
            hareketPicture = new PictureBox();
            bolgeLabel = new Label();
            hareketadiLabel = new Label();
            tekrarText = new TextBox();
            label1 = new Label();
            antrenmanAdi = new TextBox();
            antrenmanSaveButton = new Button();
            IDLabel = new Label();
            aciklama = new Label();
            resimLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)antrenmanData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hareketData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).BeginInit();
            SuspendLayout();
            // 
            // antrenmanData
            // 
            antrenmanData.AllowUserToAddRows = false;
            antrenmanData.AllowUserToDeleteRows = false;
            antrenmanData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            antrenmanData.Location = new Point(12, 41);
            antrenmanData.Name = "antrenmanData";
            antrenmanData.ReadOnly = true;
            antrenmanData.Size = new Size(421, 462);
            antrenmanData.TabIndex = 0;
            // 
            // hareketData
            // 
            hareketData.AllowUserToAddRows = false;
            hareketData.AllowUserToDeleteRows = false;
            hareketData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            hareketData.Location = new Point(887, 41);
            hareketData.Name = "hareketData";
            hareketData.ReadOnly = true;
            hareketData.Size = new Size(378, 462);
            hareketData.TabIndex = 1;
            // 
            // hareketlistesiLabel
            // 
            hareketlistesiLabel.AutoSize = true;
            hareketlistesiLabel.Location = new Point(1001, 9);
            hareketlistesiLabel.Name = "hareketlistesiLabel";
            hareketlistesiLabel.Size = new Size(159, 29);
            hareketlistesiLabel.TabIndex = 2;
            hareketlistesiLabel.Text = "Hareket Listesi";
            // 
            // antrenmanLabel
            // 
            antrenmanLabel.AutoSize = true;
            antrenmanLabel.Location = new Point(129, 9);
            antrenmanLabel.Name = "antrenmanLabel";
            antrenmanLabel.Size = new Size(195, 29);
            antrenmanLabel.TabIndex = 3;
            antrenmanLabel.Text = "Antrenman Listesi";
            // 
            // ekleButton
            // 
            ekleButton.Location = new Point(595, 41);
            ekleButton.Name = "ekleButton";
            ekleButton.Size = new Size(159, 53);
            ekleButton.TabIndex = 4;
            ekleButton.Text = "<<";
            ekleButton.UseVisualStyleBackColor = true;
            ekleButton.Click += ekleButton_Click;
            // 
            // cikarButton
            // 
            cikarButton.Location = new Point(595, 436);
            cikarButton.Name = "cikarButton";
            cikarButton.Size = new Size(159, 53);
            cikarButton.TabIndex = 5;
            cikarButton.Text = ">>";
            cikarButton.UseVisualStyleBackColor = true;
            cikarButton.Click += cikarButton_Click;
            // 
            // hareketPicture
            // 
            hareketPicture.Image = Properties.Resources.dont_have_picture;
            hareketPicture.Location = new Point(551, 121);
            hareketPicture.Name = "hareketPicture";
            hareketPicture.Size = new Size(234, 148);
            hareketPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            hareketPicture.TabIndex = 38;
            hareketPicture.TabStop = false;
            // 
            // bolgeLabel
            // 
            bolgeLabel.AutoSize = true;
            bolgeLabel.Location = new Point(621, 334);
            bolgeLabel.Name = "bolgeLabel";
            bolgeLabel.Size = new Size(80, 29);
            bolgeLabel.TabIndex = 37;
            bolgeLabel.Text = "Bölge :";
            bolgeLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // hareketadiLabel
            // 
            hareketadiLabel.AutoSize = true;
            hareketadiLabel.Location = new Point(597, 292);
            hareketadiLabel.Name = "hareketadiLabel";
            hareketadiLabel.Size = new Size(53, 29);
            hareketadiLabel.TabIndex = 33;
            hareketadiLabel.Text = "BOŞ";
            // 
            // tekrarText
            // 
            tekrarText.Location = new Point(662, 377);
            tekrarText.Name = "tekrarText";
            tekrarText.Size = new Size(164, 37);
            tekrarText.TabIndex = 39;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(466, 380);
            label1.Name = "label1";
            label1.Size = new Size(190, 29);
            label1.TabIndex = 40;
            label1.Text = "Set/Tekrar Sayısı :";
            // 
            // antrenmanAdi
            // 
            antrenmanAdi.Location = new Point(12, 518);
            antrenmanAdi.Name = "antrenmanAdi";
            antrenmanAdi.PlaceholderText = "Antrenman Adı Giriniz...";
            antrenmanAdi.Size = new Size(421, 37);
            antrenmanAdi.TabIndex = 41;
            // 
            // antrenmanSaveButton
            // 
            antrenmanSaveButton.Location = new Point(522, 502);
            antrenmanSaveButton.Name = "antrenmanSaveButton";
            antrenmanSaveButton.Size = new Size(285, 53);
            antrenmanSaveButton.TabIndex = 42;
            antrenmanSaveButton.Text = "Antrenmanı Kaydet";
            antrenmanSaveButton.UseVisualStyleBackColor = true;
            antrenmanSaveButton.Click += antrenmanSaveButton_Click;
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IDLabel.Location = new Point(597, 263);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(142, 29);
            IDLabel.TabIndex = 43;
            IDLabel.Text = "ID not visible";
            IDLabel.Visible = false;
            // 
            // aciklama
            // 
            aciklama.AutoSize = true;
            aciklama.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            aciklama.Location = new Point(963, 493);
            aciklama.Name = "aciklama";
            aciklama.Size = new Size(214, 29);
            aciklama.TabIndex = 44;
            aciklama.Text = "Aciklama not visible";
            aciklama.Visible = false;
            // 
            // resimLabel
            // 
            resimLabel.AutoSize = true;
            resimLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resimLabel.Location = new Point(963, 526);
            resimLabel.Name = "resimLabel";
            resimLabel.Size = new Size(178, 29);
            resimLabel.TabIndex = 45;
            resimLabel.Text = "resim not visible";
            resimLabel.Visible = false;
            // 
            // antrenmanolustur
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(1334, 567);
            Controls.Add(resimLabel);
            Controls.Add(aciklama);
            Controls.Add(IDLabel);
            Controls.Add(antrenmanSaveButton);
            Controls.Add(antrenmanAdi);
            Controls.Add(label1);
            Controls.Add(tekrarText);
            Controls.Add(hareketPicture);
            Controls.Add(bolgeLabel);
            Controls.Add(hareketadiLabel);
            Controls.Add(cikarButton);
            Controls.Add(ekleButton);
            Controls.Add(antrenmanLabel);
            Controls.Add(hareketlistesiLabel);
            Controls.Add(hareketData);
            Controls.Add(antrenmanData);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            Name = "antrenmanolustur";
            Text = "Antrenman Oluştur";
            FormClosed += antrenmanolustur_FormClosed;
            Load += antrenmanolustur_Load;
            ((System.ComponentModel.ISupportInitialize)antrenmanData).EndInit();
            ((System.ComponentModel.ISupportInitialize)hareketData).EndInit();
            ((System.ComponentModel.ISupportInitialize)hareketPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView antrenmanData;
        private DataGridView hareketData;
        private Label hareketlistesiLabel;
        private Label antrenmanLabel;
        private Button ekleButton;
        private Button cikarButton;
        private PictureBox hareketPicture;
        private Label bolgeLabel;
        private Label hareketadiLabel;
        private TextBox tekrarText;
        private Label label1;
        private TextBox antrenmanAdi;
        private Button antrenmanSaveButton;
        private Label IDLabel;
        private Label aciklama;
        private Label resimLabel;
    }
}