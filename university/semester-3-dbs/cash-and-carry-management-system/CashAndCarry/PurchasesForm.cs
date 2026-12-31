#nullable enable

using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CashAndCarry
{
    public partial class PurchasesForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private readonly ComboBox cmbSupplier = new ComboBox();
        private readonly ComboBox cmbProduct = new ComboBox();
        private readonly DateTimePicker dtpPurchaseDate = new DateTimePicker();

        private readonly TextBox txtQuantity = new TextBox();
        private readonly TextBox txtPurchasePrice = new TextBox();
        private readonly TextBox txtPurchaseId = new TextBox();

        private readonly DataGridView grid = new DataGridView();
        private readonly DataGridView historyGrid = new DataGridView();
        private readonly TabControl purchaseTabs = new TabControl();
        private readonly Label lblTotal = new Label();

        private readonly DataTable purchaseItems = new DataTable();

        public PurchasesForm()
        {
            InitializeComponent();

            BuildForm();
            CreatePurchaseItemsTable();

            LoadSuppliers();
            LoadProducts();
            GeneratePurchaseId();
            LoadPurchaseHistory();
        }

        private void PurchasesForm_Load(object sender, EventArgs e)
        {
        }

        private void BuildForm()
        {
            SuspendLayout();

            Text = "Purchases";
            BackColor = background;
            Dock = DockStyle.Fill;
            Font = AppTheme.NormalFont;
            Padding = new Padding(0);
            AppTheme.StyleForm(this);

            TableLayoutPanel main = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = background,
                Padding = new Padding(20, 14, 20, 14)
            };

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));

            // ── TITLE ──
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label title = new Label
            {
                Text = "PURCHASE MANAGEMENT",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(title);
            main.Controls.Add(titlePanel, 0, 0);

            // ── HEADER CARD ──
            Panel headerWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(14, 8, 14, 8),
                Margin = new Padding(0, 0, 0, 6)
            };

            headerWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    headerWrapper.Width - 1, headerWrapper.Height - 1);
            };

            TableLayoutPanel header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            AddField(header, "Purchase ID", txtPurchaseId, 0, 0);
            AddField(header, "Supplier", cmbSupplier, 1, 0);
            AddField(header, "Purchase Date", dtpPurchaseDate, 2, 0);

            txtPurchaseId.ReadOnly = true;
            txtPurchaseId.BackColor = AppTheme.SurfaceAlt;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpPurchaseDate.Format = DateTimePickerFormat.Short;

            headerWrapper.Controls.Add(header);
            main.Controls.Add(headerWrapper, 0, 1);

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
                ColumnCount = 5,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17));
            productPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17));

            AddField(productPanel, "Product", cmbProduct, 0, 0);
            AddField(productPanel, "Quantity", txtQuantity, 1, 0);
            AddField(productPanel, "Purchase Price", txtPurchasePrice, 2, 0);

            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            Button btnAddItem = CreateActionButton("Add Product");
            btnAddItem.Click += BtnAddItem_Click;
            productPanel.Controls.Add(WrapButton(btnAddItem), 3, 0);

            Button btnRemoveItem = CreateActionButton("Remove Selected");
            btnRemoveItem.Click += BtnRemoveItem_Click;
            productPanel.Controls.Add(WrapButton(btnRemoveItem), 4, 0);

            productWrapper.Controls.Add(productPanel);
            main.Controls.Add(productWrapper, 0, 2);

            // ── TABS ──
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = AppTheme.CardBackground;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;

            AppTheme.StyleGrid(grid);

            purchaseTabs.Dock = DockStyle.Fill;
            purchaseTabs.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            purchaseTabs.Padding = new Point(14, 6);

            TabPage itemsTab = new TabPage("New Purchase")
            {
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(10)
            };

            TabPage historyTab = new TabPage("Purchase History")
            {
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(10)
            };

            itemsTab.Controls.Add(grid);

            historyGrid.Dock = DockStyle.Fill;
            historyGrid.BackgroundColor = AppTheme.CardBackground;
            historyGrid.BorderStyle = BorderStyle.None;
            historyGrid.ReadOnly = true;
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            historyGrid.MultiSelect = false;
            historyGrid.RowHeadersVisible = false;

            AppTheme.StyleGrid(historyGrid);

            historyTab.Controls.Add(historyGrid);

            purchaseTabs.TabPages.Add(itemsTab);
            purchaseTabs.TabPages.Add(historyTab);

            purchaseTabs.SelectedIndexChanged += (s, e) =>
            {
                if (purchaseTabs.SelectedTab == historyTab)
                {
                    LoadPurchaseHistory();
                }
            };

            main.Controls.Add(purchaseTabs, 0, 3);

            // ── BOTTOM BAR ──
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
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            lblTotal.Text = "Total Amount: Rs. 0.00";
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.ForeColor = green;
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;

            bottom.Controls.Add(lblTotal, 0, 0);

            Panel clearPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2)
            };

            Button btnClear = new Button
            {
                Text = "Clear",
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnClear);
            btnClear.Click += (s, e) => ClearForm();
            clearPanel.Controls.Add(btnClear);
            bottom.Controls.Add(clearPanel, 1, 0);

            Panel savePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2)
            };

            Button btnSave = new Button
            {
                Text = "Save Purchase",
                Dock = DockStyle.Fill,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(btnSave);
            btnSave.Click += BtnSave_Click;
            savePanel.Controls.Add(btnSave);
            bottom.Controls.Add(savePanel, 2, 0);

            bottomWrapper.Controls.Add(bottom);
            main.Controls.Add(bottomWrapper, 0, 4);

            Controls.Add(main);

            ResumeLayout();
        }

        private Panel WrapButton(Button button)
        {
            Panel p = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2, 4, 2, 6),
                Margin = new Padding(2, 0, 2, 0)
            };
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0);
            p.Controls.Add(button);
            return p;
        }

        private Button CreateActionButton(string text)
        {
            Button b = new Button
            {
                Text = text,
                Cursor = Cursors.Hand
            };
            AppTheme.StyleButton(b);
            return b;
        }

        private void AddField(
            TableLayoutPanel panel,
            string labelText,
            Control input,
            int column,
            int row)
        {
            Panel field = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(3, 2, 3, 2),
                Margin = new Padding(0)
            };

            Label label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary
            };

            input.Dock = DockStyle.Top;
            input.Font = AppTheme.NormalFont;
            input.Height = 32;

            if (input is TextBox tb)
            {
                tb.BackColor = AppTheme.InputBackground;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            field.Controls.Add(input);
            field.Controls.Add(label);

            panel.Controls.Add(field, column, row);
        }

        private void CreatePurchaseItemsTable()
        {
            purchaseItems.Columns.Add("PRODUCT_ID", typeof(string));
            purchaseItems.Columns.Add("PRODUCT_NAME", typeof(string));
            purchaseItems.Columns.Add("QUANTITY", typeof(int));
            purchaseItems.Columns.Add("PURCHASE_PRICE", typeof(decimal));
            purchaseItems.Columns.Add("SUBTOTAL", typeof(decimal));

            grid.DataSource = purchaseItems;

            grid.Columns["PRODUCT_ID"]!.Visible = false;
            grid.Columns["PRODUCT_NAME"]!.HeaderText = "Product";
            grid.Columns["QUANTITY"]!.HeaderText = "Quantity";
            grid.Columns["PURCHASE_PRICE"]!.HeaderText = "Purchase Price";
            grid.Columns["SUBTOTAL"]!.HeaderText = "Subtotal";

            grid.Columns["PURCHASE_PRICE"]!.DefaultCellStyle.Format = "N2";
            grid.Columns["SUBTOTAL"]!.DefaultCellStyle.Format = "N2";
        }

        private void LoadSuppliers()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleDataAdapter da = new OracleDataAdapter(
                        @"SELECT SUPPLIER_ID, SUPPLIER_NAME
                          FROM SUPPLIER
                          ORDER BY SUPPLIER_NAME", con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbSupplier.DataSource = dt;
                        cmbSupplier.DisplayMember = "SUPPLIER_NAME";
                        cmbSupplier.ValueMember = "SUPPLIER_ID";
                        cmbSupplier.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Supplier loading error: " + ex.Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleDataAdapter da = new OracleDataAdapter(
                        @"SELECT PRODUCT_ID, PRODUCT_NAME, PURCHASE_PRICE
                          FROM PRODUCT
                          ORDER BY PRODUCT_NAME", con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbProduct.DataSource = dt;
                        cmbProduct.DisplayMember = "PRODUCT_NAME";
                        cmbProduct.ValueMember = "PRODUCT_ID";
                        cmbProduct.SelectedIndex = -1;

                        cmbProduct.SelectedIndexChanged += (s, e) =>
                        {
                            if (cmbProduct.SelectedItem is DataRowView selected)
                            {
                                txtPurchasePrice.Text =
                                    Convert.ToString(selected["PURCHASE_PRICE"]) ?? "";
                            }
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Product loading error: " + ex.Message);
            }
        }

        private void LoadPurchaseHistory()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            P.PURCHASE_ID,
                            P.PURCHASE_DATE,
                            S.SUPPLIER_NAME,
                            NVL(SUM(PD.QUANTITY * PD.PURCHASE_PRICE), 0) AS TOTAL_AMOUNT
                        FROM PURCHASE P
                        LEFT JOIN SUPPLIER S
                            ON P.SUPPLIER_ID = S.SUPPLIER_ID
                        LEFT JOIN PURCHASE_DETAILS PD
                            ON P.PURCHASE_ID = PD.PURCHASE_ID
                        GROUP BY
                            P.PURCHASE_ID,
                            P.PURCHASE_DATE,
                            S.SUPPLIER_NAME
                        ORDER BY P.PURCHASE_DATE DESC, P.PURCHASE_ID DESC";

                    using (OracleDataAdapter da =
                           new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        historyGrid.DataSource = dt;

                        if (historyGrid.Columns["PURCHASE_ID"] != null)
                            historyGrid.Columns["PURCHASE_ID"]!.HeaderText = "Purchase ID";

                        if (historyGrid.Columns["PURCHASE_DATE"] != null)
                        {
                            historyGrid.Columns["PURCHASE_DATE"]!.HeaderText = "Purchase Date";
                            historyGrid.Columns["PURCHASE_DATE"]!.DefaultCellStyle.Format =
                                "dd-MMM-yyyy";
                        }

                        if (historyGrid.Columns["SUPPLIER_NAME"] != null)
                            historyGrid.Columns["SUPPLIER_NAME"]!.HeaderText = "Supplier";

                        if (historyGrid.Columns["TOTAL_AMOUNT"] != null)
                        {
                            historyGrid.Columns["TOTAL_AMOUNT"]!.HeaderText = "Total Amount";
                            historyGrid.Columns["TOTAL_AMOUNT"]!.DefaultCellStyle.Format = "N2";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Purchase history loading error: " + ex.Message);
            }
        }

        private void GeneratePurchaseId()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleCommand cmd = new OracleCommand(
                        @"SELECT NVL(MAX(TO_NUMBER(SUBSTR(PURCHASE_ID, 4))), 0) + 1
                          FROM PURCHASE
                          WHERE REGEXP_LIKE(PURCHASE_ID, '^PUR[0-9]+$')", con))
                    {
                        int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                        txtPurchaseId.Text = "PUR" + nextId.ToString("00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Purchase ID error: " + ex.Message);
            }
        }

        private void BtnAddItem_Click(object? sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex < 0 ||
                cmbProduct.SelectedItem is not DataRowView selected)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity.");
                txtQuantity.Focus();
                return;
            }

            if (!decimal.TryParse(txtPurchasePrice.Text.Trim(), out decimal price) ||
                price <= 0)
            {
                MessageBox.Show("Enter a valid purchase price.");
                txtPurchasePrice.Focus();
                return;
            }

            string productId = Convert.ToString(selected["PRODUCT_ID"]) ?? "";
            string productName = Convert.ToString(selected["PRODUCT_NAME"]) ?? "";

            foreach (DataRow row in purchaseItems.Rows)
            {
                if (Convert.ToString(row["PRODUCT_ID"]) == productId)
                {
                    MessageBox.Show(
                        "This product is already added. Remove it first if you want to change its quantity.");
                    return;
                }
            }

            decimal subtotal = quantity * price;

            purchaseItems.Rows.Add(
                productId,
                productName,
                quantity,
                price,
                subtotal
            );

            UpdateTotal();

            cmbProduct.SelectedIndex = -1;
            txtQuantity.Clear();
            txtPurchasePrice.Clear();
            cmbProduct.Focus();
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a product to remove.");
                return;
            }

            int index = grid.CurrentRow.Index;

            if (index < purchaseItems.Rows.Count)
            {
                purchaseItems.Rows.RemoveAt(index);
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;

            foreach (DataRow row in purchaseItems.Rows)
            {
                total += Convert.ToDecimal(row["SUBTOTAL"]);
            }

            lblTotal.Text = "Total Amount: Rs. " + total.ToString("N2");
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cmbSupplier.SelectedIndex < 0 ||
                cmbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (purchaseItems.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product.");
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string purchaseId = txtPurchaseId.Text;
                            string supplierId = cmbSupplier.SelectedValue.ToString()!;

                            using (OracleCommand cmd = con.CreateCommand())
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.CommandText = @"
                                    INSERT INTO PURCHASE
                                    (PURCHASE_ID, PURCHASE_DATE, SUPPLIER_ID)
                                    VALUES
                                    (:purchaseId, :purchaseDate, :supplierId)";

                                cmd.Parameters.Add("purchaseId", OracleDbType.Varchar2).Value =
                                    purchaseId;

                                cmd.Parameters.Add("purchaseDate", OracleDbType.Date).Value =
                                    dtpPurchaseDate.Value.Date;

                                cmd.Parameters.Add("supplierId", OracleDbType.Varchar2).Value =
                                    supplierId;

                                cmd.ExecuteNonQuery();
                            }

                            foreach (DataRow row in purchaseItems.Rows)
                            {
                                string detailId = GenerateDetailId(con, transaction);

                                using (OracleCommand cmd = con.CreateCommand())
                                {
                                    cmd.Transaction = transaction;
                                    cmd.BindByName = true;

                                    cmd.CommandText = @"
                                        INSERT INTO PURCHASE_DETAILS
                                        (PURCHASE_DETAIL_ID, PURCHASE_PRICE, QUANTITY,
                                         PURCHASE_ID, PRODUCT_ID)
                                        VALUES
                                        (:detailId, :price, :quantity, :purchaseId, :productId)";

                                    cmd.Parameters.Add("detailId", OracleDbType.Varchar2).Value =
                                        detailId;

                                    cmd.Parameters.Add("price", OracleDbType.Decimal).Value =
                                        Convert.ToDecimal(row["PURCHASE_PRICE"]);

                                    cmd.Parameters.Add("quantity", OracleDbType.Int32).Value =
                                        Convert.ToInt32(row["QUANTITY"]);

                                    cmd.Parameters.Add("purchaseId", OracleDbType.Varchar2).Value =
                                        purchaseId;

                                    cmd.Parameters.Add("productId", OracleDbType.Varchar2).Value =
                                        Convert.ToString(row["PRODUCT_ID"]) ?? "";

                                    cmd.ExecuteNonQuery();
                                }

                                using (OracleCommand cmd = con.CreateCommand())
                                {
                                    cmd.Transaction = transaction;
                                    cmd.BindByName = true;

                                    cmd.CommandText = @"
                                        UPDATE PRODUCT
                                        SET STOCK_QUANTITY = STOCK_QUANTITY + :quantity,
                                            PURCHASE_PRICE = :price
                                        WHERE PRODUCT_ID = :productId";

                                    cmd.Parameters.Add("quantity", OracleDbType.Int32).Value =
                                        Convert.ToInt32(row["QUANTITY"]);

                                    cmd.Parameters.Add("price", OracleDbType.Decimal).Value =
                                        Convert.ToDecimal(row["PURCHASE_PRICE"]);

                                    cmd.Parameters.Add("productId", OracleDbType.Varchar2).Value =
                                        Convert.ToString(row["PRODUCT_ID"]) ?? "";

                                    int affected = cmd.ExecuteNonQuery();

                                    if (affected == 0)
                                    {
                                        throw new Exception(
                                            "Product not found: " + row["PRODUCT_NAME"]);
                                    }
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show(
                                "Purchase saved successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            ClearForm();
                            LoadPurchaseHistory();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Purchase could not be saved.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string GenerateDetailId(
            OracleConnection con,
            OracleTransaction transaction)
        {
            using (OracleCommand cmd = con.CreateCommand())
            {
                cmd.Transaction = transaction;

                cmd.CommandText = @"
                    SELECT NVL(MAX(TO_NUMBER(SUBSTR(PURCHASE_DETAIL_ID, 3))), 0) + 1
                    FROM PURCHASE_DETAILS
                    WHERE REGEXP_LIKE(PURCHASE_DETAIL_ID, '^PD[0-9]+$')";

                int nextId = Convert.ToInt32(cmd.ExecuteScalar());

                return "PD" + nextId.ToString("00");
            }
        }

        private void ClearForm()
        {
            purchaseItems.Clear();

            cmbSupplier.SelectedIndex = -1;
            cmbProduct.SelectedIndex = -1;

            dtpPurchaseDate.Value = DateTime.Today;

            txtQuantity.Clear();
            txtPurchasePrice.Clear();

            UpdateTotal();
            GeneratePurchaseId();
        }
    }
}