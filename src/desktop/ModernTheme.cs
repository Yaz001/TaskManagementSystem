using System;
using System.Drawing;
using System.Windows.Forms;

namespace TaskManagementSystemApp
{
    internal static class ModernTheme
    {
        private static readonly Color Ink = Color.FromArgb(40, 41, 57);
        private static readonly Color Accent = Color.FromArgb(113, 100, 188);
        private static readonly Color Surface = Color.FromArgb(246, 247, 251);

        internal static void Apply(Form form)
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.BackColor = Surface;
            form.ForeColor = Ink;
            form.Font = new Font("Segoe UI", 9F);
            ApplyControls(form.Controls);
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                control.ForeColor = Ink;
                if (control is Button button)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.BackColor = Accent;
                    button.ForeColor = Color.White;
                    button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    button.MinimumSize = new Size(80, 36);
                    button.Cursor = Cursors.Hand;
                    button.UseVisualStyleBackColor = false;
                }
                else if (control is TextBox text)
                {
                    text.BackColor = Color.White;
                    text.BorderStyle = BorderStyle.FixedSingle;
                    if (text.Name.IndexOf("password", StringComparison.OrdinalIgnoreCase) >= 0)
                        text.UseSystemPasswordChar = true;
                }
                else if (control is DataGridView grid)
                {
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.GridColor = Color.FromArgb(232, 233, 240);
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 232, 247);
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    grid.DefaultCellStyle.BackColor = Color.White;
                    grid.DefaultCellStyle.ForeColor = Ink;
                    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 223, 248);
                    grid.DefaultCellStyle.SelectionForeColor = Ink;
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 249, 253);
                    grid.RowHeadersVisible = false;
                    grid.RowTemplate.Height = 34;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.MultiSelect = false;
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                if (control.HasChildren) ApplyControls(control.Controls);
            }
        }
    }
}
