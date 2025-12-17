using System;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;

namespace Personal_Expense_Tracker
{
    public partial class Login : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["ExpenseDB"].ConnectionString;

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Hash the password for comparison (using SHA1 as in your database setup)
            string hashedPassword = password;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, Username, IsAdmin FROM Users WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword); // Use hashed password

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session["UserID"] = reader["UserID"];
                    Session["Username"] = reader["Username"];
                    Session["IsAdmin"] = reader["IsAdmin"];

                    if (Convert.ToBoolean(reader["IsAdmin"]))
                        Response.Redirect("AdminDashboard.aspx");
                    else
                        Response.Redirect("UserDashboard.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid username or password!";
                }
                reader.Close();
            }
        }

        // Optional: Add a method to create a test user if needed
        protected void btnCreateTestUser_Click(object sender, EventArgs e)
        {
            CreateTestUser();
        }

        private void CreateTestUser()
        {
            string testUsername = "User";
            string testPassword = "user123";
            string hashedPassword = testPassword;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Check if user already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Username", testUsername);

                conn.Open();
                int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (userCount == 0)
                {
                    // Create test user
                    string insertQuery = @"INSERT INTO Users (Username, Password, Email, FullName, IsAdmin) 
                                         VALUES (@Username, @Password, @Email, @FullName, @IsAdmin)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@Username", testUsername);
                    insertCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    insertCmd.Parameters.AddWithValue("@Email", "test@example.com");
                    insertCmd.Parameters.AddWithValue("@FullName", "Test User");
                    insertCmd.Parameters.AddWithValue("@IsAdmin", false);

                    insertCmd.ExecuteNonQuery();
                    lblMessage.Text = "Test user created! Username: testuser, Password: test123";
                }
                else
                {
                    lblMessage.Text = "Test user already exists! Username: testuser, Password: test123";
                }
            }
        }
    }
}