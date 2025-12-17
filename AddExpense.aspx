<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddExpense.aspx.cs" Inherits="Personal_Expense_Tracker.AddExpense" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Add Expense</title>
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
            margin: 0 auto;
        }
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
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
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
                    <li><a href="AddExpense.aspx" class="active">Add Expense</a></li>
                    <li><a href="AddCredit.aspx">Add Income</a></li>
                    <li><a href="BudgetSettings.aspx">Budget Settings</a></li>
                    <li><a href="ViewCharts.aspx">View Charts</a></li>
                    <li><a href="Profile.aspx">Profile</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Add New Expense</h1>
                </div>

                <div class="form-container">
                    <div class="form-group">
                        <label>Category</label>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                        <label>Amount</label>
                        <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="0.00"></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <label>Description</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter expense description..."></asp:TextBox>
                    </div>
                    
                    <div class="form-group">
                        <asp:Button ID="btnAddExpense" runat="server" Text="Add Expense" CssClass="btn btn-primary" OnClick="btnAddExpense_Click" />
                    </div>
                    
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
