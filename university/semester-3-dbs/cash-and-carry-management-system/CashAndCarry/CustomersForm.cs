using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CashAndCarry
{
    public partial class CustomersForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private DataGridView grid = new DataGridView();

        private TextBox txtId = new TextBox();
        private TextBox txtFirstName = new TextBox();
        private TextBox txtLastName = new TextBox();
        private TextBox txtStreet = new TextBox();
        private TextBox txtCity = new TextBox();
        private TextBox txtPostalCode = new TextBox();
        private TextBox txtContacts = new TextBox();
        private TextBox txtSearch = new TextBox();

        public CustomersForm()
        {
            InitializeComponent();
            BuildForm();
            LoadCustomers();
        }

        private void BuildForm()
        {
            SuspendLayout();
            Controls.Clear();

            Text = "Cash and Carry - Customers";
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
                Text = "CUSTOMER MANAGEMENT",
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

            AddField(fields, "Customer ID", txtId, 0, 0);
            AddField(fields, "First Name", txtFirstName, 1, 0);
            AddField(fields, "Last Name", txtLastName, 2, 0);
            AddField(fields, "Street", txtStreet, 3, 0);

            AddField(fields, "City", txtCity, 0, 2);
            AddField(fields, "Postal Code", txtPostalCode, 1, 2);
            AddField(fields, "Contact Number(s)", txtContacts, 2, 2);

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

            AddButton(actions, "Add", AddCustomer);
            AddButton(actions, "Update", UpdateCustomer);
            AddButton(actions, "Delete", DeleteCustomer);
            AddButton(actions, "Clear", (s, e) => ClearFields());

            txtSearch.Width = 260;
            txtSearch.Height = 40;
            txtSearch.Margin = new Padding(20, 0, 0, 0);
            txtSearch.PlaceholderText = "Search customers by ID, name, city...";
            txtSearch.Font = AppTheme.NormalFont;
            txtSearch.BackColor = AppTheme.InputBackground;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (s, e) => LoadCustomers(txtSearch.Text);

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

        // LOAD CUSTOMERS
        private void LoadCustomers(string search = "")
        {
            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT
                            C.CUSTOMER_ID,
                            C.FIRST_NAME,
                            C.LAST_NAME,
                            C.STREET,
                            C.CITY,
                            C.POSTAL_CODE,
                            (
                                SELECT LISTAGG(CC.CONTACT_NUMBER, ', ')
                                    WITHIN GROUP (ORDER BY CC.CONTACT_NUMBER)
                                FROM CUSTOMER_CONTACT CC
                                WHERE CC.CUSTOMER_ID = C.CUSTOMER_ID
                            ) AS CONTACT_NUMBERS
                        FROM CUSTOMER C
                        WHERE
                            UPPER(C.CUSTOMER_ID) LIKE :search
                            OR UPPER(C.FIRST_NAME) LIKE :search
                            OR UPPER(C.LAST_NAME) LIKE :search
                            OR UPPER(C.CITY) LIKE :search
                        ORDER BY C.CUSTOMER_ID";

                    using (OracleCommand cmd =
                        new OracleCommand(query, con))
                    {
                        cmd.BindByName = true;

                        cmd.Parameters.Add(
                            "search", OracleDbType.Varchar2)
                            .Value = "%" + search.Trim().ToUpper() + "%";

                        DataTable dt = new DataTable();

                        using (OracleDataAdapter adapter =
                            new OracleDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        grid.DataSource = dt;
                        grid.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customers:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // VALIDATE INPUT
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show(
                    "Customer ID, First Name and Last Name are required.");

                return false;
            }

            if (txtId.Text.Trim().Length > 10 ||
                txtFirstName.Text.Trim().Length > 50 ||
                txtLastName.Text.Trim().Length > 50 ||
                txtStreet.Text.Trim().Length > 100 ||
                txtCity.Text.Trim().Length > 50 ||
                txtPostalCode.Text.Trim().Length > 10)
            {
                MessageBox.Show(
                    "One or more fields exceed the allowed length.");

                return false;
            }

            string[] contacts = GetContactNumbers();

            if (contacts.Any(c => c.Length > 20))
            {
                MessageBox.Show(
                    "Each contact number must be 20 characters or less.");

                return false;
            }

            return true;
        }

        // GET CONTACT NUMBERS
        private string[] GetContactNumbers()
        {
            return txtContacts.Text
                .Split(
                    new[] { ',', ';', '\n', '\r' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.Trim())
                .Where(c => c.Length > 0)
                .Distinct()
                .ToArray();
        }

        // ADD CUSTOMER
        private void AddCustomer(object? sender, EventArgs e)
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
                            string query = @"
                                INSERT INTO CUSTOMER
                                (CUSTOMER_ID, FIRST_NAME, LAST_NAME,
                                 STREET, CITY, POSTAL_CODE)
                                VALUES
                                (:id, :firstName, :lastName,
                                 :street, :city, :postalCode)";

                            using (OracleCommand cmd =
                                new OracleCommand(query, con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                AddCustomerParameters(cmd);
                                cmd.ExecuteNonQuery();
                            }

                            SaveContacts(con, transaction);

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Customer added successfully.");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add customer:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // UPDATE CUSTOMER
        private void UpdateCustomer(object? sender, EventArgs e)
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
                            string query = @"
                                UPDATE CUSTOMER
                                SET FIRST_NAME = :firstName,
                                    LAST_NAME = :lastName,
                                    STREET = :street,
                                    CITY = :city,
                                    POSTAL_CODE = :postalCode
                                WHERE CUSTOMER_ID = :id";

                            using (OracleCommand cmd =
                                new OracleCommand(query, con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                AddCustomerParameters(cmd);

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                    throw new Exception(
                                        "Customer ID not found.");
                            }

                            using (OracleCommand deleteCmd =
                                new OracleCommand(
                                    @"DELETE FROM CUSTOMER_CONTACT
                                      WHERE CUSTOMER_ID = :id", con))
                            {
                                deleteCmd.Transaction = transaction;
                                deleteCmd.BindByName = true;

                                deleteCmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2, 10)
                                    .Value = txtId.Text.Trim();

                                deleteCmd.ExecuteNonQuery();
                            }

                            SaveContacts(con, transaction);

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Customer updated successfully.");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update customer:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DELETE CUSTOMER
        private void DeleteCustomer(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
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
                            using (OracleCommand cmd =
                                new OracleCommand(
                                    @"DELETE FROM CUSTOMER_CONTACT
                                      WHERE CUSTOMER_ID = :id", con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2, 10)
                                    .Value = txtId.Text.Trim();

                                cmd.ExecuteNonQuery();
                            }

                            using (OracleCommand cmd =
                                new OracleCommand(
                                    @"DELETE FROM CUSTOMER
                                      WHERE CUSTOMER_ID = :id", con))
                            {
                                cmd.Transaction = transaction;
                                cmd.BindByName = true;

                                cmd.Parameters.Add(
                                    "id", OracleDbType.Varchar2, 10)
                                    .Value = txtId.Text.Trim();

                                int rows = cmd.ExecuteNonQuery();

                                if (rows == 0)
                                    throw new Exception(
                                        "Customer was not found.");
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

                MessageBox.Show("Customer deleted successfully.");
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete customer. This customer may be linked to existing sales.\n\n"
                    + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CUSTOMER PARAMETERS
        private void AddCustomerParameters(OracleCommand cmd)
        {
            cmd.Parameters.Add(
                "id", OracleDbType.Varchar2, 10)
                .Value = txtId.Text.Trim();

            cmd.Parameters.Add(
                "firstName", OracleDbType.Varchar2, 50)
                .Value = txtFirstName.Text.Trim();

            cmd.Parameters.Add(
                "lastName", OracleDbType.Varchar2, 50)
                .Value = txtLastName.Text.Trim();

            cmd.Parameters.Add(
                "street", OracleDbType.Varchar2, 100)
                .Value = string.IsNullOrWhiteSpace(txtStreet.Text)
                    ? (object)DBNull.Value
                    : txtStreet.Text.Trim();

            cmd.Parameters.Add(
                "city", OracleDbType.Varchar2, 50)
                .Value = string.IsNullOrWhiteSpace(txtCity.Text)
                    ? (object)DBNull.Value
                    : txtCity.Text.Trim();

            cmd.Parameters.Add(
                "postalCode", OracleDbType.Varchar2, 10)
                .Value = string.IsNullOrWhiteSpace(txtPostalCode.Text)
                    ? (object)DBNull.Value
                    : txtPostalCode.Text.Trim();
        }

        // SAVE CUSTOMER CONTACTS
        private void SaveContacts(
            OracleConnection con,
            OracleTransaction transaction)
        {
            foreach (string contact in GetContactNumbers())
            {
                using (OracleCommand cmd = new OracleCommand(
                    @"INSERT INTO CUSTOMER_CONTACT
                      (CUSTOMER_ID, CONTACT_NUMBER)
                      VALUES (:id, :contact)", con))
                {
                    cmd.Transaction = transaction;
                    cmd.BindByName = true;

                    cmd.Parameters.Add(
                        "id", OracleDbType.Varchar2, 10)
                        .Value = txtId.Text.Trim();

                    cmd.Parameters.Add(
                        "contact", OracleDbType.Varchar2, 20)
                        .Value = contact;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // GRID ROW SELECTION
        private void Grid_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtId.Text = GetCellValue(row, "CUSTOMER_ID");
            txtFirstName.Text = GetCellValue(row, "FIRST_NAME");
            txtLastName.Text = GetCellValue(row, "LAST_NAME");
            txtStreet.Text = GetCellValue(row, "STREET");
            txtCity.Text = GetCellValue(row, "CITY");
            txtPostalCode.Text = GetCellValue(row, "POSTAL_CODE");
            txtContacts.Text = GetCellValue(row, "CONTACT_NUMBERS");
        }

        private string GetCellValue(
            DataGridViewRow row,
            string columnName)
        {
            object? value = row.Cells[columnName].Value;

            return value == null || value == DBNull.Value
                ? ""
                : value.ToString() ?? "";
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtStreet.Clear();
            txtCity.Clear();
            txtPostalCode.Clear();
            txtContacts.Clear();
            txtSearch.Clear();

            grid.ClearSelection();
            grid.CurrentCell = null;

            txtId.Focus();

            LoadCustomers();
        }

        // DESIGNER EVENT HANDLER
        private void CustomersForm_Load(object? sender, EventArgs e)
        {
        }
    }
}