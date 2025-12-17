<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserDashboard.aspx.cs" Inherits="Personal_Expense_Tracker.UserDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Dashboard</title>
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
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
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
        .stat-card.balance { border-left-color: #ffc107; }
        .stat-card h3 { font-size: 0.9rem; color: #666; margin-bottom: 0.5rem; text-transform: uppercase; letter-spacing: 1px; }
        .stat-card h2 { font-size: 2rem; font-weight: 700; color: #333; }
        .data-grid {
            width: 100%;
            background: white;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
        }
        .data-grid table { width: 100%; border-collapse: collapse; }
        .data-grid th, .data-grid td { padding: 1rem; text-align: left; border-bottom: 1px solid #eee; }
        .data-grid th { background: #f8f9fa; font-weight: 600; color: #333; }
        .data-grid tr:hover { background: #f8f9fa; }
        .alerts-section {
            background: white;
            padding: 1.5rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 2rem;
        }
        .alert-badge {
            background: #dc3545;
            color: white;
            padding: 0.25rem 0.5rem;
            border-radius: 20px;
            font-size: 0.8rem;
            margin-left: 0.5rem;
        }
        .alert-item {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 1rem;
            border-left: 4px solid #007bff;
            margin-bottom: 0.5rem;
            background: #f8f9fa;
            border-radius: 5px;
        }
        .alert-item.unread { background: #fff3cd; border-left-color: #ffc107; }
        .alert-item.read { opacity: 0.7; }
        .alert-content { flex: 1; }
        .alert-type { font-weight: 600; color: #333; font-size: 0.9rem; text-transform: uppercase; letter-spacing: 1px; }
        .mark-read-btn {
            background: #6c757d;
            color: white;
            padding: 0.5rem 1rem;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            text-decoration: none;
            font-size: 0.8rem;
        }
        .mark-read-btn:hover { background: #545b62; }
        .no-alerts { text-align: center; padding: 2rem; color: #666; }
        .success-message { color: #28a745; text-align: center; margin-top: 1rem; display: block; }
        .error-message { color: #dc3545; text-align: center; margin-top: 1rem; display: block; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .stats-grid { grid-template-columns: 1fr; }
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
                    <li><a href="Dashboard.aspx" class="active">Dashboard</a></li>
                    <li><a href="AddExpense.aspx">Add Expense</a></li>
                    <li><a href="AddCredit.aspx">Add Income</a></li>
                    <li><a href="BudgetSettings.aspx">Budget Settings</a></li>
                    <li><a href="ViewCharts.aspx">View Charts</a></li>
                    <li><a href="Profile.aspx">Profile</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Dashboard Overview</h1>
                </div>

                <div class="stats-grid">
                    <div class="stat-card income">
                        <h3>Total Income</h3>
                        <h2>$<asp:Label ID="lblTotalIncome" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                    <div class="stat-card expense">
                        <h3>Total Expenses</h3>
                        <h2>$<asp:Label ID="lblTotalExpense" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                    <div class="stat-card balance">
                        <h3>Balance</h3>
                        <h2>$<asp:Label ID="lblBalance" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                </div>

                <div class="alerts-section">
                    <h3>Recent Alerts <span class="alert-badge" id="alertCount" runat="server">0</span></h3>
                    <asp:Repeater ID="rptAlerts" runat="server">
                        <ItemTemplate>
                            <div class='alert-item <%# Convert.ToBoolean(Eval("IsRead")) ? "read" : "unread" %>'>
                                <div class="alert-content">
                                    <span class="alert-type"><%# Eval("AlertType") %></span>
                                    <p><%# Eval("AlertMessage") %></p>
                                    <small><%# Convert.ToDateTime(Eval("CreatedDate")).ToString("MMM dd, yyyy hh:mm tt") %></small>
                                </div>
                                <asp:LinkButton ID="btnMarkRead" runat="server" 
                                    CssClass="mark-read-btn" 
                                    CommandArgument='<%# Eval("AlertID") %>'
                                    OnCommand="btnMarkRead_Command"
                                    Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>'>
                                    Mark Read
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoAlerts" runat="server" CssClass="no-alerts" Visible="false">
                        <p>No alerts at the moment.</p>
                    </asp:Panel>
                </div>

                <div class="recent-transactions">
                    <h3>Recent Transactions</h3>
                    <asp:GridView ID="gvTransactions" runat="server" CssClass="data-grid" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>