using System.Drawing;
using System.Windows.Forms;

namespace KatalogKampanyaMotoru.Formlar
{
    public static class TasarimYardimcisi
    {
        public static void TabloStilUygula(DataGridView tablo)
        {
            if (tablo == null)
            {
                return;
            }
            tablo.BackgroundColor = Color.White;
            tablo.BorderStyle = BorderStyle.None;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = Color.FromArgb(226, 232, 240);
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            tablo.ColumnHeadersHeight = 36;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            tablo.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            tablo.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            tablo.RowTemplate.Height = 32;
            tablo.RowHeadersVisible = false;
            tablo.AllowUserToAddRows = false;
            tablo.AllowUserToDeleteRows = false;
            tablo.AllowUserToResizeRows = false;
            tablo.ReadOnly = true;
            tablo.MultiSelect = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static void ButonStilUygula(Button buton, Color arkaPlanRengi)
        {
            if (buton == null)
            {
                return;
            }
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.BackColor = arkaPlanRengi;
            buton.ForeColor = Color.White;
            buton.Cursor = Cursors.Hand;
        }
    }
}
