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
    public partial class Profile : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["ExpenseDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                lblUsername.Text = Session["Username"].ToString();
                LoadUserProfile();
                LoadAccountStatistics();
                LoadRecentActivity();
            }
        }

        private void LoadUserProfile()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = "SELECT Username, FullName, Email, CreatedDate FROM Users WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtUsername.Text = reader["Username"].ToString();
                    txtFullName.Text = reader["FullName"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                }
                reader.Close();
            }
        }

        private void LoadAccountStatistics()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string transactionQuery = "SELECT COUNT(*) FROM Transactions WHERE UserID = @UserID";
            string memberQuery = "SELECT DATEDIFF(day, CreatedDate, GETDATE()) as MemberDays FROM Users WHERE UserID = @UserID";
            string incomeQuery = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions t INNER JOIN Categories c ON t.CategoryID = c.CategoryID WHERE t.UserID = @UserID AND c.CategoryType = 'Income'";
            string expenseQuery = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions t INNER JOIN Categories c ON t.CategoryID = c.CategoryID WHERE t.UserID = @UserID AND c.CategoryType = 'Expense'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Transactions
                SqlCommand transCmd = new SqlCommand(transactionQuery, conn);
                transCmd.Parameters.AddWithValue("@UserID", userID);
                lblTotalTransactions.Text = transCmd.ExecuteScalar().ToString();

                // Member Since
                SqlCommand memberCmd = new SqlCommand(memberQuery, conn);
                memberCmd.Parameters.AddWithValue("@UserID", userID);
                lblMemberSince.Text = memberCmd.ExecuteScalar().ToString();

                // Lifetime Income
                SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn);
                incomeCmd.Parameters.AddWithValue("@UserID", userID);
                lblLifetimeIncome.Text = Convert.ToDecimal(incomeCmd.ExecuteScalar()).ToString("F2");

                // Lifetime Expenses
                SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn);
                expenseCmd.Parameters.AddWithValue("@UserID", userID);
                lblLifetimeExpenses.Text = Convert.ToDecimal(expenseCmd.ExecuteScalar()).ToString("F2");
            }
        }

        private void LoadRecentActivity()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = @"SELECT TOP 5 Description, Amount, TransactionDate 
                        FROM Transactions 
                        WHERE UserID = @UserID 
                        ORDER BY TransactionDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRecentActivity.DataSource = dt;
                gvRecentActivity.DataBind();
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtEmail.Text))
            {
                lblProfileMessage.Text = "Please fill all fields!";
                lblProfileMessage.CssClass = "error-message";
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            string fullName = txtFullName.Text;
            string email = txtEmail.Text;

            string query = "UPDATE Users SET FullName = @FullName, Email = @Email WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@UserID", userID);

                conn.Open();
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblProfileMessage.Text = "Profile updated successfully!";
                    lblProfileMessage.CssClass = "success-message";
                }
                else
                {
                    lblProfileMessage.Text = "Error updating profile!";
                    lblProfileMessage.CssClass = "error-message";
                }
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text) || string.IsNullOrEmpty(txtNewPassword.Text) || string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                lblPasswordMessage.Text = "Please fill all password fields!";
                lblPasswordMessage.CssClass = "error-message";
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                lblPasswordMessage.Text = "New passwords do not match!";
                lblPasswordMessage.CssClass = "error-message";
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;

            // Verify current password
            string verifyQuery = "SELECT COUNT(*) FROM Users WHERE UserID = @UserID AND Password = @Password";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn);
                verifyCmd.Parameters.AddWithValue("@UserID", userID);
                verifyCmd.Parameters.AddWithValue("@Password", currentPassword);

                int isValid = Convert.ToInt32(verifyCmd.ExecuteScalar());

                if (isValid == 0)
                {
                    lblPasswordMessage.Text = "Current password is incorrect!";
                    lblPasswordMessage.CssClass = "error-message";
                    return;
                }

                // Update password
                string updateQuery = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);
                updateCmd.Parameters.AddWithValue("@UserID", userID);

                int result = updateCmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblPasswordMessage.Text = "Password changed successfully!";
                    lblPasswordMessage.CssClass = "success-message";
                    ClearPasswordFields();
                }
                else
                {
                    lblPasswordMessage.Text = "Error changing password!";
                    lblPasswordMessage.CssClass = "error-message";
                }
            }
        }

        private void ClearPasswordFields()
        {
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
