<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewCharts.aspx.cs" Inherits="Personal_Expense_Tracker.ViewCharts" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>View Charts</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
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
        .charts-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(500px, 1fr));
            gap: 2rem;
            margin-top: 2rem;
        }
        .chart-card {
            background: white;
            padding: 1.5rem;
            border-radius: 10px;
            box-shadow: 0 5px 15px rgba(0, 0, 0, 0.08);
            text-align: center;
        }
        .chart-card h3 { margin-bottom: 1rem; color: #333; border-bottom: 2px solid #f8f9fa; padding-bottom: 0.5rem; }
        .chart-controls {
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
        .chart-container { position: relative; height: 300px; width: 100%; }
        @media (max-width: 768px) {
            .sidebar { width: 100%; height: auto; position: relative; }
            .main-content { margin-left: 0; }
            .charts-container { grid-template-columns: 1fr; }
            .chart-card { padding: 1rem; }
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
                    <li><a href="ViewCharts.aspx" class="active">View Charts</a></li>
                    <li><a href="Profile.aspx">Profile</a></li>
                    <li><asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click">Logout</asp:LinkButton></li>
                </ul>
            </div>

            <div class="main-content">
                <div class="content-header">
                    <h1>Financial Charts & Analytics</h1>
                </div>

                <div class="chart-controls">
                    <div class="form-group">
                        <label>Month: </label>
                        <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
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
                </div>

                <div class="charts-container">
                    <div class="chart-card">
                        <h3>Expense by Category</h3>
                        <div class="chart-container">
                            <canvas id="expenseChart"></canvas>
                        </div>
                    </div>

                    <div class="chart-card">
                        <h3>Income vs Expenses</h3>
                        <div class="chart-container">
                            <canvas id="incomeVsExpenseChart"></canvas>
                        </div>
                    </div>

                    <div class="chart-card">
                        <h3>Monthly Trend</h3>
                        <div class="chart-container">
                            <canvas id="monthlyTrendChart"></canvas>
                        </div>
                    </div>

                    <div class="chart-card">
                        <h3>Budget vs Actual</h3>
                        <div class="chart-container">
                            <canvas id="budgetVsActualChart"></canvas>
                        </div>
                    </div>
                </div>

                <!-- Hidden fields to store chart data -->
                <asp:HiddenField ID="hfExpenseData" runat="server" />
                <asp:HiddenField ID="hfIncomeVsExpenseData" runat="server" />
                <asp:HiddenField ID="hfMonthlyTrendData" runat="server" />
                <asp:HiddenField ID="hfBudgetVsActualData" runat="server" />
            </div>
        </div>

        <script type="text/javascript">
            function initializeCharts() {
                // Expense by Category Chart (Pie)
                const expenseData = JSON.parse(document.getElementById('<%= hfExpenseData.ClientID %>').value);
                if (expenseData && expenseData.labels && expenseData.data) {
                    new Chart(document.getElementById('expenseChart'), {
                        type: 'pie',
                        data: {
                            labels: expenseData.labels,
                            datasets: [{
                                data: expenseData.data,
                                backgroundColor: [
                                    '#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0', 
                                    '#9966FF', '#FF9F40', '#FF6384', '#C9CBCF'
                                ]
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false
                        }
                    });
                }

                // Income vs Expenses Chart (Bar)
                const incomeVsExpenseData = JSON.parse(document.getElementById('<%= hfIncomeVsExpenseData.ClientID %>').value);
                if (incomeVsExpenseData && incomeVsExpenseData.labels && incomeVsExpenseData.data) {
                    new Chart(document.getElementById('incomeVsExpenseChart'), {
                        type: 'bar',
                        data: {
                            labels: incomeVsExpenseData.labels,
                            datasets: [{
                                label: 'Amount',
                                data: incomeVsExpenseData.data,
                                backgroundColor: ['#28a745', '#dc3545']
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false
                        }
                    });
                }

                // Monthly Trend Chart (Line)
                const monthlyTrendData = JSON.parse(document.getElementById('<%= hfMonthlyTrendData.ClientID %>').value);
                if (monthlyTrendData && monthlyTrendData.labels && monthlyTrendData.income && monthlyTrendData.expenses) {
                    new Chart(document.getElementById('monthlyTrendChart'), {
                        type: 'line',
                        data: {
                            labels: monthlyTrendData.labels,
                            datasets: [
                                {
                                    label: 'Income',
                                    data: monthlyTrendData.income,
                                    borderColor: '#28a745',
                                    backgroundColor: 'rgba(40, 167, 69, 0.1)',
                                    tension: 0.4,
                                    fill: true
                                },
                                {
                                    label: 'Expenses',
                                    data: monthlyTrendData.expenses,
                                    borderColor: '#dc3545',
                                    backgroundColor: 'rgba(220, 53, 69, 0.1)',
                                    tension: 0.4,
                                    fill: true
                                }
                            ]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false
                        }
                    });
                }

                // Budget vs Actual Chart (Bar)
                const budgetVsActualData = JSON.parse(document.getElementById('<%= hfBudgetVsActualData.ClientID %>').value);
                if (budgetVsActualData && budgetVsActualData.labels && budgetVsActualData.budget && budgetVsActualData.actual) {
                    new Chart(document.getElementById('budgetVsActualChart'), {
                        type: 'bar',
                        data: {
                            labels: budgetVsActualData.labels,
                            datasets: [
                                {
                                    label: 'Budget',
                                    data: budgetVsActualData.budget,
                                    backgroundColor: '#007bff'
                                },
                                {
                                    label: 'Actual',
                                    data: budgetVsActualData.actual,
                                    backgroundColor: '#ffc107'
                                }
                            ]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            scales: {
                                x: {
                                    stacked: false,
                                },
                                y: {
                                    stacked: false
                                }
                            }
                        }
                    });
                }
            }

            // Initialize charts when page loads
            document.addEventListener('DOMContentLoaded', initializeCharts);
        </script>
    </form>
</body>
</html>
