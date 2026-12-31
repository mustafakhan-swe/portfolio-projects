#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class ReportsForm : Form
    {
        private ComboBox cmbReport = null!;
        private ComboBox cmbDateRange = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private DataGridView grid = null!;
        private Label lblSummary = null!;

        private readonly Color green = AppTheme.Primary;
        private readonly Color darkGreen = AppTheme.PrimaryDark;
        private readonly Color background = AppTheme.Background;

        private bool updatingDates;

        public ReportsForm()
        {
            InitializeComponent();
            BuildForm();
            ApplyDateRange();
            LoadReport();
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
        }

        private void BuildForm()
        {
            SuspendLayout();

            Text = "Reports";
            BackColor = background;
            Font = AppTheme.NormalFont;
            Dock = DockStyle.Fill;
            MinimumSize = new Size(650, 450);
            AppTheme.StyleForm(this);

            TableLayoutPanel main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24, 20, 24, 20),
                BackColor = background
            };

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            main.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));

            Controls.Add(main);

            // ── TITLE ──
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label heading = new Label
            {
                Text = "REPORTS & ANALYTICS",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = darkGreen,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(heading);
            main.Controls.Add(titlePanel, 0, 0);

            // ── FILTERS CARD ──
            Panel filtersWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(16, 12, 16, 12),
                Margin = new Padding(0, 0, 0, 10)
            };

            filtersWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    filtersWrapper.Width - 1, filtersWrapper.Height - 1);
            };

            FlowLayoutPanel filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2),
                Margin = new Padding(0)
            };

            main.Controls.Add(filtersWrapper, 0, 1);
            filtersWrapper.Controls.Add(filters);

            cmbReport = CreateComboBox(165);
            cmbReport.Items.AddRange(new object[]
            {
                "Sales Report",
                "Purchase Report",
                "Profit Report",
                "Stock Report",
                "Low Stock Report"
            });
            cmbReport.SelectedIndex = 0;

            cmbDateRange = CreateComboBox(155);
            cmbDateRange.Items.AddRange(new object[]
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
            cmbDateRange.SelectedIndex = 0;

            dtpFrom = CreateDatePicker();
            dtpTo = CreateDatePicker();

            AddFilter(filters, "Report Type", cmbReport);
            AddFilter(filters, "Date Range", cmbDateRange);
            AddFilter(filters, "From Date", dtpFrom);
            AddFilter(filters, "To Date", dtpTo);

            Button btnShow = CreateButton("Show Report");
            btnShow.Click += (s, e) => LoadReport();
            filters.Controls.Add(btnShow);

            Button btnRefresh = CreateButton("Refresh");
            btnRefresh.Click += (s, e) => LoadReport();
            filters.Controls.Add(btnRefresh);

            // ── GRID ──
            grid = CreateGrid();
            main.Controls.Add(grid, 0, 2);

            // ── SUMMARY ──
            lblSummary = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            main.Controls.Add(lblSummary, 0, 3);

            cmbDateRange.SelectedIndexChanged += (s, e) =>
            {
                ApplyDateRange();
            };

            cmbReport.SelectedIndexChanged += (s, e) =>
            {
                LoadReport();
            };

            dtpFrom.ValueChanged += (s, e) =>
            {
                if (!updatingDates)
                    cmbDateRange.SelectedItem = "Custom Range";
            };

            dtpTo.ValueChanged += (s, e) =>
            {
                if (!updatingDates)
                    cmbDateRange.SelectedItem = "Custom Range";
            };

            Resize += (s, e) =>
            {
                filters.PerformLayout();
                grid.Invalidate();
            };

            ResumeLayout();
        }

        private ComboBox CreateComboBox(int width)
        {
            return new ComboBox
            {
                Width = width,
                Height = 34,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.NormalFont,
                BackColor = AppTheme.InputBackground,
                ForeColor = AppTheme.TextPrimary,
                Margin = new Padding(4, 5, 8, 5)
            };
        }

        private DateTimePicker CreateDatePicker()
        {
            return new DateTimePicker
            {
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Font = AppTheme.NormalFont,
                Margin = new Padding(4, 5, 8, 5)
            };
        }

        private void AddFilter(
            FlowLayoutPanel panel,
            string title,
            Control input)
        {
            Panel field = new Panel
            {
                Width = input.Width + 16,
                Height = 68,
                Margin = new Padding(3, 2, 3, 2),
                BackColor = AppTheme.CardBackground
            };

            Label label = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary
            };

            input.Location = new Point(4, 28);

            field.Controls.Add(input);
            field.Controls.Add(label);

            panel.Controls.Add(field);
        }

        private Button CreateButton(string text)
        {
            Button b = new Button
            {
                Text = text,
                Width = 125,
                Height = 40,
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 26, 4, 5)
            };

            AppTheme.StyleButton(b);
            return b;
        }

        private DataGridView CreateGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = AppTheme.CardBackground,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            AppTheme.StyleGrid(dgv);

            return dgv;
        }

        private void ApplyDateRange()
        {
            if (cmbDateRange.SelectedItem == null)
                return;

            updatingDates = true;

            string range = cmbDateRange.SelectedItem.ToString()!;
            DateTime today = DateTime.Today;

            dtpFrom.Enabled = true;
            dtpTo.Enabled = true;

            DateTime from = today;
            DateTime to = today;

            switch (range)
            {
                case "Today":
                    from = today;
                    to = today;
                    break;

                case "Yesterday":
                    from = today.AddDays(-1);
                    to = from;
                    break;

                case "Last 3 Days":
                    from = today.AddDays(-2);
                    to = today;
                    break;

                case "Last 7 Days":
                    from = today.AddDays(-6);
                    to = today;
                    break;

                case "Last 15 Days":
                    from = today.AddDays(-14);
                    to = today;
                    break;

                case "This Month":
                    from = new DateTime(today.Year, today.Month, 1);
                    to = today;
                    break;

                case "Last Month":
                    DateTime previousMonth = today.AddMonths(-1);

                    from = new DateTime(
                        previousMonth.Year,
                        previousMonth.Month,
                        1);

                    to = new DateTime(
                        previousMonth.Year,
                        previousMonth.Month,
                        DateTime.DaysInMonth(
                            previousMonth.Year,
                            previousMonth.Month));

                    break;

                case "Custom Range":
                    updatingDates = false;
                    return;

                case "All":
                    dtpFrom.Enabled = false;
                    dtpTo.Enabled = false;
                    updatingDates = false;
                    return;
            }

            dtpFrom.Value = from;
            dtpTo.Value = to;

            updatingDates = false;
        }

        private void LoadReport()
        {
            if (grid == null || cmbReport.SelectedItem == null)
                return;

            bool showAll =
                cmbDateRange.SelectedItem?.ToString() == "All";

            if (!showAll &&
                dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "From Date cannot be after To Date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                DataTable dt = new DataTable();

                using OracleConnection con = Database.GetConnection();
                con.Open();

                string reportType = cmbReport.SelectedItem.ToString()!;

                if (reportType == "Sales Report")
                {
                    string query = @"
                        SELECT
                            S.SALE_ID,
                            S.SALE_DATE,
                            NVL(C.FIRST_NAME || ' ' || C.LAST_NAME,
                                'Walk-in Customer') AS CUSTOMER_NAME,
                            U.USER_NAME AS CASHIER,
                            NVL(SUM(SD.QUANTITY * SD.SELLING_PRICE), 0)
                                AS TOTAL_AMOUNT
                        FROM SALE S
                        LEFT JOIN CUSTOMER C
                            ON S.CUSTOMER_ID = C.CUSTOMER_ID
                        LEFT JOIN USER_ACCOUNT U
                            ON S.USER_ID = U.USER_ID
                        LEFT JOIN SALE_DETAILS SD
                            ON S.SALE_ID = SD.SALE_ID
                        WHERE (:showAll = 1 OR
                              (S.SALE_DATE >= :fromDate
                               AND S.SALE_DATE < :toDate))
                        GROUP BY
                            S.SALE_ID,
                            S.SALE_DATE,
                            C.FIRST_NAME,
                            C.LAST_NAME,
                            U.USER_NAME
                        ORDER BY S.SALE_DATE DESC";

                    using OracleCommand cmd = new OracleCommand(query, con);
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "showAll", OracleDbType.Int32).Value =
                        showAll ? 1 : 0;

                    cmd.Parameters.Add(
                        "fromDate", OracleDbType.Date).Value =
                        dtpFrom.Value.Date;

                    cmd.Parameters.Add(
                        "toDate", OracleDbType.Date).Value =
                        dtpTo.Value.Date.AddDays(1);

                    using OracleDataAdapter da = new OracleDataAdapter(cmd);
                    da.Fill(dt);

                    lblSummary.Text = "Total Sales: Rs. " +
                        CalculateTotal(dt, "TOTAL_AMOUNT").ToString("N2");
                }
                else if (reportType == "Purchase Report")
                {
                    string query = @"
                        SELECT
                            P.PURCHASE_ID,
                            P.PURCHASE_DATE,
                            S.SUPPLIER_NAME,
                            NVL(SUM(PD.QUANTITY * PD.PURCHASE_PRICE), 0)
                                AS TOTAL_AMOUNT
                        FROM PURCHASE P
                        LEFT JOIN SUPPLIER S
                            ON P.SUPPLIER_ID = S.SUPPLIER_ID
                        LEFT JOIN PURCHASE_DETAILS PD
                            ON P.PURCHASE_ID = PD.PURCHASE_ID
                        WHERE (:showAll = 1 OR
                              (P.PURCHASE_DATE >= :fromDate
                               AND P.PURCHASE_DATE < :toDate))
                        GROUP BY
                            P.PURCHASE_ID,
                            P.PURCHASE_DATE,
                            S.SUPPLIER_NAME
                        ORDER BY P.PURCHASE_DATE DESC";

                    using OracleCommand cmd = new OracleCommand(query, con);
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "showAll", OracleDbType.Int32).Value =
                        showAll ? 1 : 0;

                    cmd.Parameters.Add(
                        "fromDate", OracleDbType.Date).Value =
                        dtpFrom.Value.Date;

                    cmd.Parameters.Add(
                        "toDate", OracleDbType.Date).Value =
                        dtpTo.Value.Date.AddDays(1);

                    using OracleDataAdapter da = new OracleDataAdapter(cmd);
                    da.Fill(dt);

                    lblSummary.Text = "Total Purchases: Rs. " +
                        CalculateTotal(dt, "TOTAL_AMOUNT").ToString("N2");
                }
                else if (reportType == "Profit Report")
                {
                    string query = @"
                        SELECT
                            S.SALE_ID,
                            S.SALE_DATE,
                            NVL(C.FIRST_NAME || ' ' || C.LAST_NAME,
                                'Walk-in Customer') AS CUSTOMER_NAME,
                            NVL(SUM(SD.QUANTITY * SD.SELLING_PRICE), 0)
                                AS SALES_REVENUE,
                            NVL(SUM(SD.QUANTITY * P.PURCHASE_PRICE), 0)
                                AS COST_OF_GOODS,
                            NVL(SUM(
                                SD.QUANTITY *
                                (SD.SELLING_PRICE - P.PURCHASE_PRICE)
                            ), 0) AS GROSS_PROFIT
                        FROM SALE S
                        LEFT JOIN CUSTOMER C
                            ON S.CUSTOMER_ID = C.CUSTOMER_ID
                        LEFT JOIN SALE_DETAILS SD
                            ON S.SALE_ID = SD.SALE_ID
                        LEFT JOIN PRODUCT P
                            ON SD.PRODUCT_ID = P.PRODUCT_ID
                        WHERE (:showAll = 1 OR
                              (S.SALE_DATE >= :fromDate
                               AND S.SALE_DATE < :toDate))
                        GROUP BY
                            S.SALE_ID,
                            S.SALE_DATE,
                            C.FIRST_NAME,
                            C.LAST_NAME
                        ORDER BY S.SALE_DATE DESC";

                    using OracleCommand cmd = new OracleCommand(query, con);
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "showAll", OracleDbType.Int32).Value =
                        showAll ? 1 : 0;

                    cmd.Parameters.Add(
                        "fromDate", OracleDbType.Date).Value =
                        dtpFrom.Value.Date;

                    cmd.Parameters.Add(
                        "toDate", OracleDbType.Date).Value =
                        dtpTo.Value.Date.AddDays(1);

                    using OracleDataAdapter da = new OracleDataAdapter(cmd);
                    da.Fill(dt);

                    decimal revenue =
                        CalculateTotal(dt, "SALES_REVENUE");

                    decimal cost =
                        CalculateTotal(dt, "COST_OF_GOODS");

                    decimal profit =
                        CalculateTotal(dt, "GROSS_PROFIT");

                    lblSummary.Text =
                        "Revenue: Rs. " + revenue.ToString("N2") +
                        "  |  Cost: Rs. " + cost.ToString("N2") +
                        "  |  Gross Profit: Rs. " + profit.ToString("N2");
                }
                else if (reportType == "Stock Report")
                {
                    string query = @"
                        SELECT
                            P.PRODUCT_ID,
                            P.PRODUCT_NAME,
                            C.CATEGORY_NAME,
                            P.PURCHASE_PRICE,
                            P.SELLING_PRICE,
                            P.STOCK_QUANTITY,
                            (P.STOCK_QUANTITY * P.PURCHASE_PRICE)
                                AS STOCK_VALUE
                        FROM PRODUCT P
                        LEFT JOIN CATEGORY C
                            ON P.CATEGORY_ID = C.CATEGORY_ID
                        ORDER BY P.PRODUCT_NAME";

                    using OracleDataAdapter da =
                        new OracleDataAdapter(query, con);

                    da.Fill(dt);

                    lblSummary.Text = "Total Products: " + dt.Rows.Count +
                        "  |  Total Stock Value: Rs. " +
                        CalculateTotal(dt, "STOCK_VALUE").ToString("N2");
                }
                else if (reportType == "Low Stock Report")
                {
                    string query = @"
                        SELECT
                            P.PRODUCT_ID,
                            P.PRODUCT_NAME,
                            C.CATEGORY_NAME,
                            P.STOCK_QUANTITY,
                            P.PURCHASE_PRICE,
                            P.SELLING_PRICE
                        FROM PRODUCT P
                        LEFT JOIN CATEGORY C
                            ON P.CATEGORY_ID = C.CATEGORY_ID
                        WHERE P.STOCK_QUANTITY <= 10
                        ORDER BY P.STOCK_QUANTITY ASC";

                    using OracleDataAdapter da =
                        new OracleDataAdapter(query, con);

                    da.Fill(dt);

                    lblSummary.Text = "Low Stock Products: " +
                        dt.Rows.Count + "  |  Stock Limit: 10 Units";
                }

                grid.DataSource = dt;
                FormatGrid();

                if (dt.Rows.Count == 0)
                    lblSummary.Text += "  |  No records found.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load report.\n" + ex.Message,
                    "Reports Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private decimal CalculateTotal(DataTable dt, string column)
        {
            decimal total = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row[column] != DBNull.Value)
                    total += Convert.ToDecimal(row[column]);
            }

            return total;
        }

        private void FormatGrid()
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = column.HeaderText.Replace("_", " ");

                column.HeaderText =
                    System.Globalization.CultureInfo.CurrentCulture
                    .TextInfo.ToTitleCase(column.HeaderText.ToLower());
            }

            string[] moneyColumns =
            {
                "TOTAL_AMOUNT",
                "PURCHASE_PRICE",
                "SELLING_PRICE",
                "STOCK_VALUE",
                "SALES_REVENUE",
                "COST_OF_GOODS",
                "GROSS_PROFIT"
            };

            foreach (string column in moneyColumns)
            {
                if (grid.Columns.Contains(column))
                    grid.Columns[column]!.DefaultCellStyle.Format = "N2";
            }

            if (grid.Columns.Contains("SALE_DATE"))
                grid.Columns["SALE_DATE"]!.DefaultCellStyle.Format =
                    "dd-MMM-yyyy";

            if (grid.Columns.Contains("PURCHASE_DATE"))
                grid.Columns["PURCHASE_DATE"]!.DefaultCellStyle.Format =
                    "dd-MMM-yyyy";
        }
    }
}