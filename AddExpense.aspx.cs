using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Personal_Expense_Tracker
{
    public partial class AddExpense : System.Web.UI.Page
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
                LoadCategories();
            }
        }

        private void LoadCategories()
        {
            string query = "SELECT CategoryID, CategoryName FROM Categories WHERE CategoryType = 'Expense' ORDER BY CategoryName";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
                ddlCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Category", ""));
            }
        }

        protected void btnAddExpense_Click(object sender, EventArgs e)
        {
            if (ddlCategory.SelectedValue == "" || string.IsNullOrEmpty(txtAmount.Text) || string.IsNullOrEmpty(txtDescription.Text))
            {
                lblMessage.Text = "Please fill all fields!";
                lblMessage.CssClass = "error-message";
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            int categoryID = Convert.ToInt32(ddlCategory.SelectedValue);
            decimal amount = Convert.ToDecimal(txtAmount.Text);
            string description = txtDescription.Text;

            string query = "INSERT INTO Transactions (UserID, CategoryID, Amount, Description) VALUES (@UserID, @CategoryID, @Amount, @Description)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@CategoryID", categoryID);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Description", description);

                conn.Open();
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    // Check for budget alerts
                    CheckBudgetAlerts(userID);

                    lblMessage.Text = "Expense added successfully!";
                    lblMessage.CssClass = "success-message";
                    ClearForm();
                }
                else
                {
                    lblMessage.Text = "Error adding expense!";
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        private void CheckBudgetAlerts(int userID)
        {
            string query = @"
            SELECT 
                b.BudgetID,
                c.CategoryName,
                b.BudgetAmount,
                ISNULL(SUM(t.Amount), 0) as SpentAmount,
                (ISNULL(SUM(t.Amount), 0) / b.BudgetAmount) * 100 as PercentageUsed
            FROM Budgets b
            INNER JOIN Categories c ON b.CategoryID = c.CategoryID
            LEFT JOIN Transactions t ON b.CategoryID = t.CategoryID 
                AND t.UserID = @UserID 
                AND MONTH(t.TransactionDate) = MONTH(b.BudgetMonth)
                AND YEAR(t.TransactionDate) = YEAR(b.BudgetMonth)
            WHERE b.UserID = @UserID 
                AND b.BudgetMonth >= DATEADD(MONTH, -1, GETDATE())
            GROUP BY b.BudgetID, c.CategoryName, b.BudgetAmount
            HAVING (ISNULL(SUM(t.Amount), 0) / b.BudgetAmount) * 100 >= 80";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string categoryName = reader["CategoryName"].ToString();
                    decimal budgetAmount = Convert.ToDecimal(reader["BudgetAmount"]);
                    decimal spentAmount = Convert.ToDecimal(reader["SpentAmount"]);
                    decimal percentageUsed = Convert.ToDecimal(reader["PercentageUsed"]);

                    string alertMessage = "";
                    string alertType = "Budget Alert";

                    if (percentageUsed >= 100)
                    {
                        alertMessage = $"Budget exceeded for {categoryName}! Spent ${spentAmount} of ${budgetAmount}";
                    }
                    else if (percentageUsed >= 80)
                    {
                        alertMessage = $"Budget alert: You've used {percentageUsed:0}% of your {categoryName} budget (${spentAmount} of ${budgetAmount})";
                    }

                    if (!string.IsNullOrEmpty(alertMessage))
                    {
                        CreateAlert(userID, alertType, alertMessage);
                    }
                }
                reader.Close();
            }
        }

        private void CreateAlert(int userID, string alertType, string message)
        {
            string checkQuery = "SELECT COUNT(*) FROM Alerts WHERE UserID = @UserID AND AlertMessage = @Message AND CreatedDate > DATEADD(HOUR, -1, GETDATE())";
            string insertQuery = "INSERT INTO Alerts (UserID, AlertType, AlertMessage) VALUES (@UserID, @AlertType, @Message)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check for duplicate alerts in last hour
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserID", userID);
                checkCmd.Parameters.AddWithValue("@Message", message);

                int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existingCount == 0)
                {
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserID", userID);
                    insertCmd.Parameters.AddWithValue("@AlertType", alertType);
                    insertCmd.Parameters.AddWithValue("@Message", message);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        private void ClearForm()
        {
            ddlCategory.SelectedIndex = 0;
            txtAmount.Text = "";
            txtDescription.Text = "";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
