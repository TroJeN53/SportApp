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
using Microsoft.Data.Sqlite;

namespace SportApp
{
    public partial class haftalikantrenman : Form
    {
        public haftalikantrenman()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");
        private void haftalikantrenman_Load(object sender, EventArgs e)
        {
            conn.Open();
            string sql = @"
            SELECT name AS Antrenman_Adi
            FROM sqlite_master
            WHERE type = 'table'
              AND name LIKE 'ant_%'
            ORDER BY name;
        ";

            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView2.DataSource = dt;
            conn.Close();
            //GEÇİÇİ TABLO YENİLEME
            conn.Open();
            SQLiteDataAdapter reader2 = new SQLiteDataAdapter("select * from gecicihaftalik", conn);
            DataTable dt2 = new DataTable();
            reader2.Fill(dt2);
            gecicihaft.DataSource = dt2;
            conn.Close();
        }

        private void ekleButton_Click(object sender, EventArgs e)
        {
            if (hareketadiLabel.Text == "BOŞ")
            {
                int hareketselected = dataGridView2.SelectedCells[0].RowIndex;
                hareketadiLabel.Text = dataGridView2.Rows[hareketselected].Cells["Antrenman_Adi"].Value.ToString().Trim();
            }
            else
            {
                int adet = 0;
                conn.Open();
                SQLiteCommand cmd =
                    new SQLiteCommand("SELECT COUNT(*) FROM gecicihaftalik", conn); // tablo adını değiştir

                adet = Convert.ToInt32(cmd.ExecuteScalar());

                conn.Close();

                if (adet >= 7)
                {
                    MessageBox.Show("7’den fazla öge eklenemez.");
                    return;
                }
                else
                {
                    conn.Open();
                    SQLiteCommand cmd31 = new SQLiteCommand($"insert into gecicihaftalik (antrenmanAdi) values ('{hareketadiLabel.Text}')", conn);
                    cmd31.ExecuteNonQuery();
                    conn.Close();
                    conn.Open();
                    SQLiteDataAdapter reader2 = new SQLiteDataAdapter("select * from gecicihaftalik", conn);
                    DataTable dt2 = new DataTable();
                    reader2.Fill(dt2);
                    gecicihaft.DataSource = dt2;
                    conn.Close();
                    hareketadiLabel.Text = "BOŞ";
                }
            }
        }

        private void haftalikantrenman_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Open();
            SQLiteCommand cmd31 = new SQLiteCommand("delete from gecicihaftalik", conn);
            cmd31.ExecuteNonQuery();
            conn.Close();
        }

        private void cikarButton_Click(object sender, EventArgs e)
        {
            if (hareketadiLabel.Text != "BOŞ")
            {
                hareketadiLabel.Text = "BOŞ";
            }
            else
            {
                int geciciselected = gecicihaft.SelectedCells[0].RowIndex;
                hareketadiLabel.Text = gecicihaft.Rows[geciciselected].Cells["AntrenmanAdi"].Value.ToString().Trim();
                conn.Open();
                SQLiteCommand cmddel = new SQLiteCommand($"delete from geciciantrenman where Antrenman_Adi='{hareketadiLabel.Text}", conn);
                cmddel.ExecuteNonQuery();
                conn.Close();
                conn.Open();
                SQLiteDataAdapter reader2 = new SQLiteDataAdapter("select * from gecicihaftalik", conn);
                DataTable dt2 = new DataTable();
                reader2.Fill(dt2);
                gecicihaft.DataSource = dt2;
                conn.Close();
            }
        }

        private void antrenmanAdi_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void antrenmanSaveButton_Click(object sender, EventArgs e)
        {
            string yeniTablo = antrenmanAdi.Text.Trim();

            if (string.IsNullOrEmpty(yeniTablo))
            {
                MessageBox.Show("Tablo adı boş olamaz");
                return;
            }

            // ant_ prefix zorunlu olsun
            if (!yeniTablo.StartsWith("haft_"))
                yeniTablo = "haft_" + yeniTablo;

            conn.Open();

            // tablo var mı kontrol
            SQLiteCommand kontrolCmd = new SQLiteCommand($@"
        SELECT COUNT(*) 
        FROM sqlite_master 
        WHERE type='table' AND name='{yeniTablo}'
    ", conn);

            int varMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

            if (varMi > 0)
            {
                MessageBox.Show("Bu isimde tablo zaten var");
                conn.Close();
                return;
            }

            // yeni tablo
            SQLiteCommand createCmd = new SQLiteCommand($@"
        CREATE TABLE [{yeniTablo}] (
            antrenmanAdi TEXT NOT NULL
        );
    ", conn);

            createCmd.ExecuteNonQuery();

            // gecicihaftalik -> yeni tablo
            SQLiteCommand copyCmd = new SQLiteCommand($@"
        INSERT INTO [{yeniTablo}] (antrenmanAdi)
        SELECT antrenmanAdi FROM gecicihaftalik;
    ", conn);

            copyCmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Haftalık antrenman kaydedildi");

            antrenmanAdi.Clear();
            conn.Open();
            SQLiteCommand cmd31 = new SQLiteCommand("delete from gecicihaftalik", conn);
            cmd31.ExecuteNonQuery();
            conn.Close();
            //GEÇİÇİ TABLO YENİLEME
            conn.Open();
            SQLiteDataAdapter reader2 = new SQLiteDataAdapter("select * from gecicihaftalik", conn);
            DataTable dt2 = new DataTable();
            reader2.Fill(dt2);
            gecicihaft.DataSource = dt2;
            conn.Close();
        }

        private void gecicihaft_Click(object sender, EventArgs e)
        {

        }
    }
}


