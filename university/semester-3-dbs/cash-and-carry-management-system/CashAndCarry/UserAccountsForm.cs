using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CashAndCarry
{
    public class UserAccountsForm : Form
    {
        private readonly Color green = AppTheme.Primary;
        private readonly Color background = AppTheme.Background;

        private TextBox txtId = new();
        private TextBox txtUserName = new();
        private TextBox txtPassword = new();
        private TextBox txtFirstName = new();
        private TextBox txtLastName = new();
        private TextBox txtContact = new();
        private TextBox txtSearch = new();
        private ComboBox cmbRole = new();
        private DataGridView grid = new();

        public UserAccountsForm()
        {
            BuildForm();
            LoadUsers();
        }

        private void BuildForm()
        {
            SuspendLayout();
            Controls.Clear();

            Text = "User Accounts";
            BackColor = background;
            Font = AppTheme.NormalFont;
            Dock = DockStyle.Fill;
            AppTheme.StyleForm(this);

            TableLayoutPanel main = new()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 20),
                ColumnCount = 1,
                RowCount = 4,
                BackColor = background
            };

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ── TITLE ──
            Panel titlePanel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = background
            };

            Label title = new()
            {
                Text = "USER ACCOUNTS",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = green,
                TextAlign = ContentAlignment.MiddleLeft
            };

            titlePanel.Controls.Add(title);
            main.Controls.Add(titlePanel, 0, 0);

            // ── FIELDS CARD ──
            Panel fieldsWrapper = new()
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

            TableLayoutPanel fields = new()
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0),
                ColumnCount = 3,
                RowCount = 2
            };

            for (int i = 0; i < 3; i++)
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            for (int i = 0; i < 2; i++)
                fields.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            AddField(fields, "User ID", txtId, 0, 0);
            AddField(fields, "Username", txtUserName, 1, 0);
            AddField(fields, "Password", txtPassword, 2, 0);
            AddField(fields, "First Name", txtFirstName, 0, 1);
            AddField(fields, "Last Name", txtLastName, 1, 1);
            AddField(fields, "Contact Number", txtContact, 2, 1);

            txtPassword.UseSystemPasswordChar = true;

            cmbRole.Items.AddRange(new object[] { "Admin", "Cashier" });
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = AppTheme.NormalFont;
            cmbRole.BackColor = AppTheme.InputBackground;
            cmbRole.FlatStyle = FlatStyle.Flat;

            Panel rolePanel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2, 2, 12, 8)
            };

            Label roleLabel = new()
            {
                Text = "Role",
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary
            };

            cmbRole.Dock = DockStyle.Top;
            cmbRole.Height = 32;

            rolePanel.Controls.Add(cmbRole);
            rolePanel.Controls.Add(roleLabel);

            fields.Controls.Add(rolePanel, 2, 1);

            fieldsWrapper.Controls.Add(fields);
            main.Controls.Add(fieldsWrapper, 0, 1);

            // ── ACTIONS ──
            FlowLayoutPanel actions = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 8),
                BackColor = background
            };

            AddButton(actions, "Add", AddUser);
            AddButton(actions, "Update", UpdateUser);
            AddButton(actions, "Delete", DeleteUser);
            AddButton(actions, "Clear", ClearFields);

            main.Controls.Add(actions, 0, 2);

            // ── SEARCH + GRID ──
            TableLayoutPanel gridLayout = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = background,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel searchPanel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                Padding = new Padding(0, 6, 0, 6)
            };

            txtSearch.PlaceholderText = "Search by ID, username or name...";
            txtSearch.Width = 300;
            txtSearch.Height = 36;
            txtSearch.Font = AppTheme.NormalFont;
            txtSearch.BackColor = AppTheme.InputBackground;
            txtSearch.ForeColor = AppTheme.TextPrimary;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(2, 6);
            txtSearch.TextChanged += (s, e) => LoadUsers(txtSearch.Text);

            searchPanel.Controls.Add(txtSearch);
            gridLayout.Controls.Add(searchPanel, 0, 0);

            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = AppTheme.CardBackground;
            grid.RowHeadersVisible = false;
            grid.CellClick += Grid_CellClick;

            AppTheme.StyleGrid(grid);

            gridLayout.Controls.Add(grid, 0, 1);
            main.Controls.Add(gridLayout, 0, 3);

            Controls.Add(main);

            ResumeLayout();
        }

        private void AddField(TableLayoutPanel parent, string labelText,
            TextBox textbox, int column, int row)
        {
            Panel panel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(2, 2, 12, 8)
            };

            Label label = new()
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary
            };

            textbox.Dock = DockStyle.Top;
            textbox.Font = AppTheme.NormalFont;
            textbox.Height = 32;
            textbox.BackColor = AppTheme.InputBackground;
            textbox.ForeColor = AppTheme.TextPrimary;
            textbox.BorderStyle = BorderStyle.FixedSingle;

            panel.Controls.Add(textbox);
            panel.Controls.Add(label);
            parent.Controls.Add(panel, column, row);
        }

        private void AddButton(FlowLayoutPanel panel, string text, Action action)
        {
            Button button = new()
            {
                Text = text,
                Width = 105,
                Height = 40,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };

            AppTheme.StyleButton(button);
            button.Click += (s, e) => action();
            panel.Controls.Add(button);
        }

        private void LoadUsers(string search = "")
        {
            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                using OracleCommand cmd = new OracleCommand(
                    @"SELECT USER_ID, USER_NAME, CONTACT_NUMBER,
                             ROLE, FIRST_NAME, LAST_NAME
                      FROM USER_ACCOUNT
                      WHERE UPPER(USER_ID) LIKE UPPER(:search)
                         OR UPPER(USER_NAME) LIKE UPPER(:search)
                         OR UPPER(FIRST_NAME) LIKE UPPER(:search)
                         OR UPPER(LAST_NAME) LIKE UPPER(:search)
                      ORDER BY USER_ID", con);

                cmd.BindByName = true;
                cmd.Parameters.Add("search", OracleDbType.Varchar2).Value =
                    "%" + search.Trim() + "%";

                DataTable dt = new();
                using OracleDataAdapter adapter = new(cmd);
                adapter.Fill(dt);

                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load users: " + ex.Message);
            }
        }

        private bool ValidateFields(bool requirePassword)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }

            if (requirePassword && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.");
                return false;
            }

            if (txtId.Text.Trim().Length > 10 ||
                txtUserName.Text.Trim().Length > 50 ||
                txtPassword.Text.Length > 200 ||
                txtFirstName.Text.Trim().Length > 50 ||
                txtLastName.Text.Trim().Length > 50 ||
                txtContact.Text.Trim().Length > 20)
            {
                MessageBox.Show("One or more fields exceed the database column limit.");
                return false;
            }

            return true;
        }

        private void AddUser()
        {
            if (!ValidateFields(true)) return;

            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                using OracleCommand cmd = new(
                    @"INSERT INTO USER_ACCOUNT
                      (USER_ID, USER_NAME, PASSWORD_HASH, CONTACT_NUMBER,
                       ROLE, FIRST_NAME, LAST_NAME)
                      VALUES
                      (:id, :username, :password, :contact,
                       :role, :firstname, :lastname)", con);

                AddParameters(cmd, true);
                cmd.ExecuteNonQuery();

                MessageBox.Show("User account added successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add user: " + ex.Message);
            }
        }

        private void UpdateUser()
        {
            if (!ValidateFields(false)) return;

            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                string sql = string.IsNullOrWhiteSpace(txtPassword.Text)
                    ? @"UPDATE USER_ACCOUNT SET
                        USER_NAME=:username, CONTACT_NUMBER=:contact,
                        ROLE=:role, FIRST_NAME=:firstname, LAST_NAME=:lastname
                        WHERE USER_ID=:id"
                    : @"UPDATE USER_ACCOUNT SET
                        USER_NAME=:username, PASSWORD_HASH=:password,
                        CONTACT_NUMBER=:contact, ROLE=:role,
                        FIRST_NAME=:firstname, LAST_NAME=:lastname
                        WHERE USER_ID=:id";

                using OracleCommand cmd = new(sql, con);
                cmd.BindByName = true;

                cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = txtUserName.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                    cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = txtPassword.Text;

                cmd.Parameters.Add("contact", OracleDbType.Varchar2).Value =
                    string.IsNullOrWhiteSpace(txtContact.Text) ? DBNull.Value : txtContact.Text.Trim();

                cmd.Parameters.Add("role", OracleDbType.Varchar2).Value = cmbRole.Text;
                cmd.Parameters.Add("firstname", OracleDbType.Varchar2).Value = txtFirstName.Text.Trim();
                cmd.Parameters.Add("lastname", OracleDbType.Varchar2).Value = txtLastName.Text.Trim();
                cmd.Parameters.Add("id", OracleDbType.Varchar2).Value = txtId.Text.Trim();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    MessageBox.Show("User account not found.");
                    return;
                }

                MessageBox.Show("User account updated successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update user: " + ex.Message);
            }
        }

        private void DeleteUser()
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this user?",
                "Confirm Delete", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                using OracleCommand cmd = new(
                    "DELETE FROM USER_ACCOUNT WHERE USER_ID=:id", con);

                cmd.Parameters.Add("id", OracleDbType.Varchar2).Value = txtId.Text.Trim();

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    MessageBox.Show("User account not found.");
                    return;
                }

                MessageBox.Show("User account deleted successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (OracleException ex) when (ex.Number == 2292)
            {
                MessageBox.Show(
                    "This user cannot be deleted because existing sales records are linked to this account.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to delete user: " + ex.Message);
            }
        }

        private void AddParameters(OracleCommand cmd, bool includePassword)
        {
            cmd.BindByName = true;

            cmd.Parameters.Add("id", OracleDbType.Varchar2).Value = txtId.Text.Trim();
            cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = txtUserName.Text.Trim();
            cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = txtPassword.Text;
            cmd.Parameters.Add("contact", OracleDbType.Varchar2).Value =
                string.IsNullOrWhiteSpace(txtContact.Text) ? DBNull.Value : txtContact.Text.Trim();
            cmd.Parameters.Add("role", OracleDbType.Varchar2).Value = cmbRole.Text;
            cmd.Parameters.Add("firstname", OracleDbType.Varchar2).Value = txtFirstName.Text.Trim();
            cmd.Parameters.Add("lastname", OracleDbType.Varchar2).Value = txtLastName.Text.Trim();
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            txtId.Text = row.Cells["USER_ID"].Value?.ToString() ?? "";
            txtUserName.Text = row.Cells["USER_NAME"].Value?.ToString() ?? "";
            txtContact.Text = row.Cells["CONTACT_NUMBER"].Value?.ToString() ?? "";
            cmbRole.Text = row.Cells["ROLE"].Value?.ToString() ?? "";
            txtFirstName.Text = row.Cells["FIRST_NAME"].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells["LAST_NAME"].Value?.ToString() ?? "";
            txtPassword.Clear();
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtUserName.Clear();
            txtPassword.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtContact.Clear();
            txtSearch.Clear();
            cmbRole.SelectedIndex = -1;
            grid.ClearSelection();
            txtId.Focus();
        }
    }
}