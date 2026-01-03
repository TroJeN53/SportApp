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
using System.Data.SQLite;
using SQLitePCL;


namespace SportApp
{
    public partial class userList : Form
    {
        public userList()
        {
            InitializeComponent();
        }
        SqliteConnection conn = new SqliteConnection("Data Source=SportApp-Database.db;");
        SQLiteConnection conn1 = new SQLiteConnection("Data Source=SportApp-Database.db;");
        private void userList_Load(object sender, EventArgs e)
        {
            conn1.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,tckn,password,name,surname,permission,cardId,remainingTime from usersData", conn1);
            DataTable dt = new DataTable();
            reader.Fill(dt);
            userlistDatagrid.DataSource = dt;
            conn1.Close();
        }

        private void araButton_Click(object sender, EventArgs e)
        {
            conn1.Open();
            if (string.IsNullOrEmpty(tcnoAraButton.Text))
            {
                SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,tckn,password,name,surname,permission,cardId,remainingTime from usersData", conn1);
                DataTable dt = new DataTable();
                reader.Fill(dt);
                userlistDatagrid.DataSource = dt;
            }
            else
            {
                SQLiteDataAdapter reader1 = new SQLiteDataAdapter($"select id,tckn,password,name,surname,permission,cardId,remainingTime from usersData where tckn='{tcnoAraButton.Text}'", conn1);
                DataTable dtTcno = new DataTable();
                reader1.Fill(dtTcno);
                userlistDatagrid.DataSource = dtTcno;
            }
            conn1.Close();
        }

        private void userlistDatagrid_Click(object sender, EventArgs e)
        {
            gunTextbox.PlaceholderText = null;
            gunTextbox.Text = null;
            int selected = userlistDatagrid.SelectedCells[0].RowIndex;
            IDLabel.Text = userlistDatagrid.Rows[selected].Cells[0].Value.ToString().Trim();
            tcknTextbox.Text = userlistDatagrid.Rows[selected].Cells[1].Value.ToString().Trim();
            passwordTextbox.Text = userlistDatagrid.Rows[selected].Cells[2].Value.ToString().Trim();
            nameTextbox.Text = userlistDatagrid.Rows[selected].Cells[3].Value.ToString().Trim();
            surnameTextbox.Text = userlistDatagrid.Rows[selected].Cells[4].Value.ToString().Trim();
            cardID.Text = userlistDatagrid.Rows[selected].Cells[6].Value.ToString().Trim();
            //KALAN TARİH GÖSTERME KODLARI
            if (!string.IsNullOrEmpty(userlistDatagrid.Rows[selected].Cells[7].Value.ToString().Trim()))
            {
                DateTime kt = Convert.ToDateTime(userlistDatagrid.Rows[selected].Cells[7].Value);
                if (kt < DateTime.Today)
                {
                    gunTextbox.PlaceholderText = "0 Gün Kaldı";
                }
                else
                {
                    int kalangun = (kt - DateTime.Today).Days;
                    gunTextbox.PlaceholderText = Convert.ToString(kalangun) + " Gün Kaldı";
                } 
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqliteCommand cmd = new SqliteCommand($"delete from usersData where tckn='{tcknTextbox.Text}'", conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Üye Silindi!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            conn.Close();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            conn1.Open();
            SQLiteDataAdapter reader = new SQLiteDataAdapter("select id,tckn,password,name,surname,permission,cardId,remainingTime from usersData", conn1);
            DataTable dt = new DataTable();
            reader.Fill(dt);
            userlistDatagrid.DataSource = dt;
            conn1.Close();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            conn1.Open();
            if (string.IsNullOrEmpty(gunTextbox.Text))
            {
                SQLiteCommand cmd = new SQLiteCommand($"update usersData set tckn='{tcknTextbox.Text}' ,password='{passwordTextbox.Text}' ,name='{nameTextbox.Text}' ,surname='{surnameTextbox.Text}' ,cardId='{cardID.Text}' where id={Convert.ToInt32(IDLabel.Text)}",conn1);
                cmd.ExecuteNonQuery();
            }
            else 
            {
                SQLiteCommand cmd1 = new SQLiteCommand($"select remainingTime from usersData where tckn='{tcknTextbox.Text}'",conn1);
                object kalantarih = cmd1.ExecuteScalar();
                string veritabaniGun;
                int eklenecekgun = Convert.ToInt32(gunTextbox.Text);
                if (kalantarih==DBNull.Value)
                {
                    DateTime dt = DateTime.Today;
                    veritabaniGun = dt.AddDays(eklenecekgun).ToString("yyyy-MM-dd");
                    SQLiteCommand cmd = new SQLiteCommand($"update usersData set tckn='{tcknTextbox.Text}' ,password='{passwordTextbox.Text}' ,name='{nameTextbox.Text}' ,surname='{surnameTextbox.Text}' ,cardId='{cardID.Text}',remainingTime='{veritabaniGun}' where id={Convert.ToInt32(IDLabel.Text)}", conn1);
                    cmd.ExecuteNonQuery();
                }
                else
            {
                DateTime kt = Convert.ToDateTime(kalantarih);
                if (kt < DateTime.Today)
                {                  
                    DateTime td=DateTime.Today;
                    veritabaniGun = td.AddDays(eklenecekgun).ToString("yyyy-MM-dd");
                    SQLiteCommand cmd = new SQLiteCommand($"update usersData set tckn='{tcknTextbox.Text}' ,password='{passwordTextbox.Text}' ,name='{nameTextbox.Text}' ,surname='{surnameTextbox.Text}' ,cardId='{cardID.Text}',remainingTime='{veritabaniGun}' where id={Convert.ToInt32(IDLabel.Text)}", conn1);
                    cmd.ExecuteNonQuery();
                }
                else 
                {
                    veritabaniGun = kt.AddDays(eklenecekgun).ToString("yyyy-MM-dd");
                    SQLiteCommand cmd = new SQLiteCommand($"update usersData set tckn='{tcknTextbox.Text}' ,password='{passwordTextbox.Text}' ,name='{nameTextbox.Text}' ,surname='{surnameTextbox.Text}' ,cardId='{cardID.Text}',remainingTime='{veritabaniGun}' where id={Convert.ToInt32(IDLabel.Text)}", conn1);
                    cmd.ExecuteNonQuery();
                }
            }
            }
            conn1.Close();
        }
    }
}
