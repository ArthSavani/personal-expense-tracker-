using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Personal_Expense_Tracker
{
    public partial class ViewCharts : System.Web.UI.Page
    {
        private string connectionString = WebConfigurationManager.ConnectionStrings["ExpenseDB"].ConnectionString;
        private JavaScriptSerializer serializer = new JavaScriptSerializer();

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
                LoadYears();
                ddlMonth.SelectedValue = DateTime.Now.Month.ToString();
                ddlYear.SelectedValue = DateTime.Now.Year.ToString();
                LoadCharts();
            }
        }

        private void LoadYears()
        {
            for (int year = DateTime.Now.Year; year >= DateTime.Now.Year - 5; year--)
            {
                ddlYear.Items.Add(new ListItem(year.ToString(), year.ToString()));
            }
        }

        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCharts();
        }

        protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCharts();
        }

        private void LoadCharts()
        {
            int userID = Convert.ToInt32(Session["UserID"]);
            int month = Convert.ToInt32(ddlMonth.SelectedValue);
            int year = Convert.ToInt32(ddlYear.SelectedValue);

            LoadExpenseChartData(userID, month, year);
            LoadIncomeVsExpenseChartData(userID, month, year);
            LoadMonthlyTrendChartData(userID, year);
            LoadBudgetVsActualChartData(userID, month, year);
        }

        private void LoadExpenseChartData(int userID, int month, int year)
        {
            string query = @"
            SELECT c.CategoryName, SUM(t.Amount) as TotalAmount
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID = @UserID 
            AND c.CategoryType = 'Expense'
            AND MONTH(t.TransactionDate) = @Month
            AND YEAR(t.TransactionDate) = @Year
            GROUP BY c.CategoryName
            HAVING SUM(t.Amount) > 0";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                var labels = new System.Collections.ArrayList();
                var data = new System.Collections.ArrayList();

                while (reader.Read())
                {
                    labels.Add(reader["CategoryName"].ToString());
                    data.Add(Convert.ToDecimal(reader["TotalAmount"]));
                }

                var chartData = new
                {
                    labels = labels.ToArray(),
                    data = data.ToArray()
                };

                hfExpenseData.Value = serializer.Serialize(chartData);
                reader.Close();
            }
        }

        private void LoadIncomeVsExpenseChartData(int userID, int month, int year)
        {
            string query = @"
            SELECT 
                'Income' as Type, ISNULL(SUM(Amount), 0) as Total
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID = @UserID 
            AND c.CategoryType = 'Income'
            AND MONTH(t.TransactionDate) = @Month
            AND YEAR(t.TransactionDate) = @Year
            UNION ALL
            SELECT 
                'Expense' as Type, ISNULL(SUM(Amount), 0) as Total
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID = @UserID 
            AND c.CategoryType = 'Expense'
            AND MONTH(t.TransactionDate) = @Month
            AND YEAR(t.TransactionDate) = @Year";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                var labels = new System.Collections.ArrayList();
                var data = new System.Collections.ArrayList();

                while (reader.Read())
                {
                    labels.Add(reader["Type"].ToString());
                    data.Add(Convert.ToDecimal(reader["Total"]));
                }

                var chartData = new
                {
                    labels = labels.ToArray(),
                    data = data.ToArray()
                };

                hfIncomeVsExpenseData.Value = serializer.Serialize(chartData);
                reader.Close();
            }
        }

        private void LoadMonthlyTrendChartData(int userID, int year)
        {
            string incomeQuery = @"
            SELECT MONTH(TransactionDate) as Month, ISNULL(SUM(Amount), 0) as Total
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID = @UserID 
            AND c.CategoryType = 'Income'
            AND YEAR(t.TransactionDate) = @Year
            GROUP BY MONTH(TransactionDate)
            ORDER BY MONTH(TransactionDate)";

            string expenseQuery = @"
            SELECT MONTH(TransactionDate) as Month, ISNULL(SUM(Amount), 0) as Total
            FROM Transactions t
            INNER JOIN Categories c ON t.CategoryID = c.CategoryID
            WHERE t.UserID = @UserID 
            AND c.CategoryType = 'Expense'
            AND YEAR(t.TransactionDate) = @Year
            GROUP BY MONTH(TransactionDate)
            ORDER BY MONTH(TransactionDate)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Get month names
                var monthNames = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
                var incomeData = new decimal[12];
                var expenseData = new decimal[12];

                // Initialize arrays
                for (int i = 0; i < 12; i++)
                {
                    incomeData[i] = 0;
                    expenseData[i] = 0;
                }

                // Load income data
                SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn);
                incomeCmd.Parameters.AddWithValue("@UserID", userID);
                incomeCmd.Parameters.AddWithValue("@Year", year);
                SqlDataReader incomeReader = incomeCmd.ExecuteReader();

                while (incomeReader.Read())
                {
                    int month = Convert.ToInt32(incomeReader["Month"]) - 1;
                    incomeData[month] = Convert.ToDecimal(incomeReader["Total"]);
                }
                incomeReader.Close();

                // Load expense data
                SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn);
                expenseCmd.Parameters.AddWithValue("@UserID", userID);
                expenseCmd.Parameters.AddWithValue("@Year", year);
                SqlDataReader expenseReader = expenseCmd.ExecuteReader();

                while (expenseReader.Read())
                {
                    int month = Convert.ToInt32(expenseReader["Month"]) - 1;
                    expenseData[month] = Convert.ToDecimal(expenseReader["Total"]);
                }
                expenseReader.Close();

                var chartData = new
                {
                    labels = monthNames,
                    income = incomeData,
                    expenses = expenseData
                };

                hfMonthlyTrendData.Value = serializer.Serialize(chartData);
            }
        }

        private void LoadBudgetVsActualChartData(int userID, int month, int year)
        {
            string query = @"
            SELECT 
                c.CategoryName,
                b.BudgetAmount as Budget,
                ISNULL(SUM(t.Amount), 0) as Actual
            FROM Budgets b
            INNER JOIN Categories c ON b.CategoryID = c.CategoryID
            LEFT JOIN Transactions t ON b.CategoryID = t.CategoryID 
                AND t.UserID = @UserID 
                AND MONTH(t.TransactionDate) = @Month
                AND YEAR(t.TransactionDate) = @Year
            WHERE b.UserID = @UserID
                AND MONTH(b.BudgetMonth) = @Month
                AND YEAR(b.BudgetMonth) = @Year
            GROUP BY c.CategoryName, b.BudgetAmount
            HAVING b.BudgetAmount > 0";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                var labels = new System.Collections.ArrayList();
                var budgetData = new System.Collections.ArrayList();
                var actualData = new System.Collections.ArrayList();

                while (reader.Read())
                {
                    labels.Add(reader["CategoryName"].ToString());
                    budgetData.Add(Convert.ToDecimal(reader["Budget"]));
                    actualData.Add(Convert.ToDecimal(reader["Actual"]));
                }

                var chartData = new
                {
                    labels = labels.ToArray(),
                    budget = budgetData.ToArray(),
                    actual = actualData.ToArray()
                };

                hfBudgetVsActualData.Value = serializer.Serialize(chartData);
                reader.Close();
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