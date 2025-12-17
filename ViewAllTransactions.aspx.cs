using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Personal_Expense_Tracker
{
    public partial class ViewAllTransactions : System.Web.UI.Page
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
                LoadYears();
                LoadUsers();
                LoadTransactionStats();
                LoadTransactions();
            }
        }

        private void LoadYears()
        {
            ddlYear.Items.Clear();
            ddlYear.Items.Add(new ListItem("All Years", ""));

            for (int year = DateTime.Now.Year; year >= DateTime.Now.Year - 5; year--)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }
        }

        private void LoadUsers()
        {
            string query = "SELECT UserID, Username FROM Users ORDER BY Username";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ddlUsers.Items.Add(new ListItem(reader["Username"].ToString(), reader["UserID"].ToString()));
                }
                reader.Close();
            }
        }

        private void LoadTransactionStats()
        {
            string baseQuery = @"
                SELECT 
                    COUNT(*) as TotalCount,
                    ISNULL(SUM(CASE WHEN c.CategoryType = 'Income' THEN t.Amount ELSE 0 END), 0) as TotalIncome,
                    ISNULL(SUM(CASE WHEN c.CategoryType = 'Expense' THEN t.Amount ELSE 0 END), 0) as TotalExpense
                FROM Transactions t
                INNER JOIN Categories c ON t.CategoryID = c.CategoryID
                WHERE 1=1";

            string query = BuildQuery(baseQuery);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblTotalTransactions.Text = reader["TotalCount"].ToString();
                    lblTotalIncome.Text = Convert.ToDecimal(reader["TotalIncome"]).ToString("F2");
                    lblTotalExpenses.Text = Convert.ToDecimal(reader["TotalExpense"]).ToString("F2");
                }
                reader.Close();
            }
        }

        private void LoadTransactions()
        {
            string baseQuery = @"
                SELECT 
                    t.TransactionID,
                    u.Username,
                    c.CategoryName,
                    c.CategoryType,
                    t.Amount,
                    t.Description,
                    t.TransactionDate
                FROM Transactions t
                INNER JOIN Users u ON t.UserID = u.UserID
                INNER JOIN Categories c ON t.CategoryID = c.CategoryID
                WHERE 1=1";

            string query = BuildQuery(baseQuery) + " ORDER BY t.TransactionDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTransactions.DataSource = dt;
                gvTransactions.DataBind();
            }
        }

        private string BuildQuery(string baseQuery)
        {
            string query = baseQuery;

            if (!string.IsNullOrEmpty(ddlUsers.SelectedValue))
            {
                query += " AND t.UserID = @UserID";
            }

            if (!string.IsNullOrEmpty(ddlType.SelectedValue))
            {
                query += " AND c.CategoryType = @CategoryType";
            }

            if (!string.IsNullOrEmpty(ddlMonth.SelectedValue))
            {
                query += " AND MONTH(t.TransactionDate) = @Month";
            }

            if (!string.IsNullOrEmpty(ddlYear.SelectedValue))
            {
                query += " AND YEAR(t.TransactionDate) = @Year";
            }

            return query;
        }

        private void AddParameters(SqlCommand cmd)
        {
            if (!string.IsNullOrEmpty(ddlUsers.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@UserID", ddlUsers.SelectedValue);
            }

            if (!string.IsNullOrEmpty(ddlType.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@CategoryType", ddlType.SelectedValue);
            }

            if (!string.IsNullOrEmpty(ddlMonth.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@Month", ddlMonth.SelectedValue);
            }

            if (!string.IsNullOrEmpty(ddlYear.SelectedValue))
            {
                cmd.Parameters.AddWithValue("@Year", ddlYear.SelectedValue);
            }
        }

        protected void ddlUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTransactionStats();
            LoadTransactions();
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTransactionStats();
            LoadTransactions();
        }

        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTransactionStats();
            LoadTransactions();
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTransactionStats();
            LoadTransactions();
        }

        protected void gvTransactions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTransaction")
            {
                int transactionID = Convert.ToInt32(e.CommandArgument);
                DeleteTransaction(transactionID);
            }
        }

        protected void gvTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTransactions.PageIndex = e.NewPageIndex;
            LoadTransactions();
        }

        private void DeleteTransaction(int transactionID)
        {
            string query = "DELETE FROM Transactions WHERE TransactionID = @TransactionID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                conn.Open();
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    // Show success message
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "SuccessMessage",
                        "alert('Transaction deleted successfully!');", true);
                    LoadTransactionStats();
                    LoadTransactions();
                }
                else
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorMessage",
                        "alert('Error deleting transaction!');", true);
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            string baseQuery = @"
                SELECT 
                    u.Username,
                    c.CategoryName,
                    c.CategoryType,
                    t.Amount,
                    t.Description,
                    t.TransactionDate
                FROM Transactions t
                INNER JOIN Users u ON t.UserID = u.UserID
                INNER JOIN Categories c ON t.CategoryID = c.CategoryID
                WHERE 1=1";

            string query = BuildQuery(baseQuery) + " ORDER BY t.TransactionDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                AddParameters(cmd);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Create CSV content
                StringBuilder csv = new StringBuilder();

                // Add headers
                csv.AppendLine("Username,Category,Type,Amount,Description,Date");

                // Add data rows
                foreach (DataRow row in dt.Rows)
                {
                    csv.AppendLine($"\"{row["Username"]}\",\"{row["CategoryName"]}\",\"{row["CategoryType"]}\",\"{row["Amount"]}\",\"{row["Description"]}\",\"{Convert.ToDateTime(row["TransactionDate"]).ToString("yyyy-MM-dd")}\"");
                }

                // Send CSV file to browser
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Transactions_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
                Response.Charset = "";
                Response.ContentType = "application/text";
                Response.Output.Write(csv.ToString());
                Response.Flush();
                Response.End();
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
    
