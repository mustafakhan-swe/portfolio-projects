using System;
using System.Drawing;
using System.Windows.Forms;

namespace CashAndCarry
{
    public static class AppTheme
    {
        // PROFESSIONAL GREEN THEME
        public static readonly Color Primary = Color.FromArgb(22, 101, 52);
        public static readonly Color PrimaryDark = Color.FromArgb(16, 55, 39);
        public static readonly Color PrimaryHover = Color.FromArgb(35, 125, 75);
        public static readonly Color PrimaryLight = Color.FromArgb(225, 242, 231);

        public static readonly Color Sidebar = Color.FromArgb(19, 48, 38);
        public static readonly Color SidebarHover = Color.FromArgb(35, 75, 59);

        public static readonly Color Background = Color.FromArgb(245, 248, 246);
        public static readonly Color Surface = Color.White;
        public static readonly Color SurfaceAlt = Color.FromArgb(239, 245, 241);
        public static readonly Color Border = Color.FromArgb(222, 230, 224);

        public static readonly Color CardBackground = Color.White;
        public static readonly Color HeaderBackground = Color.White;
        public static readonly Color InputBackground = Color.White;
        public static readonly Color SidebarText = Color.FromArgb(235, 245, 239);
        public static readonly Color Accent = Color.FromArgb(46, 125, 80);
        public static readonly Color CardShadow = Color.FromArgb(225, 232, 227);
        public static readonly Color Divider = Color.FromArgb(232, 237, 233);

        public static readonly Color TextPrimary = Color.FromArgb(35, 45, 39);
        public static readonly Color TextSecondary = Color.FromArgb(108, 119, 111);

        public static readonly Color Danger = Color.FromArgb(190, 55, 55);
        public static readonly Color DangerHover = Color.FromArgb(160, 40, 40);
        public static readonly Color Warning = Color.FromArgb(220, 150, 35);
        public static readonly Color Success = Color.FromArgb(30, 135, 75);
        public static readonly Color Neutral = Color.FromArgb(112, 123, 116);

        // FONTS
        public static readonly Font HeadingFont =
            new Font("Segoe UI", 20, FontStyle.Bold);

        public static readonly Font SubHeadingFont =
            new Font("Segoe UI", 12, FontStyle.Bold);

        public static readonly Font NormalFont =
            new Font("Segoe UI", 10, FontStyle.Regular);

        public static readonly Font SmallFont =
            new Font("Segoe UI", 9, FontStyle.Regular);

        public static readonly Font ButtonFont =
            new Font("Segoe UI", 9, FontStyle.Bold);

        public static readonly Font DashboardTitleFont =
            new Font("Segoe UI", 24, FontStyle.Bold);

        public static readonly Font WelcomeFont =
            new Font("Segoe UI", 22, FontStyle.Bold);

        public static readonly Font CardTitleFont =
            new Font("Segoe UI", 10, FontStyle.Bold);

        public static readonly Font CardValueFont =
            new Font("Segoe UI", 25, FontStyle.Bold);

        public static readonly Font SidebarFont =
            new Font("Segoe UI", 10, FontStyle.Regular);

        public static readonly Font SectionFont =
            new Font("Segoe UI", 13, FontStyle.Bold);

        // APPLY THEME TO COMPLETE FORM
        public static void Apply(Control parent)
        {
            if (parent is Form)
            {
                parent.BackColor = Background;
                parent.ForeColor = TextPrimary;
                parent.Font = NormalFont;
            }

            foreach (Control control in parent.Controls)
            {
                if (Convert.ToString(control.Tag) != "KeepStyle")
                {
                    ApplyControlStyle(control);
                }

                if (control.HasChildren)
                {
                    Apply(control);
                }
            }
        }

        // CONTROL STYLING
        private static void ApplyControlStyle(Control control)
        {
            if (control is DataGridView grid)
            {
                StyleGrid(grid);
            }
            else if (control is Button button)
            {
                StyleButton(button);
            }
            else if (control is TextBox textBox)
            {
                StyleTextBox(textBox);
            }
            else if (control is ComboBox comboBox)
            {
                StyleComboBox(comboBox);
            }
            else if (control is DateTimePicker picker)
            {
                StyleDatePicker(picker);
            }
            else if (control is TabControl tabs)
            {
                tabs.Font = NormalFont;
                tabs.BackColor = Surface;
            }
            else if (control is TabPage page)
            {
                page.BackColor = Background;
                page.ForeColor = TextPrimary;
                page.Font = NormalFont;
            }
            else if (control is GroupBox group)
            {
                group.ForeColor = Primary;
                group.Font = SubHeadingFont;
                group.BackColor = Background;
            }
            else if (control is Label label)
            {
                label.ForeColor = TextPrimary;
                label.Font = NormalFont;
                label.BackColor = Color.Transparent;
            }
            else if (control is CheckBox check)
            {
                check.ForeColor = TextPrimary;
                check.Font = NormalFont;
                check.BackColor = Color.Transparent;
            }
            else if (control is RadioButton radio)
            {
                radio.ForeColor = TextPrimary;
                radio.Font = NormalFont;
                radio.BackColor = Color.Transparent;
            }
            else if (control is Panel panel)
            {
                if (Convert.ToString(panel.Tag) != "KeepStyle")
                    panel.BackColor = Background;
            }
            else if (control is TableLayoutPanel table)
            {
                table.BackColor = Background;
            }
            else if (control is FlowLayoutPanel flow)
            {
                flow.BackColor = Background;
            }
        }

        // BUTTON STYLE
        public static void StyleButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.BackColor = Primary;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;

            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(10, 6, 10, 6);
            button.Height = Math.Max(button.Height, 38);
            button.Font = ButtonFont;
            button.UseVisualStyleBackColor = false;

            button.FlatAppearance.MouseOverBackColor = PrimaryHover;
            button.FlatAppearance.MouseDownBackColor = PrimaryDark;

            string caption = button.Text.Trim().ToLowerInvariant();

            if (caption.Contains("delete") ||
                caption.Contains("remove"))
            {
                button.BackColor = Danger;
                button.FlatAppearance.MouseOverBackColor = DangerHover;
            }
            else if (caption.Contains("clear") ||
                     caption.Contains("cancel"))
            {
                button.BackColor = Neutral;
                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(90, 101, 94);
            }
            else if (caption.Contains("save") ||
                     caption.Contains("add"))
            {
                button.BackColor = Primary;
                button.FlatAppearance.MouseOverBackColor = PrimaryHover;
            }
        }

        // TEXTBOX STYLE
        public static void StyleTextBox(TextBox textBox)
        {
            textBox.Font = NormalFont;
            textBox.ForeColor = TextPrimary;
            textBox.BackColor = InputBackground;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Margin = new Padding(4, 5, 4, 5);
        }

        // COMBOBOX STYLE
        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.Font = NormalFont;
            comboBox.ForeColor = TextPrimary;
            comboBox.BackColor = InputBackground;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.IntegralHeight = false;
            comboBox.Height = 34;
        }

        // DATE PICKER STYLE
        public static void StyleDatePicker(DateTimePicker picker)
        {
            picker.Font = NormalFont;
            picker.ForeColor = TextPrimary;
            picker.CalendarForeColor = TextPrimary;
            picker.CalendarMonthBackground = Surface;
            picker.CalendarTitleBackColor = Primary;
            picker.CalendarTitleForeColor = Color.White;
        }

        // DATAGRIDVIEW STYLE
        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = ButtonFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            grid.ColumnHeadersHeight = 44;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = NormalFont;
            grid.DefaultCellStyle.SelectionBackColor = PrimaryLight;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;

            grid.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;

            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 38;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;

            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
        }

        // HEADING STYLE
        public static void StyleHeading(Label label)
        {
            label.Font = HeadingFont;
            label.ForeColor = PrimaryDark;
        }

        // SUBHEADING STYLE
        public static void StyleSubHeading(Label label)
        {
            label.Font = SubHeadingFont;
            label.ForeColor = Primary;
        }

        // CARD STYLE
        public static void StyleCard(Panel panel)
        {
            panel.BackColor = CardBackground;
            panel.Padding = new Padding(18);
            panel.BorderStyle = BorderStyle.None;
        }

        // INPUT PANEL STYLE
        public static void StyleInputPanel(Panel panel)
        {
            panel.BackColor = Surface;
            panel.Padding = new Padding(12);
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        // FORM STYLE
        public static void StyleForm(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = TextPrimary;
            form.Font = NormalFont;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        // LABEL STYLE
        public static void StyleLabel(Label label)
        {
            label.Font = NormalFont;
            label.ForeColor = TextPrimary;
            label.BackColor = Color.Transparent;
        }

        public static void StyleDashboardTitle(Label label)
        {
            label.Font = DashboardTitleFont;
            label.ForeColor = TextPrimary;
            label.AutoEllipsis = true;
        }

        public static void StyleWelcome(Label label)
        {
            label.Font = WelcomeFont;
            label.ForeColor = Primary;
            label.AutoEllipsis = true;
        }

        public static void StyleCardTitle(Label label)
        {
            label.Font = CardTitleFont;
            label.ForeColor = Primary;
            label.AutoEllipsis = true;
        }
    }
}