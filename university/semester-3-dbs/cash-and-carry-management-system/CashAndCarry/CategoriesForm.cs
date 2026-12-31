using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class CategoriesForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private DataGridView grid = new DataGridView();

        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtDescription = new TextBox();
        private TextBox txtSearch = new TextBox();

        public CategoriesForm()
        {
            InitializeComponent();
            CreateUI();
            LoadCategories();
        }

        private void CategoriesForm_Load(object? sender, EventArgs e)
        {
            // UI is initialized in the constructor.
        }

        private void CreateUI()
        {
            SuspendLayout();

            Text = "Cash and Carry - Categories";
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
                Text = "CATEGORY MANAGEMENT",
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
                ColumnCount = 2,
                RowCount = 4,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            for (int i = 0; i < 4; i++)
                fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

            AddField(fields, "Category ID", txtId, 0, 0);
            AddField(fields, "Category Name", txtName, 1, 0);
            AddField(fields, "Description", txtDescription, 0, 2);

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

            AddButton(actions, "Add", AddCategory);
            AddButton(actions, "Update", UpdateCategory);
            AddButton(actions, "Delete", DeleteCategory);
            AddButton(actions, "Clear", (s, e) => ClearFields());

            txtSearch.Width = 260;
            txtSearch.Height = 40;
            txtSearch.Margin = new Padding(20, 0, 0, 0);
            txtSearch.PlaceholderText = "Search categories by ID or name...";
            txtSearch.Font = AppTheme.NormalFont;
            txtSearch.BackColor = AppTheme.InputBackground;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) => LoadCategories(txtSearch.Text);

            actions.Controls.Add(txtSearch);
            main.Controls.Add(actions, 0, 2);

            // ── GRID ──
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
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

        // LOAD CATEGORIES
        private void LoadCategories(string search = "")
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"SELECT CATEGORY_ID, CATEGORY_NAME, DESCRIPTION
                          FROM CATEGORY
                          WHERE UPPER(CATEGORY_ID) LIKE :search
                             OR UPPER(CATEGORY_NAME) LIKE :search
                          ORDER BY CATEGORY_ID";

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
                    "Category loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // VALIDATE INPUT
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Category ID and Category Name are required.");

                return false;
            }

            return true;
        }

        // ADD CATEGORY
        private void AddCategory(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"INSERT INTO CATEGORY
                          (CATEGORY_ID, CATEGORY_NAME, DESCRIPTION)
                          VALUES (:id, :name, :description)";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "id", OracleDbType.Varchar2).Value =
                            txtId.Text.Trim();

                        cmd.Parameters.Add(
                            "name", OracleDbType.Varchar2).Value =
                            txtName.Text.Trim();

                        cmd.Parameters.Add(
                            "description", OracleDbType.Varchar2).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? (object)DBNull.Value
                                : txtDescription.Text.Trim();

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Category added successfully.");

                ClearFields();
                LoadCategories();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to add category:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // UPDATE CATEGORY
        private void UpdateCategory(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"UPDATE CATEGORY
                          SET CATEGORY_NAME = :name,
                              DESCRIPTION = :description
                          WHERE CATEGORY_ID = :id";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "name", OracleDbType.Varchar2).Value =
                            txtName.Text.Trim();

                        cmd.Parameters.Add(
                            "description", OracleDbType.Varchar2).Value =
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? (object)DBNull.Value
                                : txtDescription.Text.Trim();

                        cmd.Parameters.Add(
                            "id", OracleDbType.Varchar2).Value =
                            txtId.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Category ID not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Category updated successfully.");

                ClearFields();
                LoadCategories();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to update category:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DELETE CATEGORY
        private void DeleteCategory(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Select a category first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this category?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        "DELETE FROM CATEGORY WHERE CATEGORY_ID = :id";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "id", OracleDbType.Varchar2).Value =
                            txtId.Text.Trim();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show("Category ID not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Category deleted successfully.");

                ClearFields();
                LoadCategories();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to delete category. It may be linked to existing products.\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECT CATEGORY FROM GRID
        private void Grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CATEGORY_ID"].Value?.ToString() ?? "";

            txtName.Text =
                row.Cells["CATEGORY_NAME"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["DESCRIPTION"].Value?.ToString() ?? "";
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtDescription.Clear();

            // Clearing search reloads all categories.
            txtSearch.Clear();

            grid.ClearSelection();
            grid.CurrentCell = null;

            txtId.Focus();
        }
    }
}