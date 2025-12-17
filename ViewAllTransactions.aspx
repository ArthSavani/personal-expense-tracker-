<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewAllTransactions.aspx.cs" Inherits="Personal_Expense_Tracker.ViewAllTransactions" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>All Transactions</title>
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
        .data-grid {
            width: 100%;
            background: white;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 2rem;
        }
        .data-grid table { width: 100%; border-collapse: collapse; }
        .data-grid th, .data-grid td { padding: 1rem; text-align: left; border-bottom: 1px solid #eee; }
        .data-grid th { background: #f8f9fa; font-weight: 600; color: #333; }
        .data-grid tr:hover { background: #f8f9fa; }
        .filter-controls {
            background: white;
            padding: 1.5rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 2rem;
        }
        .form-group { margin-bottom: 1rem; display: inline-block; margin-right: 1rem; }
        .form-control {
            padding: 0.5rem 1rem;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 1rem;
        }
        .btn {
            padding: 0.5rem 1rem;
            border: none;
            border-radius: 5px;
            font-size: 1rem;
            cursor: pointer;
            transition: all 0.3s ease;
            background: #667eea;
            color: white;
        }
        .btn:hover { background: #5a6fd8; }
        .btn-danger { background: #dc3545; }
        .btn-danger:hover { background: #c82333; }
        .transaction-stats {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 1.5rem;
            margin-bottom: 2rem;
        }
        .stat-card {
            background: white;
            padding: 1.5rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            text-align: center;
            border-left: 4px solid #007bff;
        }
        .stat-card.income { border-left-color: #28a745; }
        .stat-card.expense { border-left-color: #dc3545; }
        .stat-card.total { border-left-color: #ffc107; }
        .stat-card h3 { font-size: 0.9rem; color: #666; margin-bottom: 0.5rem; text-transform: uppercase; letter-spacing: 1px; }
        .stat-card h2 { font-size: 2rem; font-weight: 700; color: #333; }
        .amount-income { color: #28a745; font-weight: bold; }
        .amount-expense { color: #dc3545; font-weight: bold; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .transaction-stats { grid-template-columns: 1fr; }
            .form-group { display: block; margin-right: 0; margin-bottom: 1rem; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard-container">
            <div class="sidebar">
                <div class="sidebar-header">
                    <h3>Expense Tracker</h3>
                    <p>Welcome, <asp:Label ID="lblUsername" runat="server"></asp:Label> (Admin)</p>
                </div>
                <ul class="sidebar-menu">
                    <li><a href="AdminDashboard.aspx">Admin Dashboard</a></li>
                    <li><a href="ManageUsers.aspx">Manage Users</a></li>
                    <li><a href="ViewAllTransactions.aspx" class="active">All Transactions</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>All Transactions</h1>
                </div>

                <div class="transaction-stats">
                    <div class="stat-card total">
                        <h3>Total Transactions</h3>
                        <h2><asp:Label ID="lblTotalTransactions" runat="server" Text="0"></asp:Label></h2>
                    </div>
                    <div class="stat-card income">
                        <h3>Total Income</h3>
                        <h2>$<asp:Label ID="lblTotalIncome" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                    <div class="stat-card expense">
                        <h3>Total Expenses</h3>
                        <h2>$<asp:Label ID="lblTotalExpenses" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                </div>

                <div class="filter-controls">
                    <div class="form-group">
                        <label>User: </label>
                        <asp:DropDownList ID="ddlUsers" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged">
                            <asp:ListItem Value="">All Users</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <label>Type: </label>
                        <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                            <asp:ListItem Value="">All Types</asp:ListItem>
                            <asp:ListItem Value="Income">Income</asp:ListItem>
                            <asp:ListItem Value="Expense">Expense</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <label>Month: </label>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                            <asp:ListItem Value="">All Months</asp:ListItem>
                            <asp:ListItem Value="1">January</asp:ListItem>
                            <asp:ListItem Value="2">February</asp:ListItem>
                            <asp:ListItem Value="3">March</asp:ListItem>
                            <asp:ListItem Value="4">April</asp:ListItem>
                            <asp:ListItem Value="5">May</asp:ListItem>
                            <asp:ListItem Value="6">June</asp:ListItem>
                            <asp:ListItem Value="7">July</asp:ListItem>
                            <asp:ListItem Value="8">August</asp:ListItem>
                            <asp:ListItem Value="9">September</asp:ListItem>
                            <asp:ListItem Value="10">October</asp:ListItem>
                            <asp:ListItem Value="11">November</asp:ListItem>
                            <asp:ListItem Value="12">December</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <label>Year: </label>
                        <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="btnExport" runat="server" Text="Export to CSV" CssClass="btn" OnClick="btnExport_Click" />
                    </div>
                </div>

                <div class="transactions-list">
                    <h3>Transaction Details</h3>
                    <asp:GridView ID="gvTransactions" runat="server" CssClass="data-grid" AutoGenerateColumns="false"
                        OnRowCommand="gvTransactions_RowCommand" DataKeyNames="TransactionID" AllowPaging="true" PageSize="15"
                        OnPageIndexChanging="gvTransactions_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="TransactionID" HeaderText="ID" />
                            <asp:BoundField DataField="Username" HeaderText="User" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <span class='<%# Eval("CategoryType").ToString() == "Income" ? "amount-income" : "amount-expense" %>'>
                                        <%# Eval("CategoryType").ToString() == "Income" ? "+" : "-" %>$<%# Eval("Amount", "{0:F2}") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDeleteTransaction" runat="server" 
                                        CommandName="DeleteTransaction" 
                                        CommandArgument='<%# Eval("TransactionID") %>'
                                        CssClass="btn btn-danger"
                                        Text="Delete"
                                        OnClientClick="return confirm('Are you sure you want to delete this transaction?');">
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="grid-pager" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
