using System.ComponentModel;

namespace QuanLyThuVien.GUI.ThanhPhan;

public enum KieuNut
{
    Chinh,
    Phu,
    Xoa
}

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
