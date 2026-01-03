using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SportApp
{
    public partial class mainScreen : Form
    {
        public mainScreen()
        {
            InitializeComponent();
        }
        public int id, permission;
        SqliteConnection conn = new SqliteConnection("Data Source=SportApp-Database.db;");
        SQLiteConnection conn1 = new SQLiteConnection("Data Source=SportApp-Database.db;");
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
    IntPtr hwnd,
    int attr,
    ref int attrValue,
    int attrSize
);
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void title_label_Click(object sender, EventArgs e)
        {
            // Buraya tıklanınca yapılacak kod
        }

        private void mainScreen_Load(object sender, EventArgs e)
        {
            int color = ColorTranslator.ToWin32(Color.MidnightBlue);
            DwmSetWindowAttribute(this.Handle, 35, ref color, sizeof(int));
            DateTime bugün = DateTime.Today;
            currentDay.Text = bugün.DayOfWeek.ToString();
            string permission = "";
            DateTime simdi = DateTime.Today;
            conn.Open();
            SqliteCommand cmd = new SqliteCommand($"select * from usersData where id={id}", conn);
            SqliteDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string isimSoyisim = reader.GetString(3).Trim() + " " + reader.GetString(4).Trim();
                permission = reader.GetString(5).Trim();
                currentlyNameLabel.Text = isimSoyisim;
                if (!reader.IsDBNull(7))
                {
                    kalanhakLabel.Visible = true;
                    DateTime veritabaniTarih = DateTime.Parse(reader.GetString(7));
                    int kalanGun = (veritabaniTarih.Date - DateTime.Today.Date).Days;
                    kalanhakLabel.Text = "Kalan Hak :" + Convert.ToString(kalanGun) + " Gün";
                }
            }
            if (permission == "1" || permission == "2")
            {
                yonetimPaneli.Visible = true;
                if (permission == "2")
                {
                    uyelerItem.Visible = false;
                }
            }


            //ANTRENMAN LİSTESİ GÖRÜNTÜLEME KODLARI
            if (!reader.IsDBNull(8))
            {
                string tabloAdi = reader.GetString(8).Trim();
                conn.Close();
                reader.Close();
                conn.Open();
                SqliteCommand cmd31 = new SqliteCommand($"select * from {tabloAdi}", conn);
                SqliteDataReader reader31 = cmd31.ExecuteReader();
                int gunNo = (int)DateTime.Now.DayOfWeek;
                gunNo = gunNo == 0 ? 7 : gunNo; // Pazar = 7
                int sayac = 1;
                while (reader31.Read())
                {
                    if (sayac == gunNo)
                    {
                        string bugununAntrenmani = reader31["antrenmanAdi"].ToString().Trim();

                        SQLiteDataAdapter reader3131 = new SQLiteDataAdapter($"select * from {bugununAntrenmani}", conn1);
                        DataTable dt31 = new DataTable();
                        reader3131.Fill(dt31);
                        dataGridView1.DataSource = dt31;

                    }

                    sayac++;
                }
                conn.Close();
            }
        }

        private void headPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void programToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void kullanıcıEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newUser newUser = new newUser();
            newUser.Show();
        }

        private void üyeListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            userList userList = new userList();
            userList.Show();
        }

        private void girişPaneliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            entryPanel entryPanel = new entryPanel();
            entryPanel.Show();
        }

        private void mainScreen_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void hareketEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hareketEkle hareketEkle = new hareketEkle();
            hareketEkle.Show();
        }

        private void hareketListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hareketListesi hareketListesi = new hareketListesi();
            hareketListesi.Show();
        }

        private void antrenmanProgramıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            antrenmanolustur antrenmanolustur = new antrenmanolustur();
            antrenmanolustur.Show();
        }

        private void haftalıkAntrenmanProgramıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            haftalikantrenman haftalikantrenman = new haftalikantrenman();
            haftalikantrenman.Show();
        }

        private void antrenmanProgramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            hareketata hareketata = new hareketata();
            hareketata.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            antrenmanGroup.Visible = true;
            diyetGroup.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            diyetGroup.Visible = true;
            antrenmanGroup.Visible = false;
        }
    }
}
