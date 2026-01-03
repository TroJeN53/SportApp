using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace SportApp
{
    public partial class antrenmanolustur : Form
    {
        public antrenmanolustur()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");

        private void antrenmanolustur_Load(object sender, EventArgs e)
        {
            //HAREKET TABLOSU YENİLEME
            conn.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select * from harekettablosu", conn);
            DataTable dt = new DataTable();
            reader.Fill(dt);
            hareketData.DataSource = dt;
            conn.Close();
            //GEÇİÇİ TABLO YENİLEME
            conn.Open();
            SQLiteDataAdapter reader2 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
            DataTable dt2 = new DataTable();
            reader2.Fill(dt2);
            antrenmanData.DataSource = dt2;
            conn.Close();
        }

        private void ekleButton_Click(object sender, EventArgs e)
        {
            string resim;
            if (hareketadiLabel.Text == "BOŞ")
            {
                int hareketselected = hareketData.SelectedCells[0].RowIndex;
                IDLabel.Text = hareketData.Rows[hareketselected].Cells[0].Value.ToString().Trim();
                hareketadiLabel.Text = hareketData.Rows[hareketselected].Cells[1].Value.ToString().Trim();
                bolgeLabel.Text = hareketData.Rows[hareketselected].Cells[2].Value.ToString().Trim();
                aciklama.Text = hareketData.Rows[hareketselected].Cells[3].Value.ToString().Trim();
                resimLabel.Text = hareketData.Rows[hareketselected].Cells["hareketResimi"].Value.ToString().Trim();
                hareketPicture.ImageLocation = hareketData.Rows[hareketselected].Cells["hareketResimi"].Value.ToString().Trim();
            }
            else
            {
                conn.Open();
                SQLiteCommand cmd = new SQLiteCommand($"select id from geciciantrenman where id='{IDLabel.Text}'", conn);
                SQLiteDataReader readers = cmd.ExecuteReader();
                if (readers.Read())
                {
                    readers.Close();
                    conn.Close();
                    conn.Open();
                    SQLiteCommand cmd2 = new SQLiteCommand($"update geciciantrenman set tekrarSayisi='{tekrarText.Text}' where id={IDLabel.Text}", conn);
                    cmd2.ExecuteNonQuery();
                    conn.Close();
                    IDLabel.Text = null;
                    hareketadiLabel.Text = "BOŞ";
                    bolgeLabel.Text = "Bölge";
                    aciklama.Text = null;
                    resimLabel.Text = null;
                    tekrarText.Text = null;
                    hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
                    //GEÇİÇİ TABLO YENİLEME
                    conn.Open();
                    SQLiteDataAdapter reader3 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
                    DataTable dt2 = new DataTable();
                    reader3.Fill(dt2);
                    antrenmanData.DataSource = dt2;
                    conn.Close();
                }
                else
                {
                    readers.Close();
                    conn.Close();
                    conn.Open();
                    SQLiteCommand cmd3 = new SQLiteCommand($"insert into geciciantrenman (id,hareketAdi,bolge,hareketAciklamasi,hareketResimi,tekrarSayisi) values ({IDLabel.Text},'{hareketadiLabel.Text}','{bolgeLabel.Text}','{aciklama.Text}','{resimLabel.Text}','{tekrarText.Text}')", conn);
                    cmd3.ExecuteNonQuery();
                    conn.Close();
                    //GEÇİÇİ TABLO YENİLEME
                    conn.Open();
                    SQLiteDataAdapter reader3 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
                    DataTable dt2 = new DataTable();
                    reader3.Fill(dt2);
                    antrenmanData.DataSource = dt2;
                    conn.Close();
                    IDLabel.Text = null;
                    hareketadiLabel.Text = "BOŞ";
                    bolgeLabel.Text = "Bölge";
                    aciklama.Text = null;
                    resimLabel.Text = null;
                    tekrarText.Text = null;
                    hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
                }

            }
        }

        private void cikarButton_Click(object sender, EventArgs e)
        {

            if (hareketadiLabel.Text != "BOŞ")
            {
                IDLabel.Text = null;
                hareketadiLabel.Text = "BOŞ";
                bolgeLabel.Text = "Bölge";
                aciklama.Text = null;
                resimLabel.Text = null;
                tekrarText.Text = null;
                hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
                //GEÇİÇİ TABLO YENİLEME
                conn.Open();
                SQLiteDataAdapter reader3 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
                DataTable dt2 = new DataTable();
                reader3.Fill(dt2);
                antrenmanData.DataSource = dt2;
                conn.Close();
            }
            else
            {
                int antselected = antrenmanData.SelectedCells[0].RowIndex;
                IDLabel.Text = antrenmanData.Rows[antselected].Cells[0].Value.ToString().Trim();
                hareketadiLabel.Text = antrenmanData.Rows[antselected].Cells[1].Value.ToString().Trim();
                bolgeLabel.Text = antrenmanData.Rows[antselected].Cells[2].Value.ToString().Trim();
                aciklama.Text = antrenmanData.Rows[antselected].Cells[3].Value.ToString().Trim();
                resimLabel.Text = antrenmanData.Rows[antselected].Cells["hareketResimi"].Value.ToString().Trim();
                hareketPicture.ImageLocation = antrenmanData.Rows[antselected].Cells["hareketResimi"].Value.ToString().Trim();
                conn.Open();
                SQLiteCommand cmddel = new SQLiteCommand($"delete from geciciantrenman where id={IDLabel.Text}", conn);
                cmddel.ExecuteNonQuery();
                conn.Close();
                //GEÇİÇİ TABLO YENİLEME
                conn.Open();
                SQLiteDataAdapter reader3 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
                DataTable dt2 = new DataTable();
                reader3.Fill(dt2);
                antrenmanData.DataSource = dt2;
                conn.Close();
            }
        }

        private void antrenmanolustur_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Open();
            SQLiteCommand cmd31 = new SQLiteCommand("delete from geciciantrenman", conn);
            cmd31.ExecuteNonQuery();
            conn.Close();
        }

        private void antrenmanSaveButton_Click(object sender, EventArgs e)
        {
            string yeniTabloAdi ="ant_"+ antrenmanAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniTabloAdi))
                return;

            conn.Open();

            // TABLO VAR MI KONTROL
            SQLiteCommand kontrolCmd = new SQLiteCommand(
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{yeniTabloAdi}'",
                conn);

            int tabloVarMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

            if (tabloVarMi > 0)
            {
                MessageBox.Show("Bu isimde bir tablo zaten var.");
                conn.Close();
                return;
            }

            // TABLOYU OLUŞTUR
            SQLiteCommand createCmd = new SQLiteCommand($@"
    CREATE TABLE {yeniTabloAdi} (
        id INTEGER,
        hareketAdi TEXT,
        bolge TEXT,
        hareketAciklamasi TEXT,
        hareketResimi TEXT,
        tekrarSayisi TEXT
    );", conn);

            createCmd.ExecuteNonQuery();

            // VERİLERİ KOPYALA
            SQLiteCommand copyCmd = new SQLiteCommand($@"
    INSERT INTO {yeniTabloAdi}
    (id, hareketAdi, bolge, hareketAciklamasi, hareketResimi, tekrarSayisi)
    SELECT
    id, hareketAdi, bolge, hareketAciklamasi, hareketResimi, tekrarSayisi
    FROM geciciantrenman;", conn);

            copyCmd.ExecuteNonQuery();
            MessageBox.Show("Antrenman listesi başarıyla oluşturuldu", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            conn.Close();
            conn.Open();
            SQLiteCommand cmd31 = new SQLiteCommand("delete from geciciantrenman", conn);
            cmd31.ExecuteNonQuery();
            conn.Close();
            //GEÇİÇİ TABLO YENİLEME
            conn.Open();
            SQLiteDataAdapter reader3 = new SQLiteDataAdapter("select * from geciciantrenman", conn);
            DataTable dt2 = new DataTable();
            reader3.Fill(dt2);
            antrenmanData.DataSource = dt2;
            conn.Close();
            IDLabel.Text = null;
            hareketadiLabel.Text = "BOŞ";
            bolgeLabel.Text = "Bölge";
            aciklama.Text = null;
            resimLabel.Text = null;
            tekrarText.Text = null;
            hareketPicture.Image = SportApp.Properties.Resources.dont_have_picture;
        }
    }
}
