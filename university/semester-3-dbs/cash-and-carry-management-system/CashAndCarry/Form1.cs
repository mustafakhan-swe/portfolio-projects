using Oracle.ManagedDataAccess.Client;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CashAndCarry
{
    public partial class Form1 : Form
    {
        private TextBox? txtUsername;
        private TextBox? txtPassword;
        private Button? btnLogin;
        private Button? btnExit;
        private Button? btnTogglePassword;
        private Panel? brandPanel;
        private TableLayoutPanel? rootLayout;

        private bool passwordVisible = false;

        public Form1()
        {
            InitializeComponent();
            CreateLoginForm();
        }

        private void CreateLoginForm()
        {
            SuspendLayout();
            Controls.Clear();

            Text = "Cash and Carry - Login";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1200, 760);
            MinimumSize = new Size(900, 680);
            BackColor = AppTheme.Background;
            Font = AppTheme.NormalFont;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            AppTheme.StyleForm(this);

            rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AppTheme.Background,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(rootLayout);

            brandPanel = BuildBrandPanel();
            rootLayout.Controls.Add(brandPanel, 0, 0);

            Panel formPanel = BuildFormPanel();
            rootLayout.Controls.Add(formPanel, 1, 0);

            Resize += (s, e) =>
            {
                if (rootLayout == null || brandPanel == null) return;

                if (Width < 1000)
                {
                    rootLayout.ColumnStyles[0].Width = 0f;
                    rootLayout.ColumnStyles[1].Width = 100f;
                    brandPanel.Visible = false;
                }
                else
                {
                    rootLayout.ColumnStyles[0].Width = 46f;
                    rootLayout.ColumnStyles[1].Width = 54f;
                    brandPanel.Visible = true;
                }
            };

            Load += (s, e) => txtUsername?.Focus();

            ResumeLayout();
        }

        // ── LEFT: BRAND PANEL ─────────────────────────────────────────
        private Panel BuildBrandPanel()
        {
            Panel brand = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.PrimaryDark,
                Padding = new Padding(0)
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
                BackColor = AppTheme.PrimaryDark,
                AutoSize = false,
                AutoEllipsis = false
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
                Text = "CASH AND CARRY MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = AppTheme.SidebarText,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = AppTheme.PrimaryDark,
                AutoEllipsis = true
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

        // ── RIGHT: LOGIN CARD ─────────────────────────────────────────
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
                Size = new Size(460, 680)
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
                Padding = new Padding(44, 44, 44, 28)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            card.Controls.Add(content);

            Label title = new Label
            {
                Text = "Welcome Back",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = AppTheme.CardBackground
            };
            content.Controls.Add(title, 0, 0);

            Label subtitle = new Label
            {
                Text = "Sign in to continue to your dashboard",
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

            Label lblUsername = new Label
            {
                Text = "USERNAME",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.BottomLeft,
                BackColor = AppTheme.CardBackground
            };
            content.Controls.Add(lblUsername, 0, 3);

            Panel userInput = MakeInputRow("\uE77B", out txtUsername, out _, false);
            content.Controls.Add(userInput, 0, 4);

            content.Controls.Add(
                new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.CardBackground },
                0, 5);

            Label lblPassword = new Label
            {
                Text = "PASSWORD",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AppTheme.TextSecondary,
                TextAlign = ContentAlignment.BottomLeft,
                BackColor = AppTheme.CardBackground
            };
            content.Controls.Add(lblPassword, 0, 6);

            Panel pwdInput = MakeInputRow("\uE72E", out txtPassword, out btnTogglePassword, true);
            content.Controls.Add(pwdInput, 0, 7);

            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = AppTheme.CardBackground,
                Margin = new Padding(0),
                Padding = new Padding(0, 16, 0, 0)
            };
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
            buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            buttons.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            btnLogin = new Button
            {
                Text = "SIGN IN",
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(0)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryHover;
            btnLogin.FlatAppearance.MouseDownBackColor = AppTheme.PrimaryDark;
            btnLogin.Click += BtnLogin_Click;

            Panel exitRow = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground
            };

            btnExit = new Button
            {
                Text = "EXIT",
                Size = new Size(140, 36),
                BackColor = AppTheme.CardBackground,
                ForeColor = AppTheme.TextSecondary,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnExit.FlatAppearance.BorderSize = 1;
            btnExit.FlatAppearance.BorderColor = AppTheme.Border;
            btnExit.FlatAppearance.MouseOverBackColor = AppTheme.SurfaceAlt;
            btnExit.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to exit?",
                    "Exit Application", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Close();
                }
            };

            exitRow.Controls.Add(btnExit);
            exitRow.Resize += (s, e) =>
            {
                if (btnExit != null)
                {
                    btnExit.Location = new Point(
                        (exitRow.ClientSize.Width - btnExit.Width) / 2,
                        (exitRow.ClientSize.Height - btnExit.Height) / 2);
                }
            };

            Panel signupRow = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.CardBackground
            };

            FlowLayoutPanel signupFlow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                BackColor = AppTheme.CardBackground,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            Label dontHave = new Label
            {
                Text = "Don't have an account?",
                AutoSize = true,
                Font = AppTheme.SmallFont,
                ForeColor = AppTheme.TextSecondary,
                Margin = new Padding(0, 6, 4, 0)
            };

            LinkLabel signUpLink = new LinkLabel
            {
                Text = "Sign Up",
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                LinkColor = AppTheme.Primary,
                ActiveLinkColor = AppTheme.PrimaryDark,
                VisitedLinkColor = AppTheme.Primary,
                Margin = new Padding(0, 5, 0, 0)
            };
            signUpLink.LinkClicked += (s, e) =>
            {
                this.Hide();

                using var signup = new SignupForm();
                signup.ShowDialog();

                this.Show();
                this.Activate();

                if (!string.IsNullOrEmpty(signup.RegisteredUsername))
                {
                    txtUsername!.Text = signup.RegisteredUsername;
                    txtPassword!.Clear();
                    txtPassword.Focus();
                }
                else
                {
                    txtUsername?.Focus();
                }
            };

            signupFlow.Controls.Add(dontHave);
            signupFlow.Controls.Add(signUpLink);
            signupRow.Controls.Add(signupFlow);
            signupRow.Resize += (s, e) =>
            {
                signupFlow.Location = new Point(
                    (signupRow.ClientSize.Width - signupFlow.Width) / 2, 4);
            };

            buttons.Controls.Add(btnLogin, 0, 0);
            buttons.Controls.Add(exitRow, 0, 2);
            buttons.Controls.Add(signupRow, 0, 3);

            content.Controls.Add(buttons, 0, 8);

            outer.Controls.Add(card);

            AcceptButton = btnLogin;

            return outer;
        }

        // ── INPUT ROW ─────────────────────────────────────────────────
        private Panel MakeInputRow(
            string iconChar,
            out TextBox? textBox,
            out Button? toggleButton,
            bool withToggle)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.InputBackground,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0),
                Padding = new Padding(0)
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
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            if (withToggle)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label icon = new Label
            {
                Text = iconChar,
                Font = new Font("Segoe MDL2 Assets", 14),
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
                Padding = new Padding(10, 12, 8, 6),
                Margin = new Padding(0)
            };

            TextBox tb = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                BackColor = AppTheme.InputBackground,
                ForeColor = AppTheme.TextPrimary,
                Dock = DockStyle.Fill
            };
            if (withToggle) tb.UseSystemPasswordChar = true;
            textPad.Controls.Add(tb);
            textBox = tb;

            layout.Controls.Add(icon, 0, 0);
            layout.Controls.Add(textPad, 1, 0);

            toggleButton = null;

            if (withToggle)
            {
                Button eye = new Button
                {
                    Text = "\uE7B3",
                    Font = new Font("Segoe MDL2 Assets", 14),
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

                TextBox capturedTb = tb;
                Button capturedEye = eye;
                eye.Click += (s, e) =>
                {
                    passwordVisible = !passwordVisible;
                    capturedTb.UseSystemPasswordChar = !passwordVisible;
                    capturedEye.Text = passwordVisible ? "\uED1A" : "\uE7B3";
                    capturedTb.Focus();
                };

                layout.Controls.Add(eye, 2, 0);
                toggleButton = eye;
            }

            container.Controls.Add(layout);
            return container;
        }

        // ── LOGIN LOGIC ───────────────────────────────────────────────
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername?.Text.Trim() ?? "";
            string password = txtPassword?.Text ?? "";

            if (username == "" || password == "")
            {
                MessageBox.Show(
                    "Please enter both username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OracleConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT User_ID, User_Name, Role
                        FROM USER_ACCOUNT
                        WHERE UPPER(User_Name) = UPPER(:username)
                        AND Password_Hash = :password";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;
                        cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = password;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string userName = reader["User_Name"].ToString() ?? "";
                                string role = reader["Role"].ToString() ?? "";

                                if (!role.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
                                    !role.Equals("Cashier", StringComparison.OrdinalIgnoreCase))
                                {
                                    MessageBox.Show("Invalid user role.");
                                    return;
                                }

                                DashboardForm dashboard = new DashboardForm(userName, role);
                                dashboard.Show();
                                this.Hide();

                                dashboard.FormClosed += (s, args) =>
                                {
                                    if (dashboard.LogoutRequested)
                                    {
                                        txtUsername?.Clear();
                                        txtPassword?.Clear();
                                        passwordVisible = false;
                                        if (txtPassword != null) txtPassword.UseSystemPasswordChar = true;
                                        if (btnTogglePassword != null) btnTogglePassword.Text = "\uE7B3";

                                        this.Show();
                                        this.Activate();
                                        txtUsername?.Focus();
                                    }
                                    else
                                    {
                                        this.Close();
                                    }
                                };
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Invalid username or password.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                                txtPassword!.Clear();
                                txtPassword.Focus();
                            }
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }
    }
}