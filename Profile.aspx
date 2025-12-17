<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Personal_Expense_Tracker.Profile" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Profile</title>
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
        .profile-container {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 2rem;
            margin-top: 2rem;
        }
        .profile-card, .stats-card {
            background: white;
            padding: 2rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
        }
        .profile-card h3, .stats-card h3 { margin-bottom: 1.5rem; color: #333; border-bottom: 2px solid #f8f9fa; padding-bottom: 0.5rem; }
        .form-group { margin-bottom: 1.5rem; }
        .form-label { display: block; margin-bottom: 0.5rem; font-weight: 600; color: #555; }
        .form-control {
            width: 100%;
            padding: 0.75rem 1rem;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 1rem;
            transition: border-color 0.3s ease;
        }
        .form-control:focus { outline: none; border-color: #667eea; box-shadow: 0 0 0 2px rgba(102, 126, 234, 0.1); }
        .form-control[readonly] { background-color: #f8f9fa; }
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
        }
        .btn-primary:hover { background: #5a6fd8; transform: translateY(-1px); box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3); }
        .btn-secondary {
            background: #6c757d;
            color: white;
        }
        .btn-secondary:hover { background: #545b62; }
        .success-message { color: #28a745; text-align: center; margin-top: 1rem; display: block; }
        .error-message { color: #dc3545; text-align: center; margin-top: 1rem; display: block; }
        .stats-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
        .stat-item { text-align: center; padding: 1rem; background: #f8f9fa; border-radius: 5px; }
        .stat-value { font-size: 1.5rem; font-weight: 700; color: #667eea; }
        .stat-label { font-size: 0.9rem; color: #666; margin-top: 0.5rem; }
        .password-section { border-top: 1px solid #eee; padding-top: 1.5rem; margin-top: 1.5rem; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .profile-container { grid-template-columns: 1fr; }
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
                    <li><a href="Dashboard.aspx">Dashboard</a></li>
                    <li><a href="AddExpense.aspx">Add Expense</a></li>
                    <li><a href="AddCredit.aspx">Add Income</a></li>
                    <li><a href="BudgetSettings.aspx">Budget Settings</a></li>
                    <li><a href="ViewCharts.aspx">View Charts</a></li>
                    <li><a href="Profile.aspx" class="active">Profile</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>User Profile</h1>
                </div>

                <div class="profile-container">
                    <div class="profile-card">
                        <h3>Personal Information</h3>
                        <div class="form-group">
                            <label class="form-label">Username</label>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label class="form-label">Full Name</label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label class="form-label">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" CssClass="btn btn-primary" OnClick="btnUpdateProfile_Click" />
                        </div>
                        <asp:Label ID="lblProfileMessage" runat="server"></asp:Label>

                        <div class="password-section">
                            <h4>Change Password</h4>
                            <div class="form-group">
                                <label class="form-label">Current Password</label>
                                <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label class="form-label">New Password</label>
                                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label class="form-label">Confirm New Password</label>
                                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" CssClass="btn btn-secondary" OnClick="btnChangePassword_Click" />
                            </div>
                            <asp:Label ID="lblPasswordMessage" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="stats-card">
                        <h3>Account Statistics</h3>
                        <div class="stats-grid">
                            <div class="stat-item">
                                <div class="stat-value"><asp:Label ID="lblTotalTransactions" runat="server" Text="0"></asp:Label></div>
                                <div class="stat-label">Total Transactions</div>
                            </div>
                            <div class="stat-item">
                                <div class="stat-value"><asp:Label ID="lblMemberSince" runat="server" Text="0"></asp:Label></div>
                                <div class="stat-label">Member Since (Days)</div>
                            </div>
                            <div class="stat-item">
                                <div class="stat-value">$<asp:Label ID="lblLifetimeIncome" runat="server" Text="0.00"></asp:Label></div>
                                <div class="stat-label">Lifetime Income</div>
                            </div>
                            <div class="stat-item">
                                <div class="stat-value">$<asp:Label ID="lblLifetimeExpenses" runat="server" Text="0.00"></asp:Label></div>
                                <div class="stat-label">Lifetime Expenses</div>
                            </div>
                        </div>

                        <div style="margin-top: 2rem;">
                            <h4>Recent Activity</h4>
                            <asp:GridView ID="gvRecentActivity" runat="server" CssClass="data-grid" AutoGenerateColumns="false" Width="100%">
                                <Columns>
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:C}" />
                                    <asp:BoundField DataField="TransactionDate" HeaderText="Date" DataFormatString="{0:MMM dd}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
