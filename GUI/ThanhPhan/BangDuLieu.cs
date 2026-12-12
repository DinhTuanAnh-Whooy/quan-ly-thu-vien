namespace QuanLyThuVien.GUI.ThanhPhan;

public class BangDuLieu : DataGridView
{
    public BangDuLieu()
    {
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        ReadOnly = true;
        MultiSelect = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        RowHeadersVisible = false;
        BackgroundColor = Color.White;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        GridColor = Mau.DuongKe;
        EnableHeadersVisualStyles = false;

        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 40;
        ColumnHeadersDefaultCellStyle.BackColor = Mau.Sidebar;
        ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = Mau.Sidebar;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.25F, FontStyle.Bold);
        ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

        DefaultCellStyle.Font = new Font("Segoe UI", 10.25F);
        DefaultCellStyle.ForeColor = Mau.Chu;
        DefaultCellStyle.SelectionBackColor = Mau.DongChon;
        DefaultCellStyle.SelectionForeColor = Mau.Chu;
        DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        RowTemplate.Height = 36;
    }
}
