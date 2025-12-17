using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Personal_Expense_Tracker
{
    public partial class ManageUsers : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["ExpenseDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] == null || Session["IsAdmin"] == null || !Convert.ToBoolean(Session["IsAdmin"]))
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                lblUsername.Text = Session["Username"].ToString();
                LoadUserStats();
                LoadUsers();
            }
        }

        private void LoadUserStats()
        {
            string totalUsersQuery = "SELECT COUNT(*) FROM Users";
            string adminUsersQuery = "SELECT COUNT(*) FROM Users WHERE IsAdmin = 1";
            string regularUsersQuery = "SELECT COUNT(*) FROM Users WHERE IsAdmin = 0";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Users
                SqlCommand totalCmd = new SqlCommand(totalUsersQuery, conn);
                lblTotalUsers.Text = totalCmd.ExecuteScalar().ToString();

                // Admin Users
                SqlCommand adminCmd = new SqlCommand(adminUsersQuery, conn);
                lblAdminUsers.Text = adminCmd.ExecuteScalar().ToString();

                // Regular Users
                SqlCommand regularCmd = new SqlCommand(regularUsersQuery, conn);
                lblRegularUsers.Text = regularCmd.ExecuteScalar().ToString();
            }
        }

        private void LoadUsers()
        {
            string query = "SELECT UserID, Username, FullName, Email, IsAdmin, CreatedDate FROM Users ORDER BY CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewUsername.Text) || string.IsNullOrEmpty(txtNewPassword.Text) ||
                string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtEmail.Text))
            {
                lblMessage.Text = "Please fill all fields!";
                lblMessage.CssClass = "error-message";
                return;
            }

            string username = txtNewUsername.Text.Trim();
            string password = txtNewPassword.Text;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            bool isAdmin = Convert.ToBoolean(ddlUserRole.SelectedValue);

            // Check if username already exists
            string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@Username", username);
                int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (userCount > 0)
                {
                    lblMessage.Text = "Username already exists!";
                    lblMessage.CssClass = "error-message";
                    return;
                }

                // Insert new user
                string insertQuery = @"INSERT INTO Users (Username, Password, FullName, Email, IsAdmin) 
                                     VALUES (@Username, @Password, @FullName, @Email, @IsAdmin)";

                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@Username", username);
                insertCmd.Parameters.AddWithValue("@Password", password);
                insertCmd.Parameters.AddWithValue("@FullName", fullName);
                insertCmd.Parameters.AddWithValue("@Email", email);
                insertCmd.Parameters.AddWithValue("@IsAdmin", isAdmin);

                int result = insertCmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblMessage.Text = "User added successfully!";
                    lblMessage.CssClass = "success-message";
                    ClearForm();
                    LoadUserStats();
                    LoadUsers();
                }
                else
                {
                    lblMessage.Text = "Error adding user!";
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleAdmin")
            {
                int userID = Convert.ToInt32(e.CommandArgument);
                ToggleUserAdminStatus(userID);
            }
            else if (e.CommandName == "DeleteUser")
            {
                int userID = Convert.ToInt32(e.CommandArgument);
                DeleteUser(userID);
            }
        }

        private void ToggleUserAdminStatus(int userID)
        {
            // Prevent admin from removing their own admin status
            if (userID == Convert.ToInt32(Session["UserID"]))
            {
                lblMessage.Text = "You cannot change your own admin status!";
                lblMessage.CssClass = "error-message";
                return;
            }

            string query = "UPDATE Users SET IsAdmin = ~IsAdmin WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblMessage.Text = "User role updated successfully!";
                    lblMessage.CssClass = "success-message";
                    LoadUserStats();
                    LoadUsers();
                }
                else
                {
                    lblMessage.Text = "Error updating user role!";
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        private void DeleteUser(int userID)
        {
            // Prevent admin from deleting themselves
            if (userID == Convert.ToInt32(Session["UserID"]))
            {
                lblMessage.Text = "You cannot delete your own account!";
                lblMessage.CssClass = "error-message";
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Delete user's alerts
                    string deleteAlertsQuery = "DELETE FROM Alerts WHERE UserID = @UserID";
                    SqlCommand alertsCmd = new SqlCommand(deleteAlertsQuery, conn, transaction);
                    alertsCmd.Parameters.AddWithValue("@UserID", userID);
                    alertsCmd.ExecuteNonQuery();

                    // Delete user's budgets
                    string deleteBudgetsQuery = "DELETE FROM Budgets WHERE UserID = @UserID";
                    SqlCommand budgetsCmd = new SqlCommand(deleteBudgetsQuery, conn, transaction);
                    budgetsCmd.Parameters.AddWithValue("@UserID", userID);
                    budgetsCmd.ExecuteNonQuery();

                    // Delete user's transactions
                    string deleteTransactionsQuery = "DELETE FROM Transactions WHERE UserID = @UserID";
                    SqlCommand transactionsCmd = new SqlCommand(deleteTransactionsQuery, conn, transaction);
                    transactionsCmd.Parameters.AddWithValue("@UserID", userID);
                    transactionsCmd.ExecuteNonQuery();

                    // Delete user
                    string deleteUserQuery = "DELETE FROM Users WHERE UserID = @UserID";
                    SqlCommand userCmd = new SqlCommand(deleteUserQuery, conn, transaction);
                    userCmd.Parameters.AddWithValue("@UserID", userID);
                    int result = userCmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        transaction.Commit();
                        lblMessage.Text = "User deleted successfully!";
                        lblMessage.CssClass = "success-message";
                        LoadUserStats();
                        LoadUsers();
                    }
                    else
                    {
                        transaction.Rollback();
                        lblMessage.Text = "Error deleting user!";
                        lblMessage.CssClass = "error-message";
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblMessage.Text = "Error deleting user: " + ex.Message;
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        private void ClearForm()
        {
            txtNewUsername.Text = "";
            txtNewPassword.Text = "";
            txtFullName.Text = "";
            txtEmail.Text = "";
            ddlUserRole.SelectedIndex = 0;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
    
