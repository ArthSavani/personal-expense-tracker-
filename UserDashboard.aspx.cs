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
    public partial class UserDashboard : System.Web.UI.Page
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
                LoadDashboardData();
                LoadAlerts();
                CheckForBudgetAlerts();
            }
        }

        private void CheckForBudgetAlerts()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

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
                // Check for duplicate alerts in last hour
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserID", userID);
                checkCmd.Parameters.AddWithValue("@Message", message);
                conn.Open();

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

        private void LoadAlerts()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = "SELECT AlertID, AlertType, AlertMessage, CreatedDate, IsRead FROM Alerts WHERE UserID = @UserID ORDER BY CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    rptAlerts.DataSource = dt;
                    rptAlerts.DataBind();
                    pnlNoAlerts.Visible = false;
                }
                else
                {
                    pnlNoAlerts.Visible = true;
                }

                // Get unread count
                string countQuery = "SELECT COUNT(*) FROM Alerts WHERE UserID = @UserID AND IsRead = 0";
                SqlCommand countCmd = new SqlCommand(countQuery, conn);
                countCmd.Parameters.AddWithValue("@UserID", userID);
                alertCount.InnerText = countCmd.ExecuteScalar().ToString();
            }
        }

        protected void btnMarkRead_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            int alertID = Convert.ToInt32(e.CommandArgument);

            string query = "UPDATE Alerts SET IsRead = 1 WHERE AlertID = @AlertID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@AlertID", alertID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadAlerts();
        }

        private void LoadDashboardData()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            // Load total income
            string incomeQuery = @"SELECT ISNULL(SUM(Amount), 0) FROM Transactions t 
                              INNER JOIN Categories c ON t.CategoryID = c.CategoryID 
                              WHERE t.UserID = @UserID AND c.CategoryType = 'Income' 
                              AND MONTH(TransactionDate) = MONTH(GETDATE())";

            // Load total expenses
            string expenseQuery = @"SELECT ISNULL(SUM(Amount), 0) FROM Transactions t 
                               INNER JOIN Categories c ON t.CategoryID = c.CategoryID 
                               WHERE t.UserID = @UserID AND c.CategoryType = 'Expense' 
                               AND MONTH(TransactionDate) = MONTH(GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Get total income
                SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn);
                incomeCmd.Parameters.AddWithValue("@UserID", userID);
                decimal totalIncome = Convert.ToDecimal(incomeCmd.ExecuteScalar());

                // Get total expenses
                SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn);
                expenseCmd.Parameters.AddWithValue("@UserID", userID);
                decimal totalExpense = Convert.ToDecimal(expenseCmd.ExecuteScalar());

                lblTotalIncome.Text = totalIncome.ToString("F2");
                lblTotalExpense.Text = totalExpense.ToString("F2");
                lblBalance.Text = (totalIncome - totalExpense).ToString("F2");

                // Load recent transactions
                string transactionQuery = @"SELECT TOP 5 t.Description, c.CategoryName, t.Amount, t.TransactionDate 
                                       FROM Transactions t 
                                       INNER JOIN Categories c ON t.CategoryID = c.CategoryID 
                                       WHERE t.UserID = @UserID 
                                       ORDER BY t.TransactionDate DESC";
                SqlCommand transactionCmd = new SqlCommand(transactionQuery, conn);
                transactionCmd.Parameters.AddWithValue("@UserID", userID);
                SqlDataAdapter da = new SqlDataAdapter(transactionCmd);
                DataTable transactions = new DataTable();
                da.Fill(transactions);

                gvTransactions.DataSource = transactions;
                gvTransactions.DataBind();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
