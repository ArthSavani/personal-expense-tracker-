<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="Personal_Expense_Tracker.ManageUsers" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manage Users</title>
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
        .btn {
            padding: 0.5rem 1rem;
            border: none;
            border-radius: 5px;
            font-size: 0.8rem;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            margin: 0.2rem;
        }
        .btn-danger { background: #dc3545; color: white; }
        .btn-danger:hover { background: #c82333; }
        .btn-success { background: #28a745; color: white; }
        .btn-success:hover { background: #218838; }
        .btn-warning { background: #ffc107; color: #212529; }
        .btn-warning:hover { background: #e0a800; }
        .form-container {
            background: white;
            padding: 2rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 2rem;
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
        .btn-primary {
            background: #667eea;
            color: white;
            padding: 0.75rem 1.5rem;
            border: none;
            border-radius: 5px;
            font-size: 1rem;
            cursor: pointer;
        }
        .btn-primary:hover { background: #5a6fd8; }
        .success-message { color: #28a745; text-align: center; margin-top: 1rem; display: block; }
        .error-message { color: #dc3545; text-align: center; margin-top: 1rem; display: block; }
        .user-stats {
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
        .stat-card h3 { font-size: 0.9rem; color: #666; margin-bottom: 0.5rem; text-transform: uppercase; letter-spacing: 1px; }
        .stat-card h2 { font-size: 2rem; font-weight: 700; color: #333; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .user-stats { grid-template-columns: 1fr; }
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
                    <li><a href="ManageUsers.aspx" class="active">Manage Users</a></li>
                    <li><a href="ViewAllTransactions.aspx">All Transactions</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Manage Users</h1>
                </div>

                <div class="user-stats">
                    <div class="stat-card">
                        <h3>Total Users</h3>
                        <h2><asp:Label ID="lblTotalUsers" runat="server" Text="0"></asp:Label></h2>
                    </div>
                    <div class="stat-card">
                        <h3>Admin Users</h3>
                        <h2><asp:Label ID="lblAdminUsers" runat="server" Text="0"></asp:Label></h2>
                    </div>
                    <div class="stat-card">
                        <h3>Regular Users</h3>
                        <h2><asp:Label ID="lblRegularUsers" runat="server" Text="0"></asp:Label></h2>
                    </div>
                </div>

                <div class="form-container">
                    <h3>Add New User</h3>
                    <div class="form-group">
                        <label>Username</label>
                        <asp:TextBox ID="txtNewUsername" runat="server" CssClass="form-control" placeholder="Enter username"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Password</label>
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter password"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Full Name</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter full name"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" placeholder="Enter email"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>User Role</label>
                        <asp:DropDownList ID="ddlUserRole" runat="server" CssClass="form-control">
                            <asp:ListItem Value="false">Regular User</asp:ListItem>
                            <asp:ListItem Value="true">Administrator</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="btnAddUser" runat="server" Text="Add User" CssClass="btn-primary" OnClick="btnAddUser_Click" />
                    </div>
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>

                <div class="users-list">
                    <h3>All Users</h3>
                    <asp:GridView ID="gvUsers" runat="server" CssClass="data-grid" AutoGenerateColumns="false" 
                        OnRowCommand="gvUsers_RowCommand" DataKeyNames="UserID">
                        <Columns>
                            <asp:BoundField DataField="UserID" HeaderText="ID" />
                            <asp:BoundField DataField="Username" HeaderText="Username" />
                            <asp:BoundField DataField="FullName" HeaderText="Full Name" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:TemplateField HeaderText="Role">
                                <ItemTemplate>
                                    <asp:Label ID="lblRole" runat="server" 
                                        Text='<%# Convert.ToBoolean(Eval("IsAdmin")) ? "Administrator" : "Regular User" %>'
                                        CssClass='<%# Convert.ToBoolean(Eval("IsAdmin")) ? "badge badge-success" : "badge badge-primary" %>'>
                                    </asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CreatedDate" HeaderText="Joined Date" DataFormatString="{0:MMM dd, yyyy}" />
                            <asp:TemplateField HeaderText="Actions">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnToggleAdmin" runat="server" 
                                        CommandName="ToggleAdmin" 
                                        CommandArgument='<%# Eval("UserID") %>'
                                        CssClass='<%# Convert.ToBoolean(Eval("IsAdmin")) ? "btn btn-warning" : "btn btn-success" %>'
                                        Text='<%# Convert.ToBoolean(Eval("IsAdmin")) ? "Remove Admin" : "Make Admin" %>'
                                        OnClientClick="return confirm('Are you sure you want to change this user\\'s role?');">
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDeleteUser" runat="server" 
                                        CommandName="DeleteUser" 
                                        CommandArgument='<%# Eval("UserID") %>'
                                        CssClass="btn btn-danger"
                                        Text="Delete"
                                        OnClientClick="return confirm('Are you sure you want to delete this user? This will also delete all their transactions and budgets!');">
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
