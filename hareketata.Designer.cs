namespace SportApp
{
    partial class hareketata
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(hareketata));
            haftalikprogramdata = new DataGridView();
            userlistDatagrid = new DataGridView();
            nameSurname = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            carpi = new PictureBox();
            button2 = new Button();
            IDLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)haftalikprogramdata).BeginInit();
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)carpi).BeginInit();
            SuspendLayout();
            // 
            // haftalikprogramdata
            // 
            haftalikprogramdata.AllowUserToAddRows = false;
            haftalikprogramdata.AllowUserToDeleteRows = false;
            haftalikprogramdata.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            haftalikprogramdata.Location = new Point(747, 33);
            haftalikprogramdata.Margin = new Padding(5, 6, 5, 6);
            haftalikprogramdata.Name = "haftalikprogramdata";
            haftalikprogramdata.ReadOnly = true;
            haftalikprogramdata.Size = new Size(201, 486);
            haftalikprogramdata.TabIndex = 0;
            haftalikprogramdata.Click += haftalikprogramdata_Click;
            // 
            // userlistDatagrid
            // 
            userlistDatagrid.AllowUserToAddRows = false;
            userlistDatagrid.AllowUserToDeleteRows = false;
            userlistDatagrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userlistDatagrid.Location = new Point(14, 33);
            userlistDatagrid.Margin = new Padding(5, 6, 5, 6);
            userlistDatagrid.Name = "userlistDatagrid";
            userlistDatagrid.ReadOnly = true;
            userlistDatagrid.Size = new Size(334, 486);
            userlistDatagrid.TabIndex = 1;
            userlistDatagrid.Click += userlistDatagrid_Click;
            // 
            // nameSurname
            // 
            nameSurname.AutoSize = true;
            nameSurname.Location = new Point(499, 126);
            nameSurname.Name = "nameSurname";
            nameSurname.Size = new Size(137, 29);
            nameSurname.TabIndex = 2;
            nameSurname.Text = "İsim Soyisim";
            // 
            // button1
            // 
            button1.Location = new Point(499, 312);
            button1.Name = "button1";
            button1.Size = new Size(136, 59);
            button1.TabIndex = 3;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(459, 203);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(139, 37);
            textBox1.TabIndex = 4;
            // 
            // carpi
            // 
            carpi.Image = Properties.Resources.closeButton;
            carpi.Location = new Point(613, 203);
            carpi.Name = "carpi";
            carpi.Size = new Size(34, 37);
            carpi.SizeMode = PictureBoxSizeMode.StretchImage;
            carpi.TabIndex = 5;
            carpi.TabStop = false;
            carpi.Click += carpi_Click;
            // 
            // button2
            // 
            button2.Location = new Point(389, 120);
            button2.Name = "button2";
            button2.Size = new Size(77, 40);
            button2.TabIndex = 6;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // IDLabel
            // 
            IDLabel.AutoSize = true;
            IDLabel.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IDLabel.Location = new Point(505, 75);
            IDLabel.Name = "IDLabel";
            IDLabel.Size = new Size(0, 29);
            IDLabel.TabIndex = 25;
            IDLabel.Visible = false;
            // 
            // hareketata
            // 
            AutoScaleDimensions = new SizeF(12F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 199, 33);
            ClientSize = new Size(972, 526);
            Controls.Add(IDLabel);
            Controls.Add(button2);
            Controls.Add(carpi);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(nameSurname);
            Controls.Add(userlistDatagrid);
            Controls.Add(haftalikprogramdata);
            Font = new Font("Calibri", 18F, FontStyle.Bold);
            ForeColor = Color.FromArgb(37, 43, 54);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 6, 5, 6);
            Name = "hareketata";
            Text = "Haftalık Antrenman Programı Ata";
            Load += hareketata_Load;
            ((System.ComponentModel.ISupportInitialize)haftalikprogramdata).EndInit();
            ((System.ComponentModel.ISupportInitialize)userlistDatagrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)carpi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView haftalikprogramdata;
        private DataGridView userlistDatagrid;
        private Label nameSurname;
        private Button button1;
        private TextBox textBox1;
        private PictureBox carpi;
        private Button button2;
        private Label IDLabel;
    }
}