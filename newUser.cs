using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace SportApp
{
    public partial class newUser : Form
    {
        public newUser()
        {
            InitializeComponent();
        }
        int yetkisecici = 0;
        SqliteConnection conn = new SqliteConnection("Data Source=SportApp-Database.db;");
        private void saveButton_Click(object sender, EventArgs e)
        {
            if (
               String.IsNullOrEmpty(tcknTextbox.Text) ||
               String.IsNullOrEmpty(passwordTextbox.Text) ||
               String.IsNullOrEmpty(nameTextbox.Text) ||
               String.IsNullOrEmpty(surnameTextbox.Text) ||
               yetkisecici == 0)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                conn.Open();
                if (!String.IsNullOrEmpty(dayNumbers.Text))
                {
                    int eklenecekgun = Convert.ToInt32(dayNumbers.Text);
                    DateTime dt = DateTime.Today;
                    string veritabaniGun = dt.AddDays(eklenecekgun).ToString("yyyy-MM-dd");
                    SqliteCommand cmd = new SqliteCommand($"insert into usersData (tckn,password,name,surname,permission,cardId,remainingTime) values ('{tcknTextbox.Text}','{passwordTextbox.Text}','{nameTextbox.Text}','{surnameTextbox.Text}',{yetkisecici},'{cardID.Text}','{veritabaniGun}')", conn);
                    cmd.ExecuteNonQuery();
                }
                else if (String.IsNullOrEmpty(cardID.Text))
                {
                    SqliteCommand cmd = new SqliteCommand($"insert into usersData (tckn,password,name,surname,permission) values ('{tcknTextbox.Text}','{passwordTextbox.Text}','{nameTextbox.Text}','{surnameTextbox.Text}',{yetkisecici})", conn);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    SqliteCommand cmd = new SqliteCommand($"insert into usersData (tckn,password,name,surname,permission,cardId) values ('{tcknTextbox.Text}','{passwordTextbox.Text}','{nameTextbox.Text}','{surnameTextbox.Text}',{yetkisecici},'{cardID.Text}')", conn);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Üye Başarıyla Eklendi!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }
        }

        private void adminRadial_CheckedChanged(object sender, EventArgs e)
        {
            yetkisecici = 1;
        }

        private void coachRadial_CheckedChanged(object sender, EventArgs e)
        {
            yetkisecici = 2;
        }

        private void memberTextbox_CheckedChanged(object sender, EventArgs e)
        {
            yetkisecici = 3;
        }

        private void newUser_Load(object sender, EventArgs e)
        {
        }
    }
}
