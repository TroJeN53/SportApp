using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using SQLitePCL;

namespace SportApp
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void login_Load(object sender, EventArgs e)
        {
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        SqliteConnection conn = new SqliteConnection("Data Source=SportApp-Database.db;");
        private void loginButton_Click(object sender, EventArgs e)
        {
            
            conn.Open();
            string tcno = nicknameTextbox.Text;
            string password = passwordTextbox.Text;
            SqliteCommand cmd = new SqliteCommand($"select * from usersData where tckn='{tcno}' AND password='{password}'",conn);
            SqliteDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                conn.Close();
                conn.Open();
                SqliteCommand cmd1 = new SqliteCommand($"select id from usersData where tckn='{tcno}'",conn);
                object idreader = cmd1.ExecuteScalar();
                int id = Convert.ToInt32(idreader);
                mainScreen mainScreen = new mainScreen();
                mainScreen.id = id;
                mainScreen.Show();
                this.Hide();
            }
            else if(string.IsNullOrEmpty(nicknameTextbox.Text)||string.IsNullOrEmpty(passwordTextbox.Text))
            {
                exceptionLabel.Visible = true;
                exceptionLabel.Text = "Lütfen Tüm Alanlarý Doldurunuz";
            }
            else
            {
                exceptionLabel.Visible = true;
                exceptionLabel.Text = "TCKN ya da Parola Yanlýþ.";
            }
            conn.Close();
        }
    }
}
