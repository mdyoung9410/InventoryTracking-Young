using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace InventoryTracking
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (username.Length < 3 || username.Length > 50)
            {
                MessageBox.Show("Username must be between 3 and 50 characters.");
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.");
                return;
            }
            if (password != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = "INSERT INTO Users (Username, PasswordHash) VALUES (@Name, @Hash)";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", username);
                        command.Parameters.AddWithValue("@Hash", PasswordManager.HashPassword(password));
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Employee account created.");
                txtPassword.Clear();
                txtConfirm.Clear();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("That username already exists. Choose another name.");
                }
                else
                {
                    MessageBox.Show("Database error. Run InventoryDatabase_Setup.sql first.\n" + ex.Message);
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (username == "" || password == "")
            {
                MessageBox.Show("Enter a username and password.");
                return;
            }
            try
            {
                string stored = null;
                using (SqlConnection connection = Database.OpenConnection())
                {
                    string sql = "SELECT PasswordHash FROM Users WHERE Username = @Name";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", username);
                        stored = command.ExecuteScalar() as string;
                    }
                }
                if (stored == null || !PasswordManager.CheckPassword(password, stored))
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }
                Hide();
                using (DashboardForm dashboard = new DashboardForm(username))
                {
                    dashboard.ShowDialog();
                }
                txtPassword.Clear();
                txtConfirm.Clear();
                Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error. Run InventoryDatabase_Setup.sql first.\n" + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
