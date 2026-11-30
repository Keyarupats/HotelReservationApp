using System.Drawing;
using System.Windows.Forms;

namespace UI.Helpers
{
    public static class ModernUiHelper
    {
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 46;
            dgv.RowTemplate.Height = 44;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                SelectionBackColor = Color.FromArgb(30, 41, 59),
                SelectionForeColor = Color.White
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(10, 0, 10, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 10F),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(10, 0, 10, 0)
            };
        }

        /// <summary>
        /// Draws a crisp solid border around borderless modal dialogs so they stand out over white panels.
        /// </summary>
        public static void ApplyDialogBorder(Form dialog, Color? borderColor = null, int borderWidth = 2)
        {
            if (dialog == null) return;
            Color color = borderColor ?? Color.FromArgb(148, 163, 184);
            dialog.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(
                    e.Graphics,
                    dialog.ClientRectangle,
                    color, borderWidth, ButtonBorderStyle.Solid,
                    color, borderWidth, ButtonBorderStyle.Solid,
                    color, borderWidth, ButtonBorderStyle.Solid,
                    color, borderWidth, ButtonBorderStyle.Solid);
            };
        }
    }
}
