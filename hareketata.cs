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

namespace SportApp
{
    public partial class hareketata : Form
    {
        public hareketata()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");
        private void hareketata_Load(object sender, EventArgs e)
        {
            conn.Open();
            string sql = @"
            SELECT name AS Haftalık_Antrenman_Adı
            FROM sqlite_master
            WHERE type = 'table'
              AND name LIKE 'haft_%'
            ORDER BY name;
        ";

            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            haftalikprogramdata.DataSource = dt;
            conn.Close();
            conn.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,name,surname,currentlyProgram from usersData", conn);
            DataTable dt1 = new DataTable();
            reader.Fill(dt1);
            userlistDatagrid.DataSource = dt1;
            conn.Close();
        }

        private void userlistDatagrid_Click(object sender, EventArgs e)
        {
            int selected = userlistDatagrid.SelectedCells[0].RowIndex;
            IDLabel.Text = userlistDatagrid.Rows[selected].Cells[0].Value.ToString().Trim();
            nameSurname.Text = userlistDatagrid.Rows[selected].Cells[1].Value.ToString().Trim() + " " + userlistDatagrid.Rows[selected].Cells[2].Value.ToString().Trim();
            textBox1.Text = userlistDatagrid.Rows[selected].Cells[3].Value.ToString().Trim();
        }

        private void haftalikprogramdata_Click(object sender, EventArgs e)
        {
            int selected = haftalikprogramdata.SelectedCells[0].RowIndex;
            textBox1.Text = haftalikprogramdata.Rows[selected].Cells[0].Value.ToString().Trim();
        }

        private void carpi_Click(object sender, EventArgs e)
        {
            textBox1.Text = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            nameSurname.Text = null;
            IDLabel.Text = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(IDLabel.Text))
            {
                MessageBox.Show("Lütfen Gerekli Tüm Seçimleri Yapın!!!","BİAT EDİYORUM",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            else 
            {
                conn.Open();
                SQLiteCommand cmd31 = new SQLiteCommand($"update usersData set currentlyProgram='{textBox1.Text}' where id={IDLabel.Text}",conn);
                cmd31.ExecuteNonQuery();
                conn.Close();
                conn.Open();
                SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,name,surname,currentlyProgram from usersData", conn);
                DataTable dt1 = new DataTable();
                reader.Fill(dt1);
                userlistDatagrid.DataSource = dt1;
                conn.Close();
                nameSurname.Text = null;
                IDLabel.Text = null;
                textBox1.Text=null;
                MessageBox.Show("Haftalık Program Başarıyla Üyeye Atandı", "TMM KNK", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
