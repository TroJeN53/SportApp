namespace SportApp
{
    partial class mainScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mainScreen));
            pictureBox1 = new PictureBox();
            headPanel = new Panel();
            label4 = new Label();
            label3 = new Label();
            kalanhakLabel = new Label();
            yonetimPaneli = new MenuStrip();
            uyelerItem = new ToolStripMenuItem();
            kullanıcıEkleToolStripMenuItem = new ToolStripMenuItem();
            üyeListesiToolStripMenuItem = new ToolStripMenuItem();
            girişPaneliToolStripMenuItem = new ToolStripMenuItem();
            programToolStripMenuItem = new ToolStripMenuItem();
            antrenmanProgramıToolStripMenuItem = new ToolStripMenuItem();
            antrenmanProgramToolStripMenuItem = new ToolStripMenuItem();
            haftalıkAntrenmanProgramıToolStripMenuItem = new ToolStripMenuItem();
            diyetProgramıToolStripMenuItem = new ToolStripMenuItem();
            hareketEkleToolStripMenuItem = new ToolStripMenuItem();
            hareketListesiToolStripMenuItem = new ToolStripMenuItem();
            currentlyNameLabel = new Label();
            title_label = new Label();
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            currentDay = new Label();
            antrenmanGroup = new GroupBox();
            dataGridView1 = new DataGridView();
            diyetGroup = new GroupBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            headPanel.SuspendLayout();
            yonetimPaneli.SuspendLayout();
            antrenmanGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            diyetGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(186, 146);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // headPanel
            // 
            headPanel.AutoScroll = true;
            headPanel.AutoSize = true;
            headPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            headPanel.BackColor = Color.FromArgb(216, 169, 10);
            headPanel.Controls.Add(label4);
            headPanel.Controls.Add(label3);
            headPanel.Controls.Add(kalanhakLabel);
            headPanel.Controls.Add(yonetimPaneli);
            headPanel.Controls.Add(currentlyNameLabel);
            headPanel.Controls.Add(title_label);
            headPanel.Controls.Add(pictureBox1);
            headPanel.Dock = DockStyle.Top;
            headPanel.Location = new Point(0, 0);
            headPanel.Name = "headPanel";
            headPanel.Size = new Size(1264, 208);
            headPanel.TabIndex = 2;
            headPanel.Paint += headPanel_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS Gothic", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(1068, 113);
            label4.Name = "label4";
            label4.Size = new Size(88, 16);
            label4.TabIndex = 9;
            label4.Text = "Çıkış Yap";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS Gothic", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(192, 0, 0);
            label3.Location = new Point(1052, 81);
            label3.Name = "label3";
            label3.Size = new Size(124, 16);
            label3.TabIndex = 8;
            label3.Text = "Oturumu Kapat";
            label3.Click += label3_Click;
            // 
            // kalanhakLabel
            // 
            kalanhakLabel.AutoSize = true;
            kalanhakLabel.Font = new Font("MS Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            kalanhakLabel.Location = new Point(696, 46);
            kalanhakLabel.Name = "kalanhakLabel";
            kalanhakLabel.Size = new Size(142, 21);
            kalanhakLabel.TabIndex = 7;
            kalanhakLabel.Text = "Kalan Hak :";
            kalanhakLabel.Visible = false;
            // 
            // yonetimPaneli
            // 
            yonetimPaneli.Items.AddRange(new ToolStripItem[] { uyelerItem, girişPaneliToolStripMenuItem, programToolStripMenuItem });
            yonetimPaneli.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            yonetimPaneli.Location = new Point(0, 0);
            yonetimPaneli.Name = "yonetimPaneli";
            yonetimPaneli.Size = new Size(1264, 24);
            yonetimPaneli.TabIndex = 1;
            yonetimPaneli.Text = "Yönetim Paneli";
            yonetimPaneli.Visible = false;
            // 
            // uyelerItem
            // 
            uyelerItem.DropDownItems.AddRange(new ToolStripItem[] { kullanıcıEkleToolStripMenuItem, üyeListesiToolStripMenuItem });
            uyelerItem.Name = "uyelerItem";
            uyelerItem.Size = new Size(52, 20);
            uyelerItem.Text = "Üyeler";
            // 
            // kullanıcıEkleToolStripMenuItem
            // 
            kullanıcıEkleToolStripMenuItem.Name = "kullanıcıEkleToolStripMenuItem";
            kullanıcıEkleToolStripMenuItem.Size = new Size(129, 22);
            kullanıcıEkleToolStripMenuItem.Text = "Üye Ekle";
            kullanıcıEkleToolStripMenuItem.Click += kullanıcıEkleToolStripMenuItem_Click;
            // 
            // üyeListesiToolStripMenuItem
            // 
            üyeListesiToolStripMenuItem.Name = "üyeListesiToolStripMenuItem";
            üyeListesiToolStripMenuItem.Size = new Size(129, 22);
            üyeListesiToolStripMenuItem.Text = "Üye Listesi";
            üyeListesiToolStripMenuItem.Click += üyeListesiToolStripMenuItem_Click;
            // 
            // girişPaneliToolStripMenuItem
            // 
            girişPaneliToolStripMenuItem.Name = "girişPaneliToolStripMenuItem";
            girişPaneliToolStripMenuItem.Size = new Size(77, 20);
            girişPaneliToolStripMenuItem.Text = "Giriş Paneli";
            girişPaneliToolStripMenuItem.Click += girişPaneliToolStripMenuItem_Click;
            // 
            // programToolStripMenuItem
            // 
            programToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { antrenmanProgramıToolStripMenuItem, antrenmanProgramToolStripMenuItem, haftalıkAntrenmanProgramıToolStripMenuItem, diyetProgramıToolStripMenuItem, hareketEkleToolStripMenuItem, hareketListesiToolStripMenuItem });
            programToolStripMenuItem.Name = "programToolStripMenuItem";
            programToolStripMenuItem.Size = new Size(131, 20);
            programToolStripMenuItem.Text = "Antrenman Programı";
            programToolStripMenuItem.Click += programToolStripMenuItem_Click;
            // 
            // antrenmanProgramıToolStripMenuItem
            // 
            antrenmanProgramıToolStripMenuItem.Name = "antrenmanProgramıToolStripMenuItem";
            antrenmanProgramıToolStripMenuItem.Size = new Size(272, 22);
            antrenmanProgramıToolStripMenuItem.Text = "Antrenman Programı Oluştur";
            antrenmanProgramıToolStripMenuItem.Click += antrenmanProgramıToolStripMenuItem_Click;
            // 
            // antrenmanProgramToolStripMenuItem
            // 
            antrenmanProgramToolStripMenuItem.Name = "antrenmanProgramToolStripMenuItem";
            antrenmanProgramToolStripMenuItem.Size = new Size(272, 22);
            antrenmanProgramToolStripMenuItem.Text = "Haftalık Antrenman Programı Ata";
            antrenmanProgramToolStripMenuItem.Click += antrenmanProgramToolStripMenuItem_Click;
            // 
            // haftalıkAntrenmanProgramıToolStripMenuItem
            // 
            haftalıkAntrenmanProgramıToolStripMenuItem.Name = "haftalıkAntrenmanProgramıToolStripMenuItem";
            haftalıkAntrenmanProgramıToolStripMenuItem.Size = new Size(272, 22);
            haftalıkAntrenmanProgramıToolStripMenuItem.Text = "Haftalık Antrenman Programı Oluştur";
            haftalıkAntrenmanProgramıToolStripMenuItem.Click += haftalıkAntrenmanProgramıToolStripMenuItem_Click;
            // 
            // diyetProgramıToolStripMenuItem
            // 
            diyetProgramıToolStripMenuItem.Name = "diyetProgramıToolStripMenuItem";
            diyetProgramıToolStripMenuItem.Size = new Size(272, 22);
            diyetProgramıToolStripMenuItem.Text = "Diyet Programı Oluştur";
            // 
            // hareketEkleToolStripMenuItem
            // 
            hareketEkleToolStripMenuItem.Name = "hareketEkleToolStripMenuItem";
            hareketEkleToolStripMenuItem.Size = new Size(272, 22);
            hareketEkleToolStripMenuItem.Text = "Hareket Ekle";
            hareketEkleToolStripMenuItem.Click += hareketEkleToolStripMenuItem_Click;
            // 
            // hareketListesiToolStripMenuItem
            // 
            hareketListesiToolStripMenuItem.Name = "hareketListesiToolStripMenuItem";
            hareketListesiToolStripMenuItem.Size = new Size(272, 22);
            hareketListesiToolStripMenuItem.Text = "Hareket Listesi";
            hareketListesiToolStripMenuItem.Click += hareketListesiToolStripMenuItem_Click;
            // 
            // currentlyNameLabel
            // 
            currentlyNameLabel.AutoSize = true;
            currentlyNameLabel.Font = new Font("MS Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            currentlyNameLabel.Location = new Point(1010, 46);
            currentlyNameLabel.Name = "currentlyNameLabel";
            currentlyNameLabel.Size = new Size(166, 21);
            currentlyNameLabel.TabIndex = 5;
            currentlyNameLabel.Text = "currentlyName";
            // 
            // title_label
            // 
            title_label.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            title_label.AutoSize = true;
            title_label.Font = new Font("Engravers MT", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            title_label.Location = new Point(204, 81);
            title_label.Name = "title_label";
            title_label.Size = new Size(261, 37);
            title_label.TabIndex = 3;
            title_label.Text = "Sport App";
            title_label.Click += title_label_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 219, 77);
            panel1.Location = new Point(0, 206);
            panel1.Name = "panel1";
            panel1.Size = new Size(1264, 10);
            panel1.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Location = new Point(944, 223);
            button1.Name = "button1";
            button1.Size = new Size(308, 88);
            button1.TabIndex = 3;
            button1.Text = "Antrenman Programımı Göster";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Location = new Point(944, 333);
            button2.Name = "button2";
            button2.Size = new Size(308, 88);
            button2.TabIndex = 4;
            button2.Text = "Diyet Programımı Göster";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // currentDay
            // 
            currentDay.AutoSize = true;
            currentDay.Font = new Font("Calibri", 36F, FontStyle.Bold);
            currentDay.Location = new Point(39, 252);
            currentDay.Name = "currentDay";
            currentDay.Size = new Size(247, 59);
            currentDay.TabIndex = 5;
            currentDay.Text = "currentDay";
            // 
            // antrenmanGroup
            // 
            antrenmanGroup.Controls.Add(dataGridView1);
            antrenmanGroup.Location = new Point(39, 321);
            antrenmanGroup.Name = "antrenmanGroup";
            antrenmanGroup.Size = new Size(881, 331);
            antrenmanGroup.TabIndex = 6;
            antrenmanGroup.TabStop = false;
            antrenmanGroup.Text = "Antrenman Programı";
            antrenmanGroup.Visible = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(839, 278);
            dataGridView1.TabIndex = 0;
            // 
            // diyetGroup
            // 
            diyetGroup.Controls.Add(pictureBox2);
            diyetGroup.Location = new Point(39, 321);
            diyetGroup.Name = "diyetGroup";
            diyetGroup.Size = new Size(881, 331);
            diyetGroup.TabIndex = 7;
            diyetGroup.TabStop = false;
            diyetGroup.Text = "Diyet Programı";
            diyetGroup.Visible = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.diyet;
            pictureBox2.Location = new Point(36, 22);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(839, 292);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // mainScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1264, 681);
            Controls.Add(diyetGroup);
            Controls.Add(antrenmanGroup);
            Controls.Add(panel1);
            Controls.Add(currentDay);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(headPanel);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = yonetimPaneli;
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(1280, 720);
            Name = "mainScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sport App";
            FormClosing += mainScreen_FormClosing;
            Load += mainScreen_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            headPanel.ResumeLayout(false);
            headPanel.PerformLayout();
            yonetimPaneli.ResumeLayout(false);
            yonetimPaneli.PerformLayout();
            antrenmanGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            diyetGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private Panel headPanel;
        private Label title_label;
        private MenuStrip yonetimPaneli;
        private ToolStripMenuItem uyelerItem;
        private ToolStripMenuItem kullanıcıEkleToolStripMenuItem;
        private Label currentlyNameLabel;
        private ToolStripMenuItem üyeListesiToolStripMenuItem;
        private ToolStripMenuItem girişPaneliToolStripMenuItem;
        private ToolStripMenuItem programToolStripMenuItem;
        private ToolStripMenuItem antrenmanProgramıToolStripMenuItem;
        private ToolStripMenuItem diyetProgramıToolStripMenuItem;
        private Label label4;
        private Label label3;
        private Label kalanhakLabel;
        private Button button1;
        private Button button2;
        private Panel panel1;
        private Label currentDay;
        private ToolStripMenuItem hareketEkleToolStripMenuItem;
        private ToolStripMenuItem hareketListesiToolStripMenuItem;
        private GroupBox antrenmanGroup;
        private DataGridView dataGridView1;
        private ToolStripMenuItem haftalıkAntrenmanProgramıToolStripMenuItem;
        private ToolStripMenuItem antrenmanProgramToolStripMenuItem;
        private GroupBox diyetGroup;
        private PictureBox pictureBox2;
    }
}