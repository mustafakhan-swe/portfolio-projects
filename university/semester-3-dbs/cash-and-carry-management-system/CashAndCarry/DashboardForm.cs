using System;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class DashboardForm : Form
    {
        private readonly string userName;
        private readonly string userRole;

        private Label? pageTitle;
        private Label? profileLabel;

        private Panel? contentPanel;
        private Control? dashboardContent;

        private ComboBox cmbDateFilter = new ComboBox();
        private DateTimePicker dtpFrom = new DateTimePicker();
        private DateTimePicker dtpTo = new DateTimePicker();

        private FlowLayoutPanel? analyticsCards;
        private FlowLayoutPanel? summaryCards;
        private Label? lblAnalyticsRange;

        private Button? activeMenuButton;

        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;
        private readonly Color sidebarColor = AppTheme.Sidebar;

        public bool LogoutRequested { get; private set; } = false;

        public DashboardForm(string name, string role)
        {
            InitializeComponent();

            userName = name;
            userRole = role;

            CreateDashboard();
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
        }

        private void CreateDashboard()
        {
            SuspendLayout();
            Controls.Clear();

            Text = "Cash and Carry - Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1280, 800);
            MinimumSize = new Size(900, 620);
            BackColor = AppTheme.Background;
            ForeColor = AppTheme.TextPrimary;
            Font = AppTheme.NormalFont;
            WindowState = FormWindowState.Maximized;
            AppTheme.StyleForm(this);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(20, 14, 20, 14)
            };

            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = sidebarColor
            };

            Controls.Add(contentPanel);
            Controls.Add(sidebar);

            CreateSidebar(sidebar);
            CreateMainContent(contentPanel);

            ResumeLayout();
        }

        // SIDEBAR
        private void CreateSidebar(Panel sidebar)
        {
            TableLayoutPanel sideLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = sidebarColor,
                Padding = new Padding(0)
            };

            sideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            sidebar.Controls.Add(sideLayout);

            Panel brandPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = sidebarColor,
                Padding = new Padding(20, 0, 20, 0)
            };

            Label brand = new Label
            {
                Text = "CASH AND CARRY",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            brandPanel.Controls.Add(brand);
            sideLayout.Controls.Add(brandPanel, 0, 0);

            Label menuLabel = new Label
            {
                Text = "MAIN MENU",
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 0, 0),
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            sideLayout.Controls.Add(menuLabel, 0, 1);

            FlowLayoutPanel menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 4, 10, 10),
                BackColor = sidebarColor
            };

            sideLayout.Controls.Add(menu, 0, 2);

            AddMenuButton(menu, "Dashboard");

            if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                AddMenuButton(menu, "Products");
                AddMenuButton(menu, "Categories");
                AddMenuButton(menu, "Suppliers");
                AddMenuButton(menu, "Customers");
                AddMenuButton(menu, "Purchases");
                AddMenuButton(menu, "Sales");
                AddMenuButton(menu, "User Accounts");
                AddMenuButton(menu, "Reports");
            }
            else if (userRole.Equals("Cashier", StringComparison.OrdinalIgnoreCase))
            {
                AddMenuButton(menu, "Products");
                AddMenuButton(menu, "Customers");
                AddMenuButton(menu, "Sales");
                AddMenuButton(menu, "Reports");
            }
        }

        // MAIN DASHBOARD CONTENT
        private void CreateMainContent(Panel panel)
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = background,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            panel.Controls.Add(mainLayout);

            // ── HEADER with Logout ──
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(6, 0, 6, 0)
            };

            TableLayoutPanel headerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            pageTitle = new Label
            {
                Text = "Dashboard",
                Dock = DockStyle.Fill,
                Font = AppTheme.DashboardTitleFont,
                ForeColor = AppTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0),
                AutoEllipsis = true,
                BackColor = AppTheme.CardBackground
            };

            profileLabel = new Label
            {
                Text = userName + "  |  " + userRole,
                Dock = DockStyle.Fill,
                ForeColor = green,
                Font = AppTheme.SubHeadingFont,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 10, 0),
                AutoEllipsis = true,
                BackColor = AppTheme.CardBackground
            };

            Button logoutBtn = new Button
            {
                Text = "Logout",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.Danger,
                BackColor = AppTheme.CardBackground,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 14, 0, 14),
                UseVisualStyleBackColor = false
            };
            logoutBtn.FlatAppearance.BorderSize = 1;
            logoutBtn.FlatAppearance.BorderColor = Color.FromArgb(240, 210, 210);
            logoutBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 240);
            logoutBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(250, 225, 225);
            logoutBtn.Click += (s, e) => Logout();

            headerLayout.Controls.Add(pageTitle, 0, 0);
            headerLayout.Controls.Add(profileLabel, 1, 0);
            headerLayout.Controls.Add(logoutBtn, 2, 0);

            header.Controls.Add(headerLayout);

            // ── WELCOME ──
            Panel welcomePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(4, 4, 4, 6)
            };

            Label welcome = new Label
            {
                Text = "Welcome, " + userName + "!",
                Dock = DockStyle.Top,
                Height = 52,
                Font = AppTheme.WelcomeFont,
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label description = new Label
            {
                Text = "Cash and Carry Management System",
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                TextAlign = ContentAlignment.TopLeft
            };

            welcomePanel.Controls.Add(description);
            welcomePanel.Controls.Add(welcome);

            // ── DATE FILTER ──
            Panel filterWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 4, 0, 8)
            };

            filterWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    filterWrapper.Width - 1, filterWrapper.Height - 1);
            };

            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(4, 0, 4, 0),
                WrapContents = true,
                AutoScroll = false
            };

            Label filterLabel = new Label
            {
                Text = "Analytics Period:",
                AutoSize = true,
                Font = AppTheme.SubHeadingFont,
                ForeColor = green,
                Margin = new Padding(4, 10, 10, 0)
            };

            cmbDateFilter = new ComboBox
            {
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.NormalFont,
                Margin = new Padding(0, 6, 12, 6)
            };

            cmbDateFilter.Items.AddRange(new object[]
            {
                "Today",
                "Yesterday",
                "Last 3 Days",
                "Last 7 Days",
                "Last 15 Days",
                "This Month",
                "Last Month",
                "Custom Range",
                "All"
            });

            cmbDateFilter.SelectedIndex = 0;

            dtpFrom = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Enabled = false,
                Font = AppTheme.NormalFont,
                Margin = new Padding(0, 6, 10, 6)
            };

            dtpTo = new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Enabled = false,
                Font = AppTheme.NormalFont,
                Margin = new Padding(0, 6, 10, 6)
            };

            cmbDateFilter.SelectedIndexChanged += (s, e) =>
            {
                bool custom = cmbDateFilter.Text == "Custom Range";
                dtpFrom.Enabled = custom;
                dtpTo.Enabled = custom;
                RefreshAnalytics();
            };

            dtpFrom.ValueChanged += (s, e) => RefreshAnalytics();
            dtpTo.ValueChanged += (s, e) => RefreshAnalytics();

            filterPanel.Controls.Add(filterLabel);
            filterPanel.Controls.Add(cmbDateFilter);
            filterPanel.Controls.Add(new Label
            {
                Text = "From:",
                AutoSize = true,
                Font = AppTheme.NormalFont,
                Margin = new Padding(4, 10, 4, 0)
            });
            filterPanel.Controls.Add(dtpFrom);
            filterPanel.Controls.Add(new Label
            {
                Text = "To:",
                AutoSize = true,
                Font = AppTheme.NormalFont,
                Margin = new Padding(4, 10, 4, 0)
            });
            filterPanel.Controls.Add(dtpTo);

            filterWrapper.Controls.Add(filterPanel);

            // ── BODY ──
            FlowLayoutPanel body = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = background,
                Padding = new Padding(2, 6, 2, 6),
                Margin = new Padding(0)
            };

            Label analyticsHeading = new Label
            {
                Text = "BUSINESS ANALYTICS",
                AutoSize = true,
                Font = AppTheme.SectionFont,
                ForeColor = green,
                Margin = new Padding(6, 10, 6, 2)
            };

            lblAnalyticsRange = new Label
            {
                Text = "Today",
                AutoSize = true,
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.TextSecondary,
                Margin = new Padding(6, 0, 6, 6)
            };

            analyticsCards = new FlowLayoutPanel
            {
                AutoSize = false,
                Width = 1000,
                Height = 160,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = background,
                Margin = new Padding(0),
                Padding = new Padding(2),
                AutoScroll = false
            };

            Label inventoryHeading = new Label
            {
                Text = "INVENTORY & RECORDS",
                AutoSize = true,
                Font = AppTheme.SectionFont,
                ForeColor = green,
                Margin = new Padding(6, 16, 6, 6)
            };

            summaryCards = new FlowLayoutPanel
            {
                AutoSize = false,
                Width = 1000,
                Height = 200,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = background,
                Padding = new Padding(2),
                Margin = new Padding(0),
                AutoScroll = false
            };

            FlowLayoutPanel cards = summaryCards;

            AddSummaryCard(cards, "TOTAL PRODUCTS",
                "Products in inventory", GetTableCount("PRODUCT"));

            AddSummaryCard(cards, "TOTAL CUSTOMERS",
                "Registered customers", GetTableCount("CUSTOMER"));

            AddSummaryCard(cards, "TOTAL SALES",
                "All sales transactions", GetTableCount("SALE"));

            AddSummaryCard(cards, "TOTAL PURCHASES",
                "All purchase transactions", GetTableCount("PURCHASE"));

            if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                AddSummaryCard(cards, "TOTAL SUPPLIERS",
                    "Supplier records", GetTableCount("SUPPLIER"));

                AddSummaryCard(cards, "TOTAL USERS",
                    "System accounts", GetTableCount("USER_ACCOUNT"));
            }

            body.Controls.Add(analyticsHeading);
            body.Controls.Add(lblAnalyticsRange);
            body.Controls.Add(analyticsCards);
            body.Controls.Add(inventoryHeading);
            body.Controls.Add(cards);

            body.SizeChanged += (s, e) =>
            {
                if (analyticsCards == null || summaryCards == null)
                    return;

                int availableWidth = Math.Max(300, body.ClientSize.Width - 30);

                analyticsCards.Width = availableWidth;
                summaryCards.Width = availableWidth;

                ResizeDashboardCards(analyticsCards);
                ResizeDashboardCards(summaryCards);
            };

            mainLayout.Controls.Add(header, 0, 0);
            mainLayout.Controls.Add(welcomePanel, 0, 1);
            mainLayout.Controls.Add(filterWrapper, 0, 2);
            mainLayout.Controls.Add(body, 0, 3);

            dashboardContent = mainLayout;

            RefreshAnalytics();

            ResizeDashboardCards(analyticsCards);
            ResizeDashboardCards(summaryCards);
        }

        // ── LOGOUT ──
        private void Logout()
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LogoutRequested = true;
                Close();
            }
        }

        private void RefreshAnalytics()
        {
            if (analyticsCards == null || cmbDateFilter.SelectedItem == null)
                return;

            analyticsCards.Controls.Clear();

            DateTime fromDate = DateTime.Today;
            DateTime toDate = DateTime.Today;
            bool showAll = false;

            switch (cmbDateFilter.Text)
            {
                case "Today":
                    fromDate = DateTime.Today;
                    toDate = DateTime.Today;
                    break;

                case "Yesterday":
                    fromDate = DateTime.Today.AddDays(-1);
                    toDate = fromDate;
                    break;

                case "Last 3 Days":
                    fromDate = DateTime.Today.AddDays(-2);
                    toDate = DateTime.Today;
                    break;

                case "Last 7 Days":
                    fromDate = DateTime.Today.AddDays(-6);
                    toDate = DateTime.Today;
                    break;

                case "Last 15 Days":
                    fromDate = DateTime.Today.AddDays(-14);
                    toDate = DateTime.Today;
                    break;

                case "This Month":
                    fromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    toDate = DateTime.Today;
                    break;

                case "Last Month":
                    fromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
                    toDate = fromDate.AddMonths(1).AddDays(-1);
                    break;

                case "Custom Range":
                    fromDate = dtpFrom.Value.Date;
                    toDate = dtpTo.Value.Date;

                    if (fromDate > toDate)
                    {
                        lblAnalyticsRange!.Text = "Invalid date range";
                        return;
                    }
                    break;

                case "All":
                    showAll = true;
                    break;
            }

            string rangeText = showAll
                ? "All Records"
                : fromDate.ToString("dd-MMM-yyyy") + " to " +
                  toDate.ToString("dd-MMM-yyyy");

            lblAnalyticsRange!.Text = "Period: " + rangeText;

            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string query = @"
    SELECT
        NVL((
            SELECT SUM(SD.QUANTITY * SD.SELLING_PRICE)
            FROM SALE S
            JOIN SALE_DETAILS SD ON S.SALE_ID = SD.SALE_ID
            WHERE (:showAll = 1 OR
                  (S.SALE_DATE >= :fromDate AND S.SALE_DATE < :toDate + 1))
        ), 0) AS REVENUE,

        NVL((
            SELECT SUM(PD.QUANTITY * PD.PURCHASE_PRICE)
            FROM PURCHASE P
            JOIN PURCHASE_DETAILS PD ON P.PURCHASE_ID = PD.PURCHASE_ID
            WHERE (:showAll = 1 OR
                  (P.PURCHASE_DATE >= :fromDate AND P.PURCHASE_DATE < :toDate + 1))
        ), 0) AS PURCHASE_AMOUNT,

        NVL((
            SELECT SUM(SD.QUANTITY * (SD.SELLING_PRICE - PR.PURCHASE_PRICE))
            FROM SALE S
            JOIN SALE_DETAILS SD ON S.SALE_ID = SD.SALE_ID
            JOIN PRODUCT PR ON SD.PRODUCT_ID = PR.PRODUCT_ID
            WHERE (:showAll = 1 OR
                  (S.SALE_DATE >= :fromDate AND S.SALE_DATE < :toDate + 1))
        ), 0) AS GROSS_PROFIT,

        (
            SELECT COUNT(*)
            FROM SALE S
            WHERE (:showAll = 1 OR
                  (S.SALE_DATE >= :fromDate AND S.SALE_DATE < :toDate + 1))
        ) AS TRANSACTIONS
    FROM DUAL";

                using OracleCommand cmd = new OracleCommand(query, con);
                cmd.BindByName = true;

                cmd.Parameters.Add("showAll", OracleDbType.Int32).Value = showAll ? 1 : 0;
                cmd.Parameters.Add("fromDate", OracleDbType.Date).Value = fromDate;
                cmd.Parameters.Add("toDate", OracleDbType.Date).Value = toDate;

                using OracleDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    decimal revenue = Convert.ToDecimal(reader["REVENUE"]);
                    decimal purchases = Convert.ToDecimal(reader["PURCHASE_AMOUNT"]);
                    decimal profit = Convert.ToDecimal(reader["GROSS_PROFIT"]);
                    int transactions = Convert.ToInt32(reader["TRANSACTIONS"]);

                    AddAnalyticsCard("SALES REVENUE", revenue);
                    AddAnalyticsCard("PURCHASE AMOUNT", purchases);
                    AddAnalyticsCard("GROSS PROFIT", profit);
                    AddAnalyticsCard("SALES TRANSACTIONS", transactions);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard analytics.\n" + ex.Message,
                    "Analytics Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if (analyticsCards != null)
                ResizeDashboardCards(analyticsCards);
        }

        private void AddAnalyticsCard(string heading, decimal amount)
        {
            Panel card = new Panel
            {
                Size = new Size(240, 130),
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(8),
                Padding = new Padding(20, 16, 20, 16),
                BorderStyle = BorderStyle.None
            };

            card.Paint += (s, e) =>
            {
                using Pen borderPen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0,
                    card.Width - 1, card.Height - 1);

                using SolidBrush accent = new SolidBrush(AppTheme.Primary);
                e.Graphics.FillRectangle(accent, 0, 0, 4, card.Height);
            };

            Label title = new Label
            {
                Text = heading,
                Dock = DockStyle.Top,
                Height = 22,
                Font = AppTheme.CardTitleFont,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            };

            string displayValue = heading.Contains("TRANSACTION")
                ? amount.ToString("N0")
                : "Rs. " + amount.ToString("N2");

            Label value = new Label
            {
                Text = displayValue,
                Dock = DockStyle.Fill,
                Font = AppTheme.CardValueFont,
                ForeColor = AppTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(value);
            card.Controls.Add(title);

            analyticsCards!.Controls.Add(card);
        }

        private void AddAnalyticsCard(string heading, int count)
        {
            AddAnalyticsCard(heading, Convert.ToDecimal(count));
        }

        // OPEN PRODUCTS
        private void OpenProducts()
        {
            if (contentPanel == null) return;

            pageTitle!.Text = "Products";
            contentPanel.Controls.Clear();

            ProductsForm productsForm = new ProductsForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(productsForm);
            productsForm.Show();
        }

        // OPEN CATEGORIES
        private void OpenCategories()
        {
            if (contentPanel == null) return;

            pageTitle!.Text = "Categories";
            contentPanel.Controls.Clear();

            CategoriesForm categoriesForm = new CategoriesForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(categoriesForm);
            categoriesForm.Show();
        }

        // OPEN SUPPLIERS
        private void OpenSuppliers()
        {
            if (contentPanel == null) return;

            pageTitle!.Text = "Suppliers";
            contentPanel.Controls.Clear();

            SuppliersForm suppliersForm = new SuppliersForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(suppliersForm);
            suppliersForm.Show();
        }

        // OPEN CUSTOMERS
        private void OpenCustomers()
        {
            if (contentPanel == null) return;

            pageTitle!.Text = "Customers";
            contentPanel.Controls.Clear();

            CustomersForm customersForm = new CustomersForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(customersForm);
            customersForm.Show();
        }

        private void OpenPurchases()
        {
            if (contentPanel == null) return;

            contentPanel.Controls.Clear();

            PurchasesForm purchasesForm = new PurchasesForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(purchasesForm);
            purchasesForm.Show();

            pageTitle!.Text = "Purchases";
        }

        // OPEN SALES
        private void OpenSales()
        {
            if (contentPanel == null) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = @"
                SELECT USER_ID
                FROM USER_ACCOUNT
                WHERE UPPER(USER_NAME) = UPPER(:username)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "username", OracleDbType.Varchar2
                        ).Value = userName;

                        object? result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Logged-in user ID not found.");
                            return;
                        }

                        string userId = Convert.ToString(result)!;

                        contentPanel.Controls.Clear();

                        SalesForm salesForm = new SalesForm(userId)
                        {
                            TopLevel = false,
                            FormBorderStyle = FormBorderStyle.None,
                            Dock = DockStyle.Fill,
                            WindowState = FormWindowState.Normal
                        };

                        contentPanel.Controls.Add(salesForm);
                        salesForm.Show();

                        pageTitle!.Text = "Sales";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open Sales module.\n" + ex.Message,
                    "Sales Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenUserAccounts()
        {
            if (contentPanel == null) return;

            contentPanel.Controls.Clear();

            UserAccountsForm form = new UserAccountsForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            contentPanel.Controls.Add(form);
            form.Show();

            pageTitle!.Text = "User Accounts";
        }

        private void OpenReports()
        {
            if (contentPanel == null) return;

            contentPanel.Controls.Clear();

            ReportsForm reportsForm = new ReportsForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Normal
            };

            contentPanel.Controls.Add(reportsForm);
            reportsForm.Show();

            pageTitle!.Text = "Reports";
        }

        // RETURN TO DASHBOARD
        private void ShowDashboard()
        {
            if (contentPanel == null || dashboardContent == null)
                return;

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(dashboardContent);

            if (pageTitle != null)
                pageTitle.Text = "Dashboard";

            ResizeDashboardCards(analyticsCards!);
            ResizeDashboardCards(summaryCards!);
        }

        // SIDEBAR MENU BUTTONS
        private void AddMenuButton(FlowLayoutPanel menu, string text)
        {
            Button button = new Button
            {
                Text = text,
                Width = 200,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 8, 0),
                BackColor = sidebarColor,
                ForeColor = AppTheme.SidebarText,
                FlatStyle = FlatStyle.Flat,
                Font = AppTheme.SidebarFont,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 3, 0, 3),
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            button.FlatAppearance.MouseDownBackColor = AppTheme.SidebarHover;

            if (text == "Dashboard")
                SetActiveMenu(button);

            button.Click += (s, e) =>
            {
                SetActiveMenu(button);

                if (text == "Products") { OpenProducts(); return; }
                if (text == "Categories") { OpenCategories(); return; }
                if (text == "Suppliers") { OpenSuppliers(); return; }
                if (text == "Customers") { OpenCustomers(); return; }
                if (text == "Purchases") { OpenPurchases(); return; }
                if (text == "Sales") { OpenSales(); return; }
                if (text == "User Accounts")
                {
                    if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        OpenUserAccounts();
                    return;
                }
                if (text == "Reports") { OpenReports(); return; }
                if (text == "Dashboard") { ShowDashboard(); return; }

                if (pageTitle != null)
                    pageTitle.Text = text;

                MessageBox.Show(
                    text + " module will be developed next.",
                    "Cash and Carry",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            menu.Controls.Add(button);
        }

        private void SetActiveMenu(Button button)
        {
            if (activeMenuButton != null && !activeMenuButton.IsDisposed)
            {
                activeMenuButton.BackColor = sidebarColor;
                activeMenuButton.ForeColor = AppTheme.SidebarText;
                activeMenuButton.Font = AppTheme.SidebarFont;
            }

            activeMenuButton = button;
            button.BackColor = AppTheme.Primary;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        // SUMMARY CARD
        private void AddSummaryCard(
            FlowLayoutPanel parent,
            string heading,
            string description,
            int count)
        {
            Panel card = new Panel
            {
                Size = new Size(240, 155),
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(8),
                Padding = new Padding(20, 16, 20, 16),
                BorderStyle = BorderStyle.None
            };

            card.Paint += (s, e) =>
            {
                using Pen borderPen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0,
                    card.Width - 1, card.Height - 1);

                using SolidBrush accent = new SolidBrush(AppTheme.Primary);
                e.Graphics.FillRectangle(accent, 0, 0, 4, card.Height);
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label title = new Label
            {
                Text = heading,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.CardTitleFont,
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent
            };

            Label countLabel = new Label
            {
                Text = count.ToString(),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.CardValueFont,
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent
            };

            Label detail = new Label
            {
                Text = description,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.TextSecondary,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };

            layout.Controls.Add(title, 0, 0);
            layout.Controls.Add(countLabel, 0, 1);
            layout.Controls.Add(detail, 0, 2);

            card.Controls.Add(layout);
            parent.Controls.Add(card);
        }

        // DATABASE TABLE COUNT
        private int GetTableCount(string tableName)
        {
            string[] allowedTables =
            {
                "PRODUCT",
                "CUSTOMER",
                "SALE",
                "PURCHASE",
                "SUPPLIER",
                "USER_ACCOUNT"
            };

            if (!Array.Exists(allowedTables, t => t == tableName))
                return 0;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = "SELECT COUNT(*) FROM " + tableName;

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to load " + tableName +
                    " count.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return 0;
            }
        }

        // RESPONSIVE CARD RESIZING
        private void ResizeDashboardCards(FlowLayoutPanel panel)
        {
            if (panel == null) return;

            int availableWidth = Math.Max(300, panel.ClientSize.Width - 20);

            int columns;

            if (availableWidth >= 1100)
                columns = 4;
            else if (availableWidth >= 800)
                columns = 3;
            else if (availableWidth >= 520)
                columns = 2;
            else
                columns = 1;

            int cardWidth = (availableWidth / columns) - 20;

            int cardHeight = 0;
            int cardCount = 0;

            foreach (Control control in panel.Controls)
            {
                if (control is Panel card)
                {
                    card.Width = Math.Max(220, cardWidth);
                    cardHeight = card.Height;
                    cardCount++;
                }
            }

            if (cardCount > 0 && cardHeight > 0)
            {
                int rows = (cardCount + columns - 1) / columns;
                int rowHeight = cardHeight + 16;
                panel.Height = rows * rowHeight + 8;
            }
        }
    }
}