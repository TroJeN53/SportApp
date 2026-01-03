using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SportApp
{
    public partial class hareketEkle : Form
    {
        public hareketEkle()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");
        public string resimYolu = "";
        public string secilenDosya = "";
        public string varsayilan_resim = Path.Combine(Application.StartupPath, "images", "dont_have_picture.png");

        private void fotografyukleButton_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.gif";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                secilenDosya = ofd.FileName;
                hareketPicture.ImageLocation = secilenDosya;
            }
            else
            {
                hareketPicture.ImageLocation = varsayilan_resim;
            }
        }

        private void fotografCarpi_Click(object sender, EventArgs e)
        {
            hareketPicture.ImageLocation = varsayilan_resim;

        }

        private void hareketikaydetButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hareketAdiTextbox.Text) || bolgeCombobox.Text == "Seçiniz...")
            {
                MessageBox.Show("Lütfen Hareket Adı ve Bölge Giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string hedefKlasor = Application.StartupPath + "\\images\\hareket_resimleri\\";
                if (!Directory.Exists(hedefKlasor))
                    Directory.CreateDirectory(hedefKlasor);
                if (!string.IsNullOrEmpty(secilenDosya))
                {
                    string hedefDosya = Path.Combine(hedefKlasor, Path.GetFileName(secilenDosya));
                    File.Copy(secilenDosya, hedefDosya, true);
                    resimYolu = @"images\hareket_resimleri\" + Path.GetFileName(hedefDosya);
                    conn.Open();
                    SQLiteCommand cmd = new SQLiteCommand($"insert into harekettablosu (hareketAdi,bolge,hareketAciklamasi,hareketResimi) values ('{hareketAdiTextbox.Text}','{bolgeCombobox.Text}','{hareketUygulanisiTextbox.Text}','{resimYolu}')", conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                else
                {
                    conn.Open();
                    SQLiteCommand cmd = new SQLiteCommand($"insert into harekettablosu (hareketAdi,bolge,hareketAciklamasi) values ('{hareketAdiTextbox.Text}','{bolgeCombobox.Text}','{hareketUygulanisiTextbox.Text}')", conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                hareketAdiTextbox.Text = null;
                hareketUygulanisiTextbox.Text = null;
                secilenDosya = null;
                bolgeCombobox.Text = "Seçiniz...";
                hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
                MessageBox.Show("Hareket başarıyla kaydedildi ✔", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void hareketEkle_Load(object sender, EventArgs e)
        {
            
        }
    }
}
 