#nullable enable

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class SalesForm : Form
    {
        private readonly string userId;

        private TabControl tabs = null!;
        private ComboBox cmbCustomer = null!;
        private ComboBox cmbProduct = null!;
        private DateTimePicker dtpSaleDate = null!;
        private TextBox txtSaleId = null!;
        private TextBox txtQuantity = null!;
        private TextBox txtSellingPrice = null!;
        private Label lblTotal = null!;
        private DataGridView gridItems = null!;
        private DataGridView gridHistory = null!;

        private DataTable saleItems = null!;

        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        public SalesForm(string loggedInUserId)
        {
            InitializeComponent();

            userId = loggedInUserId;

            BuildForm();
            CreateSaleItemsTable();
            LoadCustomers();
            LoadProducts();
            GenerateSaleId();
            LoadSalesHistory();
        }

        private void SalesForm_Load(object? sender, EventArgs e)
        {
        }

        private void BuildForm()
        {
            SuspendLayout();

            Text = "Sales Management";
            BackColor = background;
            Font = AppTheme.NormalFont;
            Dock = DockStyle.Fill;
            AppTheme.StyleForm(this);

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Padding = new Point(14, 6)
            };

            TabPage entryTab = new TabPage("New Sale")
            {
                BackColor = background,
                Padding = new Padding(0)
            };

            TabPage historyTab = new TabPage("Sales History")
            {
                BackColor = background,
                Padding = new Padding(0)
            };

            tabs.TabPages.Add(entryTab);
            tabs.TabPages.Add(historyTab);

            Controls.Add(tabs);

            BuildEntryTab(entryTab);
            BuildHistoryTab(historyTab);

            tabs.SelectedIndexChanged += (s, e) =>
            {
                if (tabs.SelectedTab == historyTab)
                    LoadSalesHistory();
            };

            ResumeLayout();
        }

        private void BuildEntryTab(TabPage tab)
        {
            // Scroll host ensures content is never clipped on smaller windows
            Panel scrollHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = background,
                Padding = new Padding(0)
            };

            TableLayoutPanel main = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 560,
                MinimumSize = new Size(0, 560),
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(20, 14, 20, 14),
                BackColor = background
            };

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));

            scrollHost.Controls.Add(main);
            scrollHost.SizeChanged += (s, e) =>
            {
                int h = Math.Max(560, scrollHost.ClientSize.Height);
                if (main.Height != h) main.Height = h;
            };

            tab.Controls.Add(scrollHost);

            // ── TITLE ──
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label heading = new Label
            {
                Text = "CREATE NEW SALE",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(heading);
            main.Controls.Add(titlePanel, 0, 0);

            // ── SALE INFO CARD ──
            Panel saleInfoWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(14, 8, 14, 8),
                Margin = new Padding(0, 0, 0, 6)
            };

            saleInfoWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    saleInfoWrapper.Width - 1, saleInfoWrapper.Height - 1);
            };

            TableLayoutPanel saleInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            for (int i = 0; i < 3; i++)
                saleInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));

            txtSaleId = CreateTextBox(true);
            dtpSaleDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Font = AppTheme.NormalFont
            };
            cmbCustomer = CreateComboBox();

            AddField(saleInfo, "Sale ID", txtSaleId, 0, 0);
            AddField(saleInfo, "Sale Date", dtpSaleDate, 1, 0);
            AddField(saleInfo, "Customer (Optional)", cmbCustomer, 2, 0);

            saleInfoWrapper.Controls.Add(saleInfo);
            main.Controls.Add(saleInfoWrapper, 0, 1);

            // ── PRODUCT ENTRY CARD ──
            Panel productWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, 0, 6)
            };

            productWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    productWrapper.Width - 1, productWrapper.Height - 1);
            };

            TableLayoutPanel productPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));

            cmbProduct = CreateComboBox();
            txtQuantity = CreateTextBox();
            txtSellingPrice = CreateTextBox(true);

            AddField(productPanel, "Product", cmbProduct, 0, 0);
            AddField(productPanel, "Quantity", txtQuantity, 1, 0);
            AddField(productPanel, "Selling Price", txtSellingPrice, 2, 0);

            Button btnAdd = CreateButton("Add Product");
            btnAdd.Click += BtnAddItem_Click;

            Panel addPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2, 4, 2, 6),
                Margin = new Padding(2, 0, 2, 0)
            };
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0);
            addPanel.Controls.Add(btnAdd);
            productPanel.Controls.Add(addPanel, 3, 0);

            cmbProduct.SelectedIndexChanged += (s, e) =>
            {
                if (cmbProduct.SelectedItem is DataRowView row)
                {
                    txtSellingPrice.Text =
                        Convert.ToDecimal(row["SELLING_PRICE"]).ToString("0.00");
                }
                else
                {
                    txtSellingPrice.Clear();
                }
            };

            productWrapper.Controls.Add(productPanel);
            main.Controls.Add(productWrapper, 0, 2);

            // ── ITEMS GRID ──
            gridItems = CreateGrid();
            gridItems.Dock = DockStyle.Fill;
            gridItems.AllowUserToAddRows = false;
            gridItems.ReadOnly = true;

            AppTheme.StyleGrid(gridItems);

            main.Controls.Add(gridItems, 0, 3);

            // ── BOTTOM ACTION BAR ──
            Panel bottomWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(12, 6, 12, 6),
                Margin = new Padding(0, 6, 0, 0)
            };

            bottomWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    bottomWrapper.Width - 1, bottomWrapper.Height - 1);
            };

            TableLayoutPanel bottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));

            lblTotal = new Label
            {
                Text = "Total Amount: Rs. 0.00",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };
            bottom.Controls.Add(lblTotal, 0, 0);

            Panel clearPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2)
            };
            Button btnClear = CreateButton("Clear");
            btnClear.Dock = DockStyle.Fill;
            btnClear.Click += (s, e) => ClearForm();
            clearPanel.Controls.Add(btnClear);
            bottom.Controls.Add(clearPanel, 1, 0);

            Panel removePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2)
            };
            Button btnRemove = CreateButton("Remove Selected");
            btnRemove.Dock = DockStyle.Fill;
            btnRemove.Click += (s, e) => RemoveSelectedItem();
            removePanel.Controls.Add(btnRemove);
            bottom.Controls.Add(removePanel, 2, 0);

            Panel savePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2)
            };
            Button btnSave = CreateButton("Save Sale");
            btnSave.Dock = DockStyle.Fill;
            btnSave.Click += BtnSave_Click;
            savePanel.Controls.Add(btnSave);
            bottom.Controls.Add(savePanel, 3, 0);

            bottomWrapper.Controls.Add(bottom);
            main.Controls.Add(bottomWrapper, 0, 4);
        }

        private void BuildHistoryTab(TabPage tab)
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(20, 14, 20, 14),
                BackColor = background
            };

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            tab.Controls.Add(layout);

            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label heading = new Label
            {
                Text = "SALES HISTORY",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(heading);
            layout.Controls.Add(titlePanel, 0, 0);

            gridHistory = CreateGrid();
            gridHistory.Dock = DockStyle.Fill;
            gridHistory.ReadOnly = true;
            gridHistory.AllowUserToAddRows = false;
            gridHistory.AllowUserToDeleteRows = false;

            AppTheme.StyleGrid(gridHistory);

            layout.Controls.Add(gridHistory, 0, 1);
        }

        private void AddField(
            TableLayoutPanel panel,
            string title,
            Control input,
            int column,
            int row)
        {
            Panel field = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(3, 2, 3, 2),
                Margin = new Padding(0),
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

            input.Dock = DockStyle.Top;
            input.Height = 32;
            input.Font = AppTheme.NormalFont;

            if (input is TextBox tb)
            {
                tb.BackColor = tb.ReadOnly ? AppTheme.SurfaceAlt : AppTheme.InputBackground;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (input is ComboBox cb)
            {
                cb.BackColor = AppTheme.InputBackground;
            }
            else if (input is DateTimePicker dp)
            {
                dp.CalendarTitleBackColor = AppTheme.Primary;
                dp.CalendarTitleForeColor = Color.White;
            }

            field.Controls.Add(input);
            field.Controls.Add(label);

            panel.Controls.Add(field, column, row);
        }

        private TextBox CreateTextBox(bool readOnly = false)
        {
            return new TextBox
            {
                ReadOnly = readOnly,
                BackColor = readOnly
                    ? AppTheme.SurfaceAlt
                    : AppTheme.InputBackground,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.NormalFont,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox CreateComboBox()
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = AppTheme.NormalFont,
                BackColor = AppTheme.InputBackground
            };
        }

        private Button CreateButton(string text)
        {
            Button b = new Button
            {
                Text = text,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(b);
            return b;
        }

        private DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView
            {
                BackgroundColor = AppTheme.CardBackground,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = AppTheme.NormalFont
            };

            AppTheme.StyleGrid(grid);

            return grid;
        }

        private void CreateSaleItemsTable()
        {
            saleItems = new DataTable();

            saleItems.Columns.Add("PRODUCT_ID", typeof(string));
            saleItems.Columns.Add("PRODUCT_NAME", typeof(string));
            saleItems.Columns.Add("QUANTITY", typeof(int));
            saleItems.Columns.Add("SELLING_PRICE", typeof(decimal));
            saleItems.Columns.Add("SUBTOTAL", typeof(decimal));

            gridItems.DataSource = saleItems;

            gridItems.Columns["PRODUCT_ID"]!.HeaderText = "Product ID";
            gridItems.Columns["PRODUCT_NAME"]!.HeaderText = "Product";
            gridItems.Columns["QUANTITY"]!.HeaderText = "Quantity";
            gridItems.Columns["SELLING_PRICE"]!.HeaderText = "Selling Price";
            gridItems.Columns["SUBTOTAL"]!.HeaderText = "Subtotal";

            gridItems.Columns["PRODUCT_ID"]!.FillWeight = 65;
            gridItems.Columns["PRODUCT_NAME"]!.FillWeight = 150;

            gridItems.Columns["SELLING_PRICE"]!.DefaultCellStyle.Format = "N2";
            gridItems.Columns["SUBTOTAL"]!.DefaultCellStyle.Format = "N2";
        }

        private void LoadCustomers()
        {
            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string query = @"
                    SELECT CUSTOMER_ID,
                           FIRST_NAME || ' ' || LAST_NAME AS CUSTOMER_NAME
                    FROM CUSTOMER
                    ORDER BY FIRST_NAME";

                using OracleDataAdapter da = new OracleDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow walkIn = dt.NewRow();
                walkIn["CUSTOMER_ID"] = DBNull.Value;
                walkIn["CUSTOMER_NAME"] = "Walk-in Customer";
                dt.Rows.InsertAt(walkIn, 0);

                cmbCustomer.DisplayMember = "CUSTOMER_NAME";
                cmbCustomer.ValueMember = "CUSTOMER_ID";
                cmbCustomer.DataSource = dt;
                cmbCustomer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load customers.\n" + ex.Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string query = @"
                    SELECT PRODUCT_ID,
                           PRODUCT_NAME,
                           SELLING_PRICE,
                           STOCK_QUANTITY
                    FROM PRODUCT
                    ORDER BY PRODUCT_NAME";

                using OracleDataAdapter da = new OracleDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbProduct.DisplayMember = "PRODUCT_NAME";
                cmbProduct.ValueMember = "PRODUCT_ID";
                cmbProduct.DataSource = dt;
                cmbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load products.\n" + ex.Message);
            }
        }

        private void GenerateSaleId()
        {
            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string query = @"
                    SELECT NVL(MAX(TO_NUMBER(SUBSTR(SALE_ID, 4))), 0) + 1
                    FROM SALE
                    WHERE REGEXP_LIKE(SALE_ID, '^SAL[0-9]+$')";

                using OracleCommand cmd = new OracleCommand(query, con);

                int next = Convert.ToInt32(cmd.ExecuteScalar());
                txtSaleId.Text = "SAL" + next.ToString("00");
            }
            catch
            {
                txtSaleId.Text = "SAL01";
            }
        }

        private void BtnAddItem_Click(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not DataRowView product)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                return;
            }

            decimal price;

            if (!decimal.TryParse(txtSellingPrice.Text.Trim(), out price) ||
                price < 0)
            {
                MessageBox.Show("Enter a valid selling price.");
                return;
            }

            int stock = Convert.ToInt32(product["STOCK_QUANTITY"]);

            string productId = product["PRODUCT_ID"].ToString()!;
            string productName = product["PRODUCT_NAME"].ToString()!;

            DataRow? existing = saleItems.AsEnumerable()
                .FirstOrDefault(r =>
                    r.Field<string>("PRODUCT_ID") == productId);

            int alreadyAdded = existing == null
                ? 0
                : Convert.ToInt32(existing["QUANTITY"]);

            if (quantity + alreadyAdded > stock)
            {
                MessageBox.Show(
                    "Insufficient stock.\nAvailable stock: " +
                    (stock - alreadyAdded));
                return;
            }

            if (existing != null)
            {
                int newQuantity = alreadyAdded + quantity;
                existing["QUANTITY"] = newQuantity;
                existing["SELLING_PRICE"] = price;
                existing["SUBTOTAL"] = newQuantity * price;
            }
            else
            {
                saleItems.Rows.Add(
                    productId,
                    productName,
                    quantity,
                    price,
                    quantity * price);
            }

            UpdateTotal();

            txtQuantity.Clear();
            cmbProduct.SelectedIndex = -1;
            txtSellingPrice.Clear();
        }

        private void RemoveSelectedItem()
        {
            if (gridItems.CurrentRow == null ||
                gridItems.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select an item to remove.");
                return;
            }

            int index = gridItems.CurrentRow.Index;

            if (index >= 0 && index < saleItems.Rows.Count)
                saleItems.Rows.RemoveAt(index);

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;

            foreach (DataRow row in saleItems.Rows)
                total += Convert.ToDecimal(row["SUBTOTAL"]);

            lblTotal.Text = "Total Amount: Rs. " + total.ToString("N2");
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (saleItems.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product.");
                return;
            }

            using OracleConnection con = Database.GetConnection();

            try
            {
                con.Open();

                using OracleTransaction transaction = con.BeginTransaction();

                try
                {
                    string saleQuery = @"
                        INSERT INTO SALE
                        (SALE_ID, SALE_DATE, CUSTOMER_ID, USER_ID)
                        VALUES
                        (:saleId, :saleDate, :customerId, :userId)";

                    using (OracleCommand cmd =
                        new OracleCommand(saleQuery, con))
                    {
                        cmd.Transaction = transaction;
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "saleId", OracleDbType.Varchar2).Value =
                            txtSaleId.Text.Trim();

                        cmd.Parameters.Add(
                            "saleDate", OracleDbType.Date).Value =
                            dtpSaleDate.Value.Date;

                        object customerId =
                            cmbCustomer.SelectedValue == null ||
                            cmbCustomer.SelectedValue == DBNull.Value
                            ? DBNull.Value
                            : cmbCustomer.SelectedValue;

                        cmd.Parameters.Add(
                            "customerId", OracleDbType.Varchar2).Value =
                            customerId;

                        cmd.Parameters.Add(
                            "userId", OracleDbType.Varchar2).Value =
                            userId;

                        cmd.ExecuteNonQuery();
                    }

                    foreach (DataRow row in saleItems.Rows)
                    {
                        string productId = row["PRODUCT_ID"].ToString()!;
                        int quantity = Convert.ToInt32(row["QUANTITY"]);
                        decimal price = Convert.ToDecimal(row["SELLING_PRICE"]);

                        string stockQuery = @"
                            UPDATE PRODUCT
                            SET STOCK_QUANTITY = STOCK_QUANTITY - :quantity
                            WHERE PRODUCT_ID = :productId
                            AND STOCK_QUANTITY >= :quantity";

                        using (OracleCommand stockCmd =
                            new OracleCommand(stockQuery, con))
                        {
                            stockCmd.Transaction = transaction;
                            stockCmd.BindByName = true;

                            stockCmd.Parameters.Add(
                                "quantity", OracleDbType.Int32).Value = quantity;

                            stockCmd.Parameters.Add(
                                "productId", OracleDbType.Varchar2).Value =
                                productId;

                            if (stockCmd.ExecuteNonQuery() == 0)
                                throw new Exception(
                                    "Insufficient or changed stock for product: " +
                                    productId);
                        }

                        string detailQuery = @"
                            INSERT INTO SALE_DETAILS
                            (SALE_DETAIL_ID, QUANTITY, SELLING_PRICE,
                             SALE_ID, PRODUCT_ID)
                            VALUES
                            (:detailId, :quantity, :price,
                             :saleId, :productId)";

                        using (OracleCommand detailCmd =
                            new OracleCommand(detailQuery, con))
                        {
                            detailCmd.Transaction = transaction;
                            detailCmd.BindByName = true;

                            detailCmd.Parameters.Add(
                                "detailId", OracleDbType.Varchar2).Value =
                                GenerateDetailId(con, transaction);

                            detailCmd.Parameters.Add(
                                "quantity", OracleDbType.Int32).Value = quantity;

                            detailCmd.Parameters.Add(
                                "price", OracleDbType.Decimal).Value = price;

                            detailCmd.Parameters.Add(
                                "saleId", OracleDbType.Varchar2).Value =
                                txtSaleId.Text.Trim();

                            detailCmd.Parameters.Add(
                                "productId", OracleDbType.Varchar2).Value =
                                productId;

                            detailCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    MessageBox.Show(
                        "Sale saved successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearForm();
                    LoadProducts();
                    LoadSalesHistory();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save sale.\n" + ex.Message,
                    "Sales Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string GenerateDetailId(
            OracleConnection con,
            OracleTransaction transaction)
        {
            string query = @"
                SELECT NVL(MAX(TO_NUMBER(SUBSTR(SALE_DETAIL_ID, 3))), 0) + 1
                FROM SALE_DETAILS
                WHERE REGEXP_LIKE(SALE_DETAIL_ID, '^SD[0-9]+$')";

            using OracleCommand cmd = new OracleCommand(query, con);
            cmd.Transaction = transaction;

            int next = Convert.ToInt32(cmd.ExecuteScalar());

            return "SD" + next.ToString("00");
        }

        private void LoadSalesHistory()
        {
            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string query = @"
                    SELECT
                        S.SALE_ID,
                        S.SALE_DATE,
                        NVL(C.FIRST_NAME || ' ' || C.LAST_NAME,
                            'Walk-in Customer') AS CUSTOMER_NAME,
                        U.USER_NAME,
                        NVL(SUM(SD.QUANTITY * SD.SELLING_PRICE), 0)
                            AS TOTAL_AMOUNT
                    FROM SALE S
                    LEFT JOIN CUSTOMER C
                        ON S.CUSTOMER_ID = C.CUSTOMER_ID
                    LEFT JOIN USER_ACCOUNT U
                        ON S.USER_ID = U.USER_ID
                    LEFT JOIN SALE_DETAILS SD
                        ON S.SALE_ID = SD.SALE_ID
                    GROUP BY
                        S.SALE_ID, S.SALE_DATE,
                        C.FIRST_NAME, C.LAST_NAME, U.USER_NAME
                    ORDER BY S.SALE_DATE DESC, S.SALE_ID DESC";

                using OracleDataAdapter da =
                    new OracleDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridHistory.DataSource = dt;

                gridHistory.Columns["SALE_ID"]!.HeaderText = "Sale ID";
                gridHistory.Columns["SALE_DATE"]!.HeaderText = "Sale Date";
                gridHistory.Columns["CUSTOMER_NAME"]!.HeaderText = "Customer";
                gridHistory.Columns["USER_NAME"]!.HeaderText = "Cashier";
                gridHistory.Columns["TOTAL_AMOUNT"]!.HeaderText = "Total Amount";

                gridHistory.Columns["TOTAL_AMOUNT"]!
                    .DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load sales history.\n" + ex.Message);
            }
        }

        private void ClearForm()
        {
            saleItems.Clear();

            if (cmbCustomer.Items.Count > 0)
                cmbCustomer.SelectedIndex = 0;

            cmbProduct.SelectedIndex = -1;
            txtQuantity.Clear();
            txtSellingPrice.Clear();
            dtpSaleDate.Value = DateTime.Today;

            UpdateTotal();
            GenerateSaleId();
        }
    }
}