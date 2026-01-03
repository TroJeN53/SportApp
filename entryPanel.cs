using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace SportApp
{
    public partial class entryPanel : Form
    {
        public entryPanel()
        {
            InitializeComponent();
        }
        SQLiteConnection conn = new SQLiteConnection("Data Source=SportApp-Database.db;");
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cardIDTextbox_Enter(object sender, EventArgs e)
        {
        }

        private void cardIDTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(cardIDTextbox.Text))
                {
                    conn.Open();
                    SQLiteCommand cmd = new SQLiteCommand($"select * from usersData where cardId='{cardIDTextbox.Text}'", conn);
                    SQLiteDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        panel1.Visible=true;
                        enterTimer.Start();
                        nameSurnameLabel.Text = reader.GetString("name").Trim() + " " + reader.GetString("surname").Trim();
                        switch (reader.GetInt32("permission"))
                        {
                            case 1:
                                permission.Text = "Yönetici";
                                break;
                            case 2:
                                permission.Text = "Antrenör";
                                break;
                            case 3:
                                permission.Text = "Üye";
                                break;
                        }
                        if (reader["remainingtime"] != DBNull.Value)
                        {
                            DateTime kt = Convert.ToDateTime(reader.GetString("remainingTime").Trim());
                            int kalanDays = (kt - DateTime.Today).Days;
                            remainingDaysLabel.Text = "Kalan Gün Sayısı : " + kalanDays;
                            remainingTimeLabel.Text = "Üyelik Bitiş Tarihi : " + kt.ToString("dd/MM/yyyy");
                        }
                    }
                    cardIDTextbox.Text = null;
                    conn.Close();
                }

            }

        }

        private void enterTimer_Tick(object sender, EventArgs e)
        {

                enterTimer.Stop();
                panel1.Visible = false;
        }
    }
}
