using System;
using System.Drawing;
using System.Windows.Forms;
using Demo.DAL;
using Microsoft.Data.SqlClient;

namespace Demo.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Vui lòng nhập tài khoản và mật khẩu!";
                return;
            }

            lblError.Text = "Đang đăng nhập...";
            lblError.ForeColor = Color.Green;
            Application.DoEvents();

            // Lưu tạm vào GlobalConfig
            GlobalConfig.Username = user;
            GlobalConfig.Password = pass;

            if (DatabaseHelper.TestConnection())
            {
                // Kiểm tra role
                string role = GetUserRole(user);
                GlobalConfig.CurrentUserRole = role;

                this.Hide();
                FormMain main = new FormMain();
                main.FormClosed += (s, args) => this.Close();
                main.Show();
            }
            else
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "Sai tài khoản hoặc mật khẩu!";
                GlobalConfig.Username = "";
                GlobalConfig.Password = "";
            }
        }

        private string GetUserRole(string username)
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                
                string query = @"
                    SELECT r.name AS RoleName 
                    FROM sys.database_role_members rm
                    JOIN sys.database_principals r ON rm.role_principal_id = r.principal_id
                    JOIN sys.database_principals m ON rm.member_principal_id = m.principal_id
                    WHERE m.name = @UserName";
                    
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserName", username);
                
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return reader["RoleName"].ToString();
                }
            }
            catch
            {
                // Ignore error, return empty string
            }
            return "";
        }
    }
}
