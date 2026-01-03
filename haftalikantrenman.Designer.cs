namespace SportApp
{
    partial class haftalikantrenman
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(haftalikantrenman));
            gecicihaft = new DataGridView();
            dataGridView2 = new DataGridView();
            ekleButton = new Button();
            cikarButton = new Button();
            hareketadiLabel = new Label();
            label1 = new Label();
            antrenmanSaveButton = new Button();
            antrenmanAdi = new TextBox();
            ((System.ComponentModel.ISupportInitialize)gecicihaft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // gecicihaft
            // 
            gecicihaft.AllowUserToAddRows = false;
            gecicihaft.AllowUserToDeleteRows = false;
            gecicihaft.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gecicihaft.Location = new Point(12, 12);
            gecicihaft.Name = "gecicihaft";
            gecicihaft.ReadOnly = true;
            gecicihaft.Size = new Size(330, 503);
            gecicihaft.TabIndex = 0;
            gecicihaft.Click += gecicihaft_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(685, 12);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.Size = new Size(265, 503);
            dataGridView2.TabIndex = 1;
            // 
            // ekleButton
            // 
            ekleButton.Location = new Point(432, 12);
            ekleButton.Name = "ekleButton";
            ekleButton.Size = new Size(159, 53);
            ekleButton.TabIndex = 5;
            ekleButton.Text = "<<";
            ekleButton.UseVisualStyleBackColor = true;
            ekleButton.Click += ekleButton_Click;
            // 
            // cikarButton
            // 
            cikarButton.Location = new Point(432, 444);
            cikarButton.Name = "cikarButton";
            cikarButton.Size = new Size(159, 53);
            cikarButton.TabIndex = 6;
            cikarButton.Text = ">>";
            cikarButton.UseVisualStyleBackColor = true;
            cikarButton.Click += cikarButton_Click;
            // 
            // hareketadiLabel
            // 
            hareketadiLabel.AutoSize = true;
            hareketadiLabel.Location = new Point(485, 284);
            hareketadiLabel.Name = "hareketadiLabel";
            hareketadiLabel.Size = new Size(53, 29);
            hareketadiLabel.TabIndex = 34;
            hareketadiLabel.Text = "BOŞ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(432, 220);
            label1.Name = "label1";
            label1.Size = new Size(167, 29);
            label1.TabIndex = 35;
            label1.Text = "Antrenman Adı";
            // 
            // antrenmanSaveButton
            // 
            antrenmanSaveButton.Location = new Point(371, 513);
            antrenmanSaveButton.Name = "antrenmanSaveButton";
            antrenmanSaveButton.Size = new Size(285, 42);
            antrenmanSaveButton.TabIndex = 43;
            antrenmanSaveButton.Text = "Antrenmanı Kaydet";
            antrenmanSaveButton.UseVisualStyleBackColor = true;
            antrenmanSaveButton.Click += antrenmanSaveButton_Click;
            // 
            // antrenmanAdi
            // 
            antrenmanAdi.Location = new Point(12, 521);
            antrenmanAdi.Name = "antrenmanAdi";
            antrenmanAdi.PlaceholderText = "Antrenman Adı Giriniz...";
            antrenmanAdi.Size = new Size(330, 37);
            antrenmanAdi.TabIndex = 44;
            antrenmanAdi.KeyDown += antrenmanAdi_KeyDown;
            // 
            // haftalikantrenman
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(987, 567);
            Controls.Add(antrenmanAdi);
            Controls.Add(antrenmanSaveButton);
            Controls.Add(label1);
            Controls.Add(hareketadiLabel);
            Controls.Add(cikarButton);
            Controls.Add(ekleButton);
            Controls.Add(dataGridView2);
            Controls.Add(gecicihaft);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            Name = "haftalikantrenman";
            Text = "Haftalık Antrenman Programı Oluştur";
            FormClosed += haftalikantrenman_FormClosed;
            Load += haftalikantrenman_Load;
            ((System.ComponentModel.ISupportInitialize)gecicihaft).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gecicihaft;
        private DataGridView dataGridView2;
        private Button ekleButton;
        private Button cikarButton;
        private Label hareketadiLabel;
        private Label label1;
        private Button antrenmanSaveButton;
        private TextBox antrenmanAdi;
    }
}