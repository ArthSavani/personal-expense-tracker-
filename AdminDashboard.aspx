<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="Personal_Expense_Tracker.AdminDashboard" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>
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
        .admin-stats {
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
        .stat-card.users { border-left-color: #28a745; }
        .stat-card.transactions { border-left-color: #dc3545; }
        .stat-card.income { border-left-color: #ffc107; }
        .stat-card.expenses { border-left-color: #17a2b8; }
        .stat-card h3 { font-size: 0.9rem; color: #666; margin-bottom: 0.5rem; text-transform: uppercase; letter-spacing: 1px; }
        .stat-card h2 { font-size: 2rem; font-weight: 700; color: #333; }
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
        .btn {
            padding: 0.5rem 1rem;
            border: none;
            border-radius: 5px;
            font-size: 0.8rem;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
        }
        .btn-danger { background: #dc3545; color: white; }
        .btn-danger:hover { background: #c82333; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .admin-stats { grid-template-columns: 1fr; }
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
                    <li><a href="AdminDashboard.aspx" class="active">Admin Dashboard</a></li>
                    <li><a href="ManageUsers.aspx">Manage Users</a></li>
                    <li><a href="ViewAllTransactions.aspx">All Transactions</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Admin Dashboard</h1>
                </div>

                <div class="admin-stats">
                    <div class="stat-card users">
                        <h3>Total Users</h3>
                        <h2><asp:Label ID="lblTotalUsers" runat="server" Text="0"></asp:Label></h2>
                    </div>
                    <div class="stat-card transactions">
                        <h3>Total Transactions</h3>
                        <h2><asp:Label ID="lblTotalTransactions" runat="server" Text="0"></asp:Label></h2>
                    </div>
                    <div class="stat-card income">
                        <h3>Total Income</h3>
                        <h2>$<asp:Label ID="lblTotalIncome" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                    <div class="stat-card expenses">
                        <h3>Total Expenses</h3>
                        <h2>$<asp:Label ID="lblTotalExpenses" runat="server" Text="0.00"></asp:Label></h2>
                    </div>
                </div>

                <div class="recent-users">
                    <h3>Recent Users</h3>
                    <asp:GridView ID="gvRecentUsers" runat="server" CssClass="data-grid" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Username" HeaderText="Username" />
                            <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="CreatedDate" HeaderText="Joined Date" DataFormatString="{0:MMM dd, yyyy}" />
                        </Columns>
                    </asp:GridView>
                </div>

                <div class="recent-transactions">
                    <h3>Recent Transactions</h3>
                    <asp:GridView ID="gvRecentTransactions" runat="server" CssClass="data-grid" AutoGenerateColumns="false">
                        <Columns>
                            <asp:BoundField DataField="Username" HeaderText="User" />
                            <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                            <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                            <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
