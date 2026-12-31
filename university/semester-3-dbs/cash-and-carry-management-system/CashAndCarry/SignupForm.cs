using Oracle.ManagedDataAccess.Client;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CashAndCarry
{
    public class SignupForm : Form
    {
        public string? RegisteredUsername { get; private set; }

        private TextBox? txtFirstName;
        private TextBox? txtLastName;
        private TextBox? txtUsername;
        private TextBox? txtPassword;
        private TextBox? txtConfirmPassword;
        private TextBox? txtContact;
        private Button? btnSignUp;

        public SignupForm()
        {
            BuildForm();
        }

        private void BuildForm()
        {
            SuspendLayout();

            Text = "Cash and Carry - Create Account";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1080, 780);
            MinimumSize = new Size(1000, 720);
            BackColor = AppTheme.Background;
            Font = AppTheme.NormalFont;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            AppTheme.StyleForm(this);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.Background,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            root.Controls.Add(BuildBrandPanel(), 0, 0);
            root.Controls.Add(BuildFormPanel(), 1, 0);

            ResumeLayout();
        }

        // ── LEFT: BRAND PANEL (same style as login) ────────────────
        private Panel BuildBrandPanel()
        {
            Panel brand = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PrimaryDark
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = AppTheme.PrimaryDark,
                Padding = new Padding(24, 60, 24, 40)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
            brand.Controls.Add(layout);

            layout.Controls.Add(
                new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.PrimaryDark },
                0, 0);

            Panel center = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PrimaryDark
            };

            Label iconLabel = new Label
            {
                Text = "\uE7BF",
                Font = new Font("Segoe MDL2 Assets", 48),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 90,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.PrimaryDark
            };

            Label brandTitle = new Label
            {
                Text = "CASH AND CARRY",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 46,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.PrimaryDark
            };

            Label divider = new Label
            {
                Text = "───────────",
                Font = new Font("Segoe UI", 12),
                ForeColor = AppTheme.Accent,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.PrimaryDark
            };

            Label tagline = new Label
            {
                Text = "JOIN US AS A CASHIER",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = AppTheme.SidebarText,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.PrimaryDark
            };

            center.Controls.Add(tagline);
            center.Controls.Add(divider);
            center.Controls.Add(brandTitle);
            center.Controls.Add(iconLabel);

            layout.Controls.Add(center, 0, 1);

            Label footer = new Label
            {
                Text = "© 2026 Cash and Carry. All rights reserved.",
                Font = new Font("Segoe UI", 8),
                ForeColor = AppTheme.SidebarText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomCenter,
                BackColor = AppTheme.PrimaryDark
            };
            layout.Controls.Add(footer, 0, 2);

            return brand;
        }

        // ── RIGHT: SIGNUP CARD ─────────────────────────────────────
        private Panel BuildFormPanel()
        {
            Panel outer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background
            };

            Panel card = new Panel
            {
                BackColor = AppTheme.CardBackground,
                Size = new Size(500, 700)
            };

            void CenterCard()
            {
                card.Location = new Point(
                    Math.Max(20, (outer.ClientSize.Width - card.Width) / 2),
                    Math.Max(20, (outer.ClientSize.Height - card.Height) / 2));
            }
            outer.Resize += (s, e) => CenterCard();
            CenterCard();

            card.Paint += (s, e) =>
            {
                using Pen borderPen = new Pen(AppTheme.Border, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0,
                    card.Width - 1, card.Height - 1);

                using SolidBrush accent = new SolidBrush(AppTheme.Primary);
                e.Graphics.FillRectangle(accent, 0, 0, card.Width, 5);
            };

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(40, 32, 40, 24)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            card.Controls.Add(content);

            Label title = new Label
            {
                Text = "Create Your Account",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AppTheme.CardBackground
            };
            content.Controls.Add(title, 0, 0);

            Label subtitle = new Label
            {
                Text = "Register as a Cashier to get started",
                Dock = DockStyle.Fill,
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = AppTheme.CardBackground
            };
            content.Controls.Add(subtitle, 0, 1);

            content.Controls.Add(
                new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.CardBackground },
                0, 2);

            // First + Last Name
            TableLayoutPanel nameRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            nameRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            nameRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            nameRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            nameRow.Controls.Add(
                MakeLabeledInput("FIRST NAME", "\uE77B", out txtFirstName, false,
                    new Padding(0, 0, 4, 0)), 0, 0);
            nameRow.Controls.Add(
                MakeLabeledInput("LAST NAME", "\uE77B", out txtLastName, false,
                    new Padding(4, 0, 0, 0)), 1, 0);
            content.Controls.Add(nameRow, 0, 3);

            // Username
            content.Controls.Add(
                MakeLabeledInput("USERNAME", "\uE77B", out txtUsername, false,
                    new Padding(0)), 0, 4);

            // Password + Confirm
            TableLayoutPanel pwdRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            pwdRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pwdRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            pwdRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            pwdRow.Controls.Add(
                MakeLabeledInput("PASSWORD", "\uE72E", out txtPassword, true,
                    new Padding(0, 0, 4, 0)), 0, 0);
            pwdRow.Controls.Add(
                MakeLabeledInput("CONFIRM PASSWORD", "\uE72E", out txtConfirmPassword, true,
                    new Padding(4, 0, 0, 0)), 1, 0);
            content.Controls.Add(pwdRow, 0, 5);

            // Contact
            content.Controls.Add(
                MakeLabeledInput("CONTACT NUMBER", "\uE717", out txtContact, false,
                    new Padding(0)), 0, 6);

            // SIGN UP button
            btnSignUp = new Button
            {
                Text = "SIGN UP",
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(0, 10, 0, 10)
            };
            btnSignUp.FlatAppearance.BorderSize = 0;
            btnSignUp.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryHover;
            btnSignUp.FlatAppearance.MouseDownBackColor = AppTheme.PrimaryDark;
            btnSignUp.Click += BtnSignUp_Click;
            content.Controls.Add(btnSignUp, 0, 7);

            // Sign In link
            Panel linkPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground
            };

            FlowLayoutPanel linkFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            Label alreadyLabel = new Label
            {
                Text = "Already have an account?",
                AutoSize = true,
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.TextSecondary,
                Margin = new Padding(0, 6, 4, 0)
            };

            LinkLabel signInLink = new LinkLabel
            {
                Text = "Sign In",
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                LinkColor = AppTheme.Primary,
                ActiveLinkColor = AppTheme.PrimaryDark,
                VisitedLinkColor = AppTheme.Primary,
                Margin = new Padding(0, 5, 0, 0)
            };
            signInLink.LinkClicked += (s, e) => Close();

            linkFlow.Controls.Add(alreadyLabel);
            linkFlow.Controls.Add(signInLink);
            linkPanel.Controls.Add(linkFlow);

            linkPanel.Resize += (s, e) =>
            {
                linkFlow.Location = new Point(
                    (linkPanel.ClientSize.Width - linkFlow.Width) / 2, 6);
            };

            content.Controls.Add(linkPanel, 0, 8);

            outer.Controls.Add(card);
            AcceptButton = btnSignUp;

            return outer;
        }

        // ── LABEL + INPUT BUILDER ─────────────────────────────────
        private Panel MakeLabeledInput(
            string label,
            string iconChar,
            out TextBox? textBox,
            bool isPassword,
            Padding margin)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground,
                Margin = margin
            };

            TableLayoutPanel inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AppTheme.CardBackground
            };
            inner.Controls.Add(lbl, 0, 0);

            Panel inputBox = MakeInputBox(iconChar, out textBox, isPassword);
            inner.Controls.Add(inputBox, 0, 1);

            container.Controls.Add(inner);
            return container;
        }

        private Panel MakeInputBox(string iconChar, out TextBox? textBox, bool withToggle)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InputBackground,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0)
            };

            int colCount = withToggle ? 3 : 2;
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = colCount,
                RowCount = 1,
                BackColor = AppTheme.InputBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            if (withToggle)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label icon = new Label
            {
                Text = iconChar,
                Font = new Font("Segoe MDL2 Assets", 12),
                ForeColor = AppTheme.Primary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.SurfaceAlt,
                Margin = new Padding(0)
            };

            Panel textPad = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InputBackground,
                Padding = new Padding(8, 10, 6, 4),
                Margin = new Padding(0)
            };

            TextBox t = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = AppTheme.NormalFont,
                BackColor = AppTheme.InputBackground,
                ForeColor = AppTheme.TextPrimary,
                Dock = DockStyle.Fill
            };
            if (withToggle) t.UseSystemPasswordChar = true;
            textPad.Controls.Add(t);
            textBox = t;

            layout.Controls.Add(icon, 0, 0);
            layout.Controls.Add(textPad, 1, 0);

            if (withToggle)
            {
                Button eye = new Button
                {
                    Text = "\uE7B3",
                    Font = new Font("Segoe MDL2 Assets", 12),
                    ForeColor = AppTheme.TextSecondary,
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = AppTheme.SurfaceAlt,
                    Cursor = Cursors.Hand,
                    TabStop = false,
                    UseVisualStyleBackColor = false,
                    Margin = new Padding(0)
                };
                eye.FlatAppearance.BorderSize = 0;
                eye.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryLight;
                eye.FlatAppearance.MouseDownBackColor = AppTheme.PrimaryLight;

                TextBox capturedTb = t;
                Button capturedEye = eye;
                bool localVisible = false;
                eye.Click += (s, e) =>
                {
                    localVisible = !localVisible;
                    capturedTb.UseSystemPasswordChar = !localVisible;
                    capturedEye.Text = localVisible ? "\uED1A" : "\uE7B3";
                    capturedTb.Focus();
                };

                layout.Controls.Add(eye, 2, 0);
            }

            container.Controls.Add(layout);
            return container;
        }

        // ── SIGNUP LOGIC ──────────────────────────────────────────
        private void BtnSignUp_Click(object? sender, EventArgs e)
        {
            string firstName = txtFirstName?.Text.Trim() ?? "";
            string lastName = txtLastName?.Text.Trim() ?? "";
            string username = txtUsername?.Text.Trim() ?? "";
            string password = txtPassword?.Text ?? "";
            string confirm = txtConfirmPassword?.Text ?? "";
            string contact = txtContact?.Text.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show(
                    "Please fill all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show(
                    "Password and Confirm Password do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConfirmPassword!.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            if (firstName.Length > 50 || lastName.Length > 50 ||
                username.Length > 50 || password.Length > 200 ||
                contact.Length > 20)
            {
                MessageBox.Show(
                    "One or more fields exceed the allowed length.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using OracleConnection con = Database.GetConnection();
                con.Open();

                // Check username uniqueness
                using (OracleCommand checkCmd = new OracleCommand(
                    "SELECT COUNT(*) FROM USER_ACCOUNT WHERE UPPER(USER_NAME) = UPPER(:username)",
                    con))
                {
                    checkCmd.BindByName = true;
                    checkCmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;

                    int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existing > 0)
                    {
                        MessageBox.Show(
                            "This username is already taken. Please choose another.",
                            "Username Exists",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        txtUsername!.Focus();
                        txtUsername.SelectAll();
                        return;
                    }
                }

                // Generate User_ID (USR6, USR7, ...)
                string newUserId;
                using (OracleCommand idCmd = new OracleCommand(
                    @"SELECT NVL(MAX(TO_NUMBER(SUBSTR(USER_ID, 4))), 0) + 1
                      FROM USER_ACCOUNT
                      WHERE REGEXP_LIKE(USER_ID, '^USR[0-9]+$')",
                    con))
                {
                    int next = Convert.ToInt32(idCmd.ExecuteScalar());
                    newUserId = "USR" + next.ToString();
                }

                // Insert as Cashier
                using (OracleCommand insertCmd = new OracleCommand(
                    @"INSERT INTO USER_ACCOUNT
                      (USER_ID, USER_NAME, PASSWORD_HASH, CONTACT_NUMBER,
                       ROLE, FIRST_NAME, LAST_NAME)
                      VALUES
                      (:id, :username, :password, :contact,
                       :role, :firstname, :lastname)",
                    con))
                {
                    insertCmd.BindByName = true;

                    insertCmd.Parameters.Add("id", OracleDbType.Varchar2).Value = newUserId;
                    insertCmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                    insertCmd.Parameters.Add("password", OracleDbType.Varchar2).Value = password;
                    insertCmd.Parameters.Add("contact", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(contact) ? DBNull.Value : contact;
                    insertCmd.Parameters.Add("role", OracleDbType.Varchar2).Value = "Cashier";
                    insertCmd.Parameters.Add("firstname", OracleDbType.Varchar2).Value = firstName;
                    insertCmd.Parameters.Add("lastname", OracleDbType.Varchar2).Value = lastName;

                    insertCmd.ExecuteNonQuery();
                }

                RegisteredUsername = username;

                MessageBox.Show(
                    "Account created successfully!\n\n" +
                    "Your account has been created with the Cashier role.\n" +
                    "Please log in to continue.",
                    "Welcome to Cash and Carry",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Unable to create account:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}