using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class ProductsForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private DataGridView grid = new DataGridView();
        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtDescription = new TextBox();
        private TextBox txtPurchasePrice = new TextBox();
        private TextBox txtSellingPrice = new TextBox();
        private TextBox txtStock = new TextBox();
        private ComboBox cmbCategory = new ComboBox();
        private TextBox txtSearch = new TextBox();

        public ProductsForm()
        {
            InitializeComponent();
            CreateUI();
            LoadCategories();
            LoadProducts();
        }

        private void ProductsForm_Load(object? sender, EventArgs e)
        {
            // UI is initialized in the constructor.
        }

        private void CreateUI()
        {
            SuspendLayout();

            Text = "Cash and Carry - Products";
            WindowState = FormWindowState.Normal;
            MinimumSize = new Size(0, 0);
            BackColor = background;
            Font = AppTheme.NormalFont;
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
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ── TITLE ──
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label title = new Label
            {
                Text = "PRODUCT MANAGEMENT",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(title);
            main.Controls.Add(titlePanel, 0, 0);

            // ── FIELDS PANEL (white card with border) ──
            Panel fieldsWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(18, 14, 18, 14),
                Margin = new Padding(0, 0, 0, 10)
            };

            fieldsWrapper.Paint += (s, e) =>
            {
                using Pen pen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0,
                    fieldsWrapper.Width - 1, fieldsWrapper.Height - 1);
            };

            TableLayoutPanel fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            for (int i = 0; i < 4; i++)
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            for (int i = 0; i < 4; i++)
                fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

            AddField(fields, "Product ID", txtId, 0, 0);
            AddField(fields, "Product Name", txtName, 1, 0);
            AddField(fields, "Description", txtDescription, 2, 0);
            AddField(fields, "Purchase Price", txtPurchasePrice, 3, 0);
            AddField(fields, "Selling Price", txtSellingPrice, 0, 2);
            AddField(fields, "Stock Quantity", txtStock, 1, 2);

            Label categoryLabel = new Label
            {
                Text = "Category",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                Margin = new Padding(2, 4, 12, 2)
            };

            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = AppTheme.NormalFont;
            cmbCategory.BackColor = AppTheme.InputBackground;
            cmbCategory.Margin = new Padding(2, 2, 12, 8);

            fields.Controls.Add(categoryLabel, 2, 2);
            fields.Controls.Add(cmbCategory, 2, 3);

            fieldsWrapper.Controls.Add(fields);
            main.Controls.Add(fieldsWrapper, 0, 1);

            // ── ACTIONS ──
            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 8),
                BackColor = background
            };

            AddButton(actions, "Add", AddProduct);
            AddButton(actions, "Update", UpdateProduct);
            AddButton(actions, "Delete", DeleteProduct);
            AddButton(actions, "Clear", (s, e) => ClearFields());

            txtSearch.Width = 260;
            txtSearch.Height = 40;
            txtSearch.Margin = new Padding(20, 0, 0, 0);
            txtSearch.PlaceholderText = "Search products by ID or name...";
            txtSearch.Font = AppTheme.NormalFont;
            txtSearch.BackColor = AppTheme.InputBackground;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) => LoadProducts(txtSearch.Text);

            actions.Controls.Add(txtSearch);
            main.Controls.Add(actions, 0, 2);

            // ── GRID ──
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = AppTheme.CardBackground;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.CellClick += Grid_CellClick;

            AppTheme.StyleGrid(grid);

            main.Controls.Add(grid, 0, 3);

            Controls.Add(main);

            ResumeLayout();
        }

        private void AddField(
            TableLayoutPanel panel,
            string labelText,
            Control input,
            int column,
            int row)
        {
            Label label = new Label
            {
                Text = labelText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                Margin = new Padding(2, 4, 12, 2)
            };

            input.Dock = DockStyle.Fill;
            input.Font = AppTheme.NormalFont;
            input.Margin = new Padding(2, 2, 12, 8);

            if (input is TextBox tb)
            {
                tb.BackColor = AppTheme.InputBackground;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            panel.Controls.Add(label, column, row);
            panel.Controls.Add(input, column, row + 1);
        }

        private void AddButton(
            FlowLayoutPanel panel,
            string text,
            EventHandler click)
        {
            Button button = new Button
            {
                Text = text,
                Width = 105,
                Height = 40,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };

            AppTheme.StyleButton(button);
            button.Click += click;
            panel.Controls.Add(button);
        }

        private void LoadCategories()
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        "SELECT CATEGORY_ID, CATEGORY_NAME " +
                        "FROM CATEGORY ORDER BY CATEGORY_NAME";

                    using (OracleDataAdapter adapter =
                        new OracleDataAdapter(query, con))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbCategory.DataSource = table;
                        cmbCategory.DisplayMember = "CATEGORY_NAME";
                        cmbCategory.ValueMember = "CATEGORY_ID";

                        // No category selected by default.
                        cmbCategory.SelectedIndex = -1;
                    }
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Category loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadProducts(string search = "")
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"SELECT P.PRODUCT_ID, P.PRODUCT_NAME,
                                 P.DESCRIPTION, P.PURCHASE_PRICE,
                                 P.SELLING_PRICE, P.STOCK_QUANTITY,
                                 P.CATEGORY_ID, C.CATEGORY_NAME
                          FROM PRODUCT P
                          LEFT JOIN CATEGORY C
                          ON P.CATEGORY_ID = C.CATEGORY_ID
                          WHERE UPPER(P.PRODUCT_ID) LIKE :search
                             OR UPPER(P.PRODUCT_NAME) LIKE :search
                          ORDER BY P.PRODUCT_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "search", OracleDbType.Varchar2).Value =
                            "%" + search.Trim().ToUpper() + "%";

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            grid.DataSource = table;
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Product loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPurchasePrice.Text) ||
                string.IsNullOrWhiteSpace(txtSellingPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text) ||
                cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }

            if (!decimal.TryParse(txtPurchasePrice.Text, out decimal purchase) ||
                !decimal.TryParse(txtSellingPrice.Text, out decimal selling) ||
                !int.TryParse(txtStock.Text, out int stock) ||
                purchase < 0 || selling < 0 || stock < 0)
            {
                MessageBox.Show(
                    "Enter valid non-negative prices and stock quantity.");
                return false;
            }

            return true;
        }

        private void AddProduct(object? sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"INSERT INTO PRODUCT
                          (PRODUCT_ID, PRODUCT_NAME, DESCRIPTION,
                           PURCHASE_PRICE, SELLING_PRICE,
                           STOCK_QUANTITY, CATEGORY_ID)
                          VALUES
                          (:id, :name, :description, :purchase,
                           :selling, :stock, :category)";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        AddParameters(cmd);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully.");
                ClearFields();
                LoadProducts();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to add product:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateProduct(object? sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"UPDATE PRODUCT SET
                          PRODUCT_NAME = :name,
                          DESCRIPTION = :description,
                          PURCHASE_PRICE = :purchase,
                          SELLING_PRICE = :selling,
                          STOCK_QUANTITY = :stock,
                          CATEGORY_ID = :category
                          WHERE PRODUCT_ID = :id";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        AddParameters(cmd);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Product ID not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Product updated successfully.");
                ClearFields();
                LoadProducts();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to update product:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DeleteProduct(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleCommand cmd = new OracleCommand(
                        "DELETE FROM PRODUCT WHERE PRODUCT_ID = :id", con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "id", OracleDbType.Varchar2).Value =
                            txtId.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Product ID not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Product deleted successfully.");
                ClearFields();
                LoadProducts();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to delete product. It may be linked to purchases or sales.\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddParameters(OracleCommand cmd)
        {
            cmd.BindByName = true;

            if (cmbCategory.SelectedValue == null)
            {
                throw new InvalidOperationException(
                    "Please select a valid category.");
            }

            cmd.Parameters.Add("id", OracleDbType.Varchar2).Value =
                txtId.Text.Trim();

            cmd.Parameters.Add("name", OracleDbType.Varchar2).Value =
                txtName.Text.Trim();

            cmd.Parameters.Add("description", OracleDbType.Varchar2).Value =
                txtDescription.Text.Trim();

            cmd.Parameters.Add("purchase", OracleDbType.Decimal).Value =
                decimal.Parse(txtPurchasePrice.Text);

            cmd.Parameters.Add("selling", OracleDbType.Decimal).Value =
                decimal.Parse(txtSellingPrice.Text);

            cmd.Parameters.Add("stock", OracleDbType.Int32).Value =
                int.Parse(txtStock.Text);

            cmd.Parameters.Add("category", OracleDbType.Varchar2).Value =
                cmbCategory.SelectedValue.ToString()!;
        }

        private void Grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["PRODUCT_ID"].Value?.ToString() ?? "";

            txtName.Text =
                row.Cells["PRODUCT_NAME"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["DESCRIPTION"].Value?.ToString() ?? "";

            txtPurchasePrice.Text =
                row.Cells["PURCHASE_PRICE"].Value?.ToString() ?? "";

            txtSellingPrice.Text =
                row.Cells["SELLING_PRICE"].Value?.ToString() ?? "";

            txtStock.Text =
                row.Cells["STOCK_QUANTITY"].Value?.ToString() ?? "";

            cmbCategory.SelectedValue =
                row.Cells["CATEGORY_ID"].Value?.ToString() ?? "";
        }

        private void ClearFields()
        {
            // Clear all input fields.
            txtId.Clear();
            txtName.Clear();
            txtDescription.Clear();
            txtPurchasePrice.Clear();
            txtSellingPrice.Clear();
            txtStock.Clear();

            // Clear category selection.
            cmbCategory.SelectedIndex = -1;

            // Clear search and reload the complete product list.
            txtSearch.Clear();

            // Remove selected row from the grid.
            grid.ClearSelection();
            grid.CurrentCell = null;

            // Return cursor to Product ID.
            txtId.Focus();
        }
    }
}