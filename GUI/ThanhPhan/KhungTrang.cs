namespace QuanLyThuVien.GUI.ThanhPhan;

/// <summary>
/// Panel nền trắng có viền xám nhạt, dùng làm khung nhập liệu.
/// </summary>
public class KhungTrang : Panel
{
    public KhungTrang()
    {
        BackColor = Color.White;
        Padding = new Padding(14);
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var vien = new Pen(Mau.VienKhung);
        e.Graphics.DrawRectangle(vien, 0, 0, Width - 1, Height - 1);
    }
}
