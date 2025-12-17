using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Personal_Expense_Tracker
{
    public partial class BudgetSettings : System.Web.UI.Page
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
                LoadBudgets();
                txtBudgetMonth.Text = DateTime.Now.ToString("yyyy-MM");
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

                ddlCategories.DataSource = dt;
                ddlCategories.DataTextField = "CategoryName";
                ddlCategories.DataValueField = "CategoryID";
                ddlCategories.DataBind();
                ddlCategories.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Category", ""));
            }
        }

        private void LoadBudgets()
        {
            int userID = Convert.ToInt32(Session["UserID"]);

            string query = @"
            SELECT 
                b.BudgetID,
                c.CategoryName,
                b.BudgetAmount,
                b.BudgetMonth,
                ISNULL(SUM(t.Amount), 0) as SpentAmount,
                CASE 
                    WHEN b.BudgetAmount > 0 THEN 
                        (ISNULL(SUM(t.Amount), 0) / b.BudgetAmount) * 100 
                    ELSE 0 
                END as PercentageUsed
            FROM Budgets b
            INNER JOIN Categories c ON b.CategoryID = c.CategoryID
            LEFT JOIN Transactions t ON b.CategoryID = t.CategoryID 
                AND t.UserID = @UserID 
                AND MONTH(t.TransactionDate) = MONTH(b.BudgetMonth)
                AND YEAR(t.TransactionDate) = YEAR(b.BudgetMonth)
            WHERE b.UserID = @UserID
            GROUP BY b.BudgetID, c.CategoryName, b.BudgetAmount, b.BudgetMonth
            ORDER BY b.BudgetMonth DESC, c.CategoryName";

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
                    rptBudgets.DataSource = dt;
                    rptBudgets.DataBind();
                    pnlNoBudgets.Visible = false;
                }
                else
                {
                    pnlNoBudgets.Visible = true;
                }
            }
        }

        protected void btnSaveBudget_Click(object sender, EventArgs e)
        {
            if (ddlCategories.SelectedValue == "" || string.IsNullOrEmpty(txtBudgetAmount.Text) || string.IsNullOrEmpty(txtBudgetMonth.Text))
            {
                lblMessage.Text = "Please fill all fields!";
                lblMessage.CssClass = "error-message";
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            int categoryID = Convert.ToInt32(ddlCategories.SelectedValue);
            decimal budgetAmount = Convert.ToDecimal(txtBudgetAmount.Text);
            DateTime budgetMonth = Convert.ToDateTime(txtBudgetMonth.Text + "-01");

            // Check if budget already exists for this category and month
            string checkQuery = "SELECT COUNT(*) FROM Budgets WHERE UserID = @UserID AND CategoryID = @CategoryID AND BudgetMonth = @BudgetMonth";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@UserID", userID);
                checkCmd.Parameters.AddWithValue("@CategoryID", categoryID);
                checkCmd.Parameters.AddWithValue("@BudgetMonth", budgetMonth);

                int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existingCount > 0)
                {
                    lblMessage.Text = "Budget already exists for this category and month!";
                    lblMessage.CssClass = "error-message";
                    return;
                }

                // Insert new budget
                string insertQuery = "INSERT INTO Budgets (UserID, CategoryID, BudgetAmount, BudgetMonth) VALUES (@UserID, @CategoryID, @BudgetAmount, @BudgetMonth)";

                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@UserID", userID);
                insertCmd.Parameters.AddWithValue("@CategoryID", categoryID);
                insertCmd.Parameters.AddWithValue("@BudgetAmount", budgetAmount);
                insertCmd.Parameters.AddWithValue("@BudgetMonth", budgetMonth);

                int result = insertCmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblMessage.Text = "Budget saved successfully!";
                    lblMessage.CssClass = "success-message";
                    LoadBudgets();
                    ClearForm();
                }
                else
                {
                    lblMessage.Text = "Error saving budget!";
                    lblMessage.CssClass = "error-message";
                }
            }
        }

        protected void btnDeleteBudget_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            int budgetID = Convert.ToInt32(e.CommandArgument);

            string query = "DELETE FROM Budgets WHERE BudgetID = @BudgetID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BudgetID", budgetID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadBudgets();

            lblMessage.Text = "Budget deleted successfully!";
            lblMessage.CssClass = "success-message";
        }

        protected void rptBudgets_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item ||
                e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
            {
                DataRowView row = (DataRowView)e.Item.DataItem;
                decimal percentageUsed = Convert.ToDecimal(row["PercentageUsed"]);

                HtmlGenericControl progressFill = (HtmlGenericControl)e.Item.FindControl("progressFill");

                if (progressFill != null)
                {
                    progressFill.Style["width"] = Math.Min(percentageUsed, 100) + "%";

                    if (percentageUsed >= 100)
                    {
                        progressFill.Style["background-color"] = "#dc3545";
                    }
                    else if (percentageUsed >= 80)
                    {
                        progressFill.Style["background-color"] = "#ffc107";
                    }
                    else
                    {
                        progressFill.Style["background-color"] = "#28a745";
                    }
                }
            }
        }

        private void ClearForm()
        {
            ddlCategories.SelectedIndex = 0;
            txtBudgetAmount.Text = "";
            txtBudgetMonth.Text = DateTime.Now.ToString("yyyy-MM");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
