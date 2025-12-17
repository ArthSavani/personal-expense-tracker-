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
    public partial class AdminDashboard : System.Web.UI.Page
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
                LoadAdminStats();
                LoadRecentUsers();
                LoadRecentTransactions();
            }
        }

        private void LoadAdminStats()
        {
            string usersQuery = "SELECT COUNT(*) FROM Users";
            string transactionsQuery = "SELECT COUNT(*) FROM Transactions";
            string incomeQuery = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions t INNER JOIN Categories c ON t.CategoryID = c.CategoryID WHERE c.CategoryType = 'Income'";
            string expenseQuery = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions t INNER JOIN Categories c ON t.CategoryID = c.CategoryID WHERE c.CategoryType = 'Expense'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Users
                SqlCommand usersCmd = new SqlCommand(usersQuery, conn);
                lblTotalUsers.Text = usersCmd.ExecuteScalar().ToString();

                // Total Transactions
                SqlCommand transCmd = new SqlCommand(transactionsQuery, conn);
                lblTotalTransactions.Text = transCmd.ExecuteScalar().ToString();

                // Total Income
                SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn);
                lblTotalIncome.Text = Convert.ToDecimal(incomeCmd.ExecuteScalar()).ToString("F2");

                // Total Expenses
                SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn);
                lblTotalExpenses.Text = Convert.ToDecimal(expenseCmd.ExecuteScalar()).ToString("F2");
            }
        }

        private void LoadRecentUsers()
        {
            string query = "SELECT TOP 5 Username, FullName, Email, CreatedDate FROM Users ORDER BY CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRecentUsers.DataSource = dt;
                gvRecentUsers.DataBind();
            }
        }

        private void LoadRecentTransactions()
        {
            string query = @"
            SELECT TOP 10 u.Username, c.CategoryName, t.Amount, t.Description, t.TransactionDate
            FROM Transactions t
            INNER JOIN Users u ON t.UserID = u.UserID
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            ORDER BY t.TransactionDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvRecentTransactions.DataSource = dt;
                gvRecentTransactions.DataBind();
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
