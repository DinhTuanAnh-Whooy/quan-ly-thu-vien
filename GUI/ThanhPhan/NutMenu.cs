using System.ComponentModel;

namespace QuanLyThuVien.GUI.ThanhPhan;

/// <summary>
/// Nút trên thanh menu bên trái. <see cref="DangChon"/> = true thì nút được tô sáng.
/// </summary>
public class NutMenu : Button
{
    private bool _dangChon;

    public NutMenu()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(18, 0, 0, 0);
        Size = new Size(196, 42);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        ApDungTrangThai();
    }

    [Category("Giao diện"), Description("Nút đang được chọn (tô sáng)."), DefaultValue(false)]
    public bool DangChon
    {
        get => _dangChon;
        set { _dangChon = value; ApDungTrangThai(); }
    }

    private void ApDungTrangThai()
    {
        BackColor = _dangChon ? Mau.Nen : Mau.Sidebar;
        ForeColor = _dangChon ? Mau.Sidebar : Mau.ChuMenu;
        FlatAppearance.MouseOverBackColor = _dangChon ? Mau.Nen : Mau.MenuHover;
        FlatAppearance.MouseDownBackColor = _dangChon ? Mau.Nen : Mau.MenuHover;
        Font = new Font("Segoe UI", 10.5F, _dangChon ? FontStyle.Bold : FontStyle.Regular);
    }
}
