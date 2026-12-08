using System.ComponentModel;

namespace QuanLyThuVien.GUI.ThanhPhan;

/// <summary>Các kiểu nút theo bản thiết kế.</summary>
public enum KieuNut
{
    /// <summary>Nền xanh, chữ trắng (Thêm, Tìm, Lập phiếu...).</summary>
    Chinh,
    /// <summary>Nền trắng, chữ xanh (Sửa, Làm mới...).</summary>
    Phu,
    /// <summary>Nền trắng, viền và chữ đỏ (Xóa).</summary>
    Xoa
}

/// <summary>
/// Nút bấm có sẵn màu theo bản thiết kế. Kéo từ Toolbox ra rồi đổi thuộc tính <see cref="Kieu"/>.
/// </summary>
public class NutBam : Button
{
    private KieuNut _kieu = KieuNut.Chinh;

    public NutBam()
    {
        FlatStyle = FlatStyle.Flat;
        Cursor = Cursors.Hand;
        Size = new Size(90, 34);
        Font = new Font("Segoe UI", 10.25F, FontStyle.Regular);
        UseVisualStyleBackColor = false;
        ApDungKieu();
    }

    [Category("Giao diện"), Description("Kiểu nút: Chinh, Phu hoặc Xoa."), DefaultValue(KieuNut.Chinh)]
    public KieuNut Kieu
    {
        get => _kieu;
        set { _kieu = value; ApDungKieu(); }
    }

    private void ApDungKieu()
    {
        switch (_kieu)
        {
            case KieuNut.Chinh:
                BackColor = Mau.Chinh;
                ForeColor = Color.White;
                FlatAppearance.BorderColor = Mau.Chinh;
                FlatAppearance.MouseOverBackColor = Mau.ChuPhu;
                break;
            case KieuNut.Phu:
                BackColor = Color.White;
                ForeColor = Mau.ChuPhu;
                FlatAppearance.BorderColor = Mau.Chinh;
                FlatAppearance.MouseOverBackColor = Mau.NenHoverPhu;
                break;
            case KieuNut.Xoa:
                BackColor = Color.White;
                ForeColor = Mau.ChuXoa;
                FlatAppearance.BorderColor = Mau.VienXoa;
                FlatAppearance.MouseOverBackColor = Mau.NenHoverXoa;
                break;
        }
    }
}
