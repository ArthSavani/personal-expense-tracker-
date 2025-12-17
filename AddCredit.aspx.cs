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
    public partial class AddCredit : System.Web.UI.Page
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
            string query = "SELECT CategoryID, CategoryName FROM Categories WHERE CategoryType = 'Income' ORDER BY CategoryName";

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

        protected void btnAddCredit_Click(object sender, EventArgs e)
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
                    lblMessage.Text = "Income added successfully!";
                    lblMessage.CssClass = "success-message";
                    ClearForm();
                }
                else
                {
                    lblMessage.Text = "Error adding income!";
                    lblMessage.CssClass = "error-message";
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
