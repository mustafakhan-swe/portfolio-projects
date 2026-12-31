using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace CashAndCarry
{
    public partial class SuppliersForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private DataGridView grid = new DataGridView();

        private TextBox txtId = new TextBox();
        private TextBox txtName = new TextBox();
        private TextBox txtEmail = new TextBox();
        private TextBox txtStreet = new TextBox();
        private TextBox txtCity = new TextBox();
        private TextBox txtPostalCode = new TextBox();
        private TextBox txtContact = new TextBox();
        private TextBox txtSearch = new TextBox();

        public SuppliersForm()
        {
            InitializeComponent();
            CreateUI();
            LoadSuppliers();
        }

        private void SuppliersForm_Load(object? sender, EventArgs e)
        {
            // UI is initialized in the constructor.
        }

        private void CreateUI()
        {
            SuspendLayout();

            Text = "Cash and Carry - Suppliers";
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
                Text = "SUPPLIER MANAGEMENT",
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
                fields.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 25));

            for (int i = 0; i < 4; i++)
                fields.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 25));

            AddField(fields, "Supplier ID", txtId, 0, 0);
            AddField(fields, "Supplier Name", txtName, 1, 0);
            AddField(fields, "Email", txtEmail, 2, 0);
            AddField(fields, "Street", txtStreet, 3, 0);

            AddField(fields, "City", txtCity, 0, 2);
            AddField(fields, "Postal Code", txtPostalCode, 1, 2);
            AddField(fields, "Contact Number(s)", txtContact, 2, 2);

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

            AddButton(actions, "Add", AddSupplier);
            AddButton(actions, "Update", UpdateSupplier);
            AddButton(actions, "Delete", DeleteSupplier);
            AddButton(actions, "Clear", (s, e) => ClearFields());

            txtSearch.Width = 260;
            txtSearch.Height = 40;
            txtSearch.Margin = new Padding(20, 0, 0, 0);
            txtSearch.PlaceholderText = "Search suppliers by ID, name, city, email...";
            txtSearch.Font = AppTheme.NormalFont;
            txtSearch.BackColor = AppTheme.InputBackground;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) => LoadSuppliers(txtSearch.Text);

            actions.Controls.Add(txtSearch);
            main.Controls.Add(actions, 0, 2);

            // ── GRID ──
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = AppTheme.CardBackground;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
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

        // VALIDATE INPUT FIELDS
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Supplier ID and Supplier Name are required.");
                return false;
            }

            if (txtId.Text.Trim().Length > 10 ||
                txtName.Text.Trim().Length > 100 ||
                txtEmail.Text.Trim().Length > 100 ||
                txtStreet.Text.Trim().Length > 100 ||
                txtCity.Text.Trim().Length > 50 ||
                txtPostalCode.Text.Trim().Length > 10)
            {
                MessageBox.Show(
                    "One or more fields exceed the allowed length.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) &&
                !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Enter a valid email address.");
                return false;
            }

            return true;
        }

        // GET CONTACT NUMBERS
        private string[] GetContactNumbers()
        {
            return txtContact.Text
                .Split(new[] { ',', ';', '\n' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .Distinct()
                .ToArray();
        }

        // INSERT CONTACT NUMBERS
        private void SaveContacts(
            OracleConnection con,
            OracleTransaction transaction,
            string supplierId)
        {
            string[] numbers = GetContactNumbers();

            foreach (string number in numbers)
            {
                if (number.Length > 20)
                {
                    throw new Exception(
                        "Contact number cannot exceed 20 characters.");
                }

                using (OracleCommand cmd = new OracleCommand(
                    @"INSERT INTO SUPPLIER_CONTACT
              (SUPPLIER_ID, CONTACT_NUMBER)
              VALUES (:p_supplier_id, :p_contact_number)", con))
                {
                    cmd.Transaction = transaction;
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "p_supplier_id",
                        OracleDbType.Varchar2, 10).Value = supplierId;

                    cmd.Parameters.Add(
                        "p_contact_number",
                        OracleDbType.Varchar2, 20).Value = number;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // LOAD SUPPLIERS
        private void LoadSuppliers(string search = "")
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query =
                        @"SELECT S.SUPPLIER_ID,
                                 S.SUPPLIER_NAME,
                                 S.EMAIL,
                                 S.STREET,
                                 S.CITY,
                                 S.POSTAL_CODE,
                                 (SELECT LISTAGG(SC.CONTACT_NUMBER, ', ')
                                         WITHIN GROUP
                                         (ORDER BY SC.CONTACT_NUMBER)
                                  FROM SUPPLIER_CONTACT SC
                                  WHERE SC.SUPPLIER_ID = S.SUPPLIER_ID)
                                 AS CONTACT_NUMBERS
                          FROM SUPPLIER S
                          WHERE UPPER(S.SUPPLIER_ID) LIKE :search
                             OR UPPER(S.SUPPLIER_NAME) LIKE :search
                             OR UPPER(S.CITY) LIKE :search
                             OR UPPER(S.EMAIL) LIKE :search
                          ORDER BY S.SUPPLIER_ID";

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
                    "Supplier loading error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ADD SUPPLIER
        private void AddSupplier(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction =
                        con.BeginTransaction())
                    {
                        try
                        {
                            string query =
                                @"INSERT INTO SUPPLIER
                                  (SUPPLIER_ID, SUPPLIER_NAME, EMAIL,
                                   STREET, CITY, POSTAL_CODE)
                                  VALUES
                                  (:id, :name, :email, :street,
                                   :city, :postal)";

                            using (OracleCommand cmd =
                                new OracleCommand(query, con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2).Value =
                                    txtId.Text.Trim();

                                cmd.Parameters.Add(
                                    "name", OracleDbType.Varchar2).Value =
                                    txtName.Text.Trim();

                                cmd.Parameters.Add(
                                    "email", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtEmail.Text)
                                    ? (object)DBNull.Value
                                    : txtEmail.Text.Trim();

                                cmd.Parameters.Add(
                                    "street", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtStreet.Text)
                                    ? (object)DBNull.Value
                                    : txtStreet.Text.Trim();

                                cmd.Parameters.Add(
                                    "city", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtCity.Text)
                                    ? (object)DBNull.Value
                                    : txtCity.Text.Trim();

                                cmd.Parameters.Add(
                                    "postal", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtPostalCode.Text)
                                    ? (object)DBNull.Value
                                    : txtPostalCode.Text.Trim();

                                cmd.ExecuteNonQuery();
                            }

                            SaveContacts(
                                con, transaction, txtId.Text.Trim());

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Supplier added successfully.");
                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add supplier:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // UPDATE SUPPLIER
        private void UpdateSupplier(object? sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    using (OracleTransaction transaction =
                        con.BeginTransaction())
                    {
                        try
                        {
                            string query =
                                @"UPDATE SUPPLIER
                                  SET SUPPLIER_NAME = :name,
                                      EMAIL = :email,
                                      STREET = :street,
                                      CITY = :city,
                                      POSTAL_CODE = :postal
                                  WHERE SUPPLIER_ID = :id";

                            using (OracleCommand cmd =
                                new OracleCommand(query, con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "name", OracleDbType.Varchar2).Value =
                                    txtName.Text.Trim();

                                cmd.Parameters.Add(
                                    "email", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtEmail.Text)
                                    ? (object)DBNull.Value
                                    : txtEmail.Text.Trim();

                                cmd.Parameters.Add(
                                    "street", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtStreet.Text)
                                    ? (object)DBNull.Value
                                    : txtStreet.Text.Trim();

                                cmd.Parameters.Add(
                                    "city", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtCity.Text)
                                    ? (object)DBNull.Value
                                    : txtCity.Text.Trim();

                                cmd.Parameters.Add(
                                    "postal", OracleDbType.Varchar2).Value =
                                    string.IsNullOrWhiteSpace(txtPostalCode.Text)
                                    ? (object)DBNull.Value
                                    : txtPostalCode.Text.Trim();

                                cmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2).Value =
                                    txtId.Text.Trim();

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Supplier ID not found.");
                                    return;
                                }
                            }

                            // Replace the supplier's contact list.
                            using (OracleCommand deleteCmd =
                                new OracleCommand(
                                    "DELETE FROM SUPPLIER_CONTACT WHERE SUPPLIER_ID = :id",
                                    con))
                            {
                                deleteCmd.Transaction = transaction;
                                deleteCmd.BindByName = true;

                                deleteCmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2).Value =
                                    txtId.Text.Trim();

                                deleteCmd.ExecuteNonQuery();
                            }

                            SaveContacts(
                                con, transaction, txtId.Text.Trim());

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Supplier updated successfully.");
                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update supplier:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DELETE SUPPLIER
        private void DeleteSupplier(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Select a supplier first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this supplier?",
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

                    using (OracleTransaction transaction =
                        con.BeginTransaction())
                    {
                        try
                        {
                            using (OracleCommand contactCmd =
                                new OracleCommand(
                                    "DELETE FROM SUPPLIER_CONTACT WHERE SUPPLIER_ID = :id",
                                    con))
                            {
                                contactCmd.Transaction = transaction;
                                contactCmd.BindByName = true;

                                contactCmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2).Value =
                                    txtId.Text.Trim();

                                contactCmd.ExecuteNonQuery();
                            }

                            using (OracleCommand cmd =
                                new OracleCommand(
                                    "DELETE FROM SUPPLIER WHERE SUPPLIER_ID = :id",
                                    con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2).Value =
                                    txtId.Text.Trim();

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Supplier ID not found.");
                                    return;
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Supplier deleted successfully.");
                ClearFields();
                LoadSuppliers();
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to delete supplier. It may be linked to " +
                    "existing purchases.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECT SUPPLIER FROM GRID
        private void Grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["SUPPLIER_ID"].Value?.ToString() ?? "";

            txtName.Text =
                row.Cells["SUPPLIER_NAME"].Value?.ToString() ?? "";

            txtEmail.Text =
                row.Cells["EMAIL"].Value?.ToString() ?? "";

            txtStreet.Text =
                row.Cells["STREET"].Value?.ToString() ?? "";

            txtCity.Text =
                row.Cells["CITY"].Value?.ToString() ?? "";

            txtPostalCode.Text =
                row.Cells["POSTAL_CODE"].Value?.ToString() ?? "";

            txtContact.Text =
                row.Cells["CONTACT_NUMBERS"].Value?.ToString() ?? "";
        }

        // CLEAR ALL FIELDS
        private void ClearFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtStreet.Clear();
            txtCity.Clear();
            txtPostalCode.Clear();
            txtContact.Clear();

            txtSearch.Clear();

            grid.ClearSelection();
            grid.CurrentCell = null;

            txtId.Focus();
        }
    }
}