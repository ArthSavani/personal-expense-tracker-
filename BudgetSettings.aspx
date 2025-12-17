<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BudgetSettings.aspx.cs" Inherits="Personal_Expense_Tracker.BudgetSettings" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Budget Settings</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f8f9fa; color: #333; line-height: 1.6; }
        .dashboard-container { display: flex; min-height: 100vh; }
        .sidebar {
            width: 250px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            position: fixed;
            height: 100vh;
            overflow-y: auto;
        }
        .sidebar-header { padding: 2rem 1.5rem; border-bottom: 1px solid rgba(255, 255, 255, 0.1); }
        .sidebar-header h3 { margin-bottom: 0.5rem; font-weight: 600; }
        .sidebar-menu { list-style: none; padding: 1rem 0; }
        .sidebar-menu li { margin-bottom: 0.5rem; }
        .sidebar-menu a {
            display: block;
            padding: 0.75rem 1.5rem;
            color: white;
            text-decoration: none;
            transition: all 0.3s ease;
            border-left: 3px solid transparent;
        }
        .sidebar-menu a:hover, .sidebar-menu a.active {
            background: rgba(255, 255, 255, 0.1);
            border-left-color: #fff;
        }
        .main-content { flex: 1; margin-left: 250px; padding: 2rem; }
        .content-header { margin-bottom: 2rem; }
        .content-header h1 { color: #333; font-weight: 600; }
        .form-container {
            background: white;
            padding: 2rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            max-width: 600px;
            margin: 0 auto 2rem auto;
        }
        .form-container h3 { margin-bottom: 1.5rem; color: #333; border-bottom: 2px solid #f8f9fa; padding-bottom: 0.5rem; }
        .form-group { margin-bottom: 1.5rem; }
        .form-control {
            width: 100%;
            padding: 0.75rem 1rem;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 1rem;
            transition: border-color 0.3s ease;
        }
        .form-control:focus { outline: none; border-color: #667eea; box-shadow: 0 0 0 2px rgba(102, 126, 234, 0.1); }
        .btn {
            padding: 0.75rem 1.5rem;
            border: none;
            border-radius: 5px;
            font-size: 1rem;
            cursor: pointer;
            transition: all 0.3s ease;
            text-decoration: none;
            display: inline-block;
        }
        .btn-primary {
            background: #667eea;
            color: white;
            width: 100%;
        }
        .btn-primary:hover { background: #5a6fd8; transform: translateY(-1px); box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3); }
        .success-message { color: #28a745; text-align: center; margin-top: 1rem; display: block; }
        .error-message { color: #dc3545; text-align: center; margin-top: 1rem; display: block; }
        .budgets-list { margin-top: 2rem; }
        .budget-item {
            background: white;
            padding: 1.5rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 1rem;
            border-left: 4px solid #007bff;
        }
        .budget-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 1rem;
        }
        .budget-header h4 { margin: 0; color: #333; }
        .budget-month {
            background: #e9ecef;
            padding: 0.25rem 0.5rem;
            border-radius: 5px;
            font-size: 0.8rem;
            color: #666;
        }
        .budget-progress { margin-bottom: 1rem; }
        .progress-bar {
            width: 100%;
            height: 10px;
            background: #e9ecef;
            border-radius: 5px;
            overflow: hidden;
            margin-bottom: 0.5rem;
        }
        .progress-fill {
            height: 100%;
            background: #28a745;
            transition: width 0.3s ease;
        }
        .budget-stats {
            display: flex;
            justify-content: space-between;
            font-size: 0.9rem;
            color: #666;
        }
        .budget-actions { text-align: right; }
        .btn-delete {
            background: #dc3545;
            color: white;
            padding: 0.5rem 1rem;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            text-decoration: none;
            font-size: 0.8rem;
        }
        .btn-delete:hover { background: #c82333; }
        .no-budgets {
            text-align: center;
            padding: 3rem;
            background: white;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            color: #666;
        }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .budget-header { flex-direction: column; align-items: flex-start; }
            .budget-month { margin-top: 0.5rem; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">
            <div class="sidebar">
                <div class="sidebar-header">
                    <h3>Expense Tracker</h3>
                    <p>Welcome, <asp:Label ID="lblUsername" runat="server"></asp:Label></p>
                </div>
                <ul class="sidebar-menu">
                    <li><a href="UserDashboard.aspx">Dashboard</a></li>
                    <li><a href="AddExpense.aspx">Add Expense</a></li>
                    <li><a href="AddCredit.aspx">Add Income</a></li>
                    <li><a href="BudgetSettings.aspx" class="active">Budget Settings</a></li>
                    <li><a href="ViewCharts.aspx">View Charts</a></li>
                    <li><a href="Profile.aspx">Profile</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Budget Settings</h1>
                    <p>Set monthly budgets for different categories</p>
                </div>

                <div class="form-container">
                    <h3>Set New Budget</h3>
                    <div class="form-group">
                        <label>Category</label>
                        <asp:DropDownList ID="ddlCategories" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Budget Amount ($)</label>
                        <asp:TextBox ID="txtBudgetAmount" runat="server" CssClass="form-control" 
                            TextMode="Number" step="0.01" placeholder="0.00"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Budget Month</label>
                        <asp:TextBox ID="txtBudgetMonth" runat="server" CssClass="form-control" 
                            TextMode="Month"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <asp:Button ID="btnSaveBudget" runat="server" Text="Save Budget" 
                            CssClass="btn btn-primary" OnClick="btnSaveBudget_Click" />
                    </div>
                    
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>

                <div class="budgets-list">
                    <h3>Current Budgets</h3>
                    
                    <asp:Repeater ID="rptBudgets" runat="server" OnItemDataBound="rptBudgets_ItemDataBound">
                        <ItemTemplate>
                            <div class="budget-item">
                                <div class="budget-header">
                                    <h4><%# Eval("CategoryName") %></h4>
                                    <span class="budget-month"><%# Convert.ToDateTime(Eval("BudgetMonth")).ToString("MMM yyyy") %></span>
                                </div>
                                
                                <div class="budget-progress">
                                    <div class="progress-bar">
                                        <div class="progress-fill" id="progressFill" runat="server"></div>
                                    </div>
                                    <div class="budget-stats">
                                        <span>Spent: $<%# Eval("SpentAmount", "{0:F2}") %> / $<%# Eval("BudgetAmount", "{0:F2}") %></span>
                                        <span><%# Eval("PercentageUsed", "{0:F1}") %>%</span>
                                    </div>
                                </div>
                                
                                <div class="budget-actions">
                                    <asp:LinkButton ID="btnDeleteBudget" runat="server" 
                                        CssClass="btn-delete" 
                                        CommandArgument='<%# Eval("BudgetID") %>'
                                        OnCommand="btnDeleteBudget_Command"
                                        OnClientClick="return confirm('Are you sure you want to delete this budget?');">
                                        Delete
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    
                    <asp:Panel ID="pnlNoBudgets" runat="server" CssClass="no-budgets" Visible="false">
                        <p>No budgets set yet. Create your first budget above!</p>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
