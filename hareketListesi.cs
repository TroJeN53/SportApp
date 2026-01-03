using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace SportApp
{
    public partial class hareketListesi : Form
    {
        public hareketListesi()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");
        public string resimYolu = "";
        public string varsayilan_resim = Path.Combine(Application.StartupPath, "images", "dont_have_picture.png");
        public string secilenDosya = "";

        private void hareketListesi_Load(object sender, EventArgs e)
        {
            conn.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,hareketAdi,bolge,hareketAciklamasi,hareketResimi from harekettablosu", conn);
            DataTable dt = new DataTable();
            reader.Fill(dt);
            userlistDatagrid.DataSource = dt;
            conn.Close();
        }

        private void userlistDatagrid_Click(object sender, EventArgs e)
        {
            int selected = userlistDatagrid.SelectedCells[0].RowIndex;
            IDLabel.Text = userlistDatagrid.Rows[selected].Cells[0].Value.ToString().Trim();
            hareketAdiText.Text = userlistDatagrid.Rows[selected].Cells[1].Value.ToString().Trim();
            bolgeCombobox.Text = userlistDatagrid.Rows[selected].Cells[2].Value.ToString().Trim();
            hareketUygulanisiTextbox.Text = userlistDatagrid.Rows[selected].Cells[3].Value.ToString().Trim();
            string yol = userlistDatagrid.CurrentRow.Cells["hareketResimi"].Value.ToString();
            if (!string.IsNullOrEmpty(yol))
            {
                hareketPicture.Image = Image.FromFile(yol);
            }
            else
            {
                hareketPicture.Image = Image.FromFile("images/dont_have_picture.png");
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,hareketAdi,bolge,hareketAciklamasi,hareketResimi from harekettablosu", conn);
            DataTable dt = new DataTable();
            reader.Fill(dt);
            userlistDatagrid.DataSource = dt;
            conn.Close();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand($"delete from harekettablosu where id={IDLabel.Text}", conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Hareket Silindi!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            conn.Close();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            string hedefKlasor = Application.StartupPath + "\\images\\hareket_resimleri\\";
            if (!Directory.Exists(hedefKlasor))
                Directory.CreateDirectory(hedefKlasor);

            // Datagrid'deki mevcut resim yolu
            string mevcutResimYolu = userlistDatagrid.CurrentRow
                                        .Cells["hareketResimi"].Value?.ToString();

            if (!string.IsNullOrEmpty(secilenDosya))
            {
                string secilenDosyaAdi = Path.GetFileName(secilenDosya);
                string mevcutDosyaAdi = Path.GetFileName(mevcutResimYolu);

                // SADECE FARKLIYSA KOPYALA
                if (secilenDosyaAdi != mevcutDosyaAdi)
                {
                    string hedefDosya = Path.Combine(hedefKlasor, secilenDosyaAdi);
                    File.Copy(secilenDosya, hedefDosya, true);

                    resimYolu = @"images\hareket_resimleri\" + secilenDosyaAdi;

                    conn.Open();
                    SQLiteCommand cmd = new SQLiteCommand(
                        $"update harekettablosu set hareketAdi='{hareketAdiText.Text}' , bolge='{bolgeCombobox.Text}' , hareketAciklamasi='{hareketUygulanisiTextbox.Text}', hareketResimi='{resimYolu}' where id={IDLabel.Text}",
                        conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                else
                {
                    // Resim aynıysa → resme dokunma
                    conn.Open();
                    SQLiteCommand cmd = new SQLiteCommand(
                        $"update harekettablosu set hareketAdi='{hareketAdiText.Text}' , bolge='{bolgeCombobox.Text}' , hareketAciklamasi='{hareketUygulanisiTextbox.Text}' where id={IDLabel.Text}",
                        conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }
            else
            {
                // Yeni resim seçilmediyse
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand(
                    $"update harekettablosu set hareketAdi='{hareketAdiText.Text}' , bolge='{bolgeCombobox.Text}' , hareketAciklamasi='{hareketUygulanisiTextbox.Text}' where id={IDLabel.Text}",
                    conn);
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            // Form temizleme
            hareketAdiText.Text = "";
            bolgeCombobox.Text = "";
            hareketUygulanisiTextbox.Text = "";
            hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
        }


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

        private void hareketUygulanisiLabel_Click(object sender, EventArgs e)
        {

        }
    }
}

