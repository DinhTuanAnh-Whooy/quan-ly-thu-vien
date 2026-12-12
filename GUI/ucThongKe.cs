using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.DAL;

namespace QuanLyThuVien.GUI;

/// <summary>
/// Màn hình thống kê. pnlBieuDo để trống cho phần vẽ biểu đồ sau.
/// </summary>
public partial class ucThongKe : UserControl
{
    private class ThongKeDong
    {
        public int Hang { get; set; }
        public string Ten { get; set; } = "";
        public string GiaTri { get; set; } = "";
    }


    private readonly string[] loaiThongKe =
    {
        "Sách mượn nhiều nhất",
        "Số lượng sách theo thể loại",
        "Độc giả mượn nhiều nhất",
        "Tổng số độc giả",
        "Tình hình mượn - trả",
        "Phiếu mượn quá hạn",
        "Lượt mượn theo tháng",
        "Phí phạt theo độc giả"
    };
    public ucThongKe()
    {
        InitializeComponent();

        cboLoaiThongKe.Items.Clear();
        cboLoaiThongKe.Items.AddRange(loaiThongKe);
        cboLoaiThongKe.SelectedIndex = 0;

        btnThongKe.Click += btnThongKe_Click;
        btnThangNay.Click += btnThangNay_Click;
        btnQuyNay.Click += btnQuyNay_Click;


        dtpTuNgay.Value = new DateTime(
            DateTime.Today.Year,
            DateTime.Today.Month,
            1);

        dtpDenNgay.Value = DateTime.Today;
    }
    private (DateTime TuNgay, DateTime DenNgay) LayKhoangNgay()
    {
        DateTime tuNgay = dtpTuNgay.Value.Date;
        DateTime denNgay = dtpDenNgay.Value.Date;

        if (tuNgay > denNgay)
            throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc!");

        return (tuNgay, denNgay.AddDays(1));
    }

    public void showData()
    {
        ThucHienThongKe();

    }
    private void ThucHienThongKe()
    {
        try
        {
            if (cboLoaiThongKe.SelectedIndex < 0)
                return;

            var khoangNgay = LayKhoangNgay();

            using var db = DBConnect.CreateContext();

            switch (cboLoaiThongKe.SelectedIndex)
            {
                case 0:
                    ThongKeSachMuonNhieuNhat(db, khoangNgay);
                    break;

                case 1:
                    ThongKeSachTheoTheLoai(db);
                    break;

                case 2:
                    ThongKeDocGiaMuonNhieuNhat(db, khoangNgay);
                    break;

                case 3:
                    ThongKeTongDocGia(db);
                    break;

                case 4:
                    ThongKeMuonTra(db, khoangNgay);
                    break;

                case 5:
                    ThongKeQuaHan(db, khoangNgay);
                    break;

                case 6:
                    ThongKeTheoThang(db, khoangNgay);
                    break;

                case 7:
                    ThongKeTienPhat(db, khoangNgay);
                    break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể thực hiện thống kê:\n" + ex.Message,
                "Lỗi thống kê",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ucThongKe_Load(object sender, EventArgs e)
    {
        if (!DesignMode)
            ThucHienThongKe();
    }

    private void btnThongKe_Click(object sender, EventArgs e)
    {
        ThucHienThongKe();
    }

    private void btnThangNay_Click(object sender, EventArgs e)
    {
        DateTime homNay = DateTime.Today;

        dtpTuNgay.Value = new DateTime(
            homNay.Year,
            homNay.Month,
            1);

        dtpDenNgay.Value = homNay;

        ThucHienThongKe();

    }

    private void btnQuyNay_Click(object sender, EventArgs e)
    {
        DateTime homNay = DateTime.Today;

        int thangBatDau = ((homNay.Month - 1) / 3) * 3 + 1;

        dtpTuNgay.Value = new DateTime(
            homNay.Year,
            thangBatDau,
            1);

        dtpDenNgay.Value = homNay;

        ThucHienThongKe();

    }
    // 1. SÁCH ĐƯỢC MƯỢN NHIỀU NHẤT
    private void ThongKeSachMuonNhieuNhat(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var data = db.BorrowDetails
            .Where(d =>
                d.BorrowRecord != null &&
                d.BorrowRecord.BorrowDate >= ngay.TuNgay &&
                d.BorrowRecord.BorrowDate < ngay.DenNgay)
            .GroupBy(d => d.Book != null
                ? d.Book.Title
                : "(Không rõ)")
            .Select(g => new
            {
                Ten = g.Key,
                GiaTri = g.Sum(d => d.Quantity)
            })
            .OrderByDescending(x => x.GiaTri)
            .Take(10)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("N0")
        }).ToList();

        SetData(
            rows,
            "Tên sách",
            "Lượt mượn",
            $"Tổng {data.Sum(x => x.GiaTri):N0} lượt mượn");
    }

    // 2. SỐ LƯỢNG SÁCH THEO THỂ LOẠI
    private void ThongKeSachTheoTheLoai(
        QuanLyThuVien.DAL.ThuVienDbContext db)
    {
        var data = (
            from b in db.Books
            join c in db.Categories
                on b.CategoryID equals c.CategoryID
            group b by c.CategoryName into g
            select new
            {
                Ten = g.Key,
                GiaTri = g.Sum(b => b.Quantity)
            })
            .OrderByDescending(x => x.GiaTri)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("N0")
        }).ToList();

        SetData(
            rows,
            "Thể loại",
            "Số bản sách",
            $"Tổng {data.Sum(x => x.GiaTri):N0} bản sách");
    }

    // 3. ĐỘC GIẢ MƯỢN NHIỀU NHẤT
    private void ThongKeDocGiaMuonNhieuNhat(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var data = db.BorrowRecords
            .Where(r =>
                r.BorrowDate >= ngay.TuNgay &&
                r.BorrowDate < ngay.DenNgay &&
                r.Status != "Đã hủy")
            .GroupBy(r => r.Reader != null
                ? r.Reader.FullName
                : "(Không rõ)")
            .Select(g => new
            {
                Ten = g.Key,
                GiaTri = g.Count()
            })
            .OrderByDescending(x => x.GiaTri)
            .Take(10)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("N0")
        }).ToList();

        SetData(
            rows,
            "Độc giả",
            "Số phiếu",
            $"Tổng {data.Sum(x => x.GiaTri):N0} phiếu mượn");
    }

    // 4. TỔNG SỐ ĐỘC GIẢ
    private void ThongKeTongDocGia(
        QuanLyThuVien.DAL.ThuVienDbContext db)
    {
        int tong = db.Readers.Count();

        int dangHoatDong = db.Readers
            .Count(r => r.ReaderStatus == "Đang hoạt động");

        int ngungHoatDong = tong - dangHoatDong;

        var rows = new List<ThongKeDong>
        {
            new()
            {
                Hang = 1,
                Ten = "Tổng số độc giả",
                GiaTri = tong.ToString("N0")
            },
            new()
            {
                Hang = 2,
                Ten = "Độc giả đang hoạt động",
                GiaTri = dangHoatDong.ToString("N0")
            },
            new()
            {
                Hang = 3,
                Ten = "Độc giả ngừng hoạt động",
                GiaTri = ngungHoatDong.ToString("N0")
            }
        };

        SetData(
            rows,
            "Loại độc giả",
            "Số lượng",
            $"Tổng {tong:N0} độc giả");
    }

    // 5. TÌNH HÌNH MƯỢN - TRẢ
    private void ThongKeMuonTra(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var phieu = db.BorrowRecords
            .Include(r => r.BorrowDetails)
            .Where(r =>
                r.BorrowDate >= ngay.TuNgay &&
                r.BorrowDate < ngay.DenNgay &&
                r.Status != "Đã hủy")
            .ToList();

        int tongPhieu = phieu.Count;

        int dangMuon = 0;
        int daTra = 0;
        int quaHan = 0;
        int tongChuaTra = 0;

        foreach (var p in phieu)
        {
            int tong = p.BorrowDetails.Sum(d => d.Quantity);

            int conLai = p.BorrowDetails.Sum(d =>
                Math.Max(0, d.Quantity - d.ReturnedQuantity));

            tongChuaTra += conLai;

            if (tong > 0 && conLai == 0)
            {
                daTra++;
            }
            else if (conLai > 0 && p.DueDate.Date < DateTime.Today)
            {
                quaHan++;
            }
            else if (conLai > 0)
            {
                dangMuon++;
            }
        }

        var rows = new List<ThongKeDong>
        {
            new() { Hang = 1, Ten = "Tổng phiếu mượn", GiaTri = tongPhieu.ToString("N0") },
            new() { Hang = 2, Ten = "Phiếu đang mượn", GiaTri = dangMuon.ToString("N0") },
            new() { Hang = 3, Ten = "Phiếu đã trả", GiaTri = daTra.ToString("N0") },
            new() { Hang = 4, Ten = "Phiếu quá hạn", GiaTri = quaHan.ToString("N0") },
            new() { Hang = 5, Ten = "Số quyển chưa trả", GiaTri = tongChuaTra.ToString("N0") }
        };

        SetData(
            rows,
            "Tình trạng",
            "Số lượng",
            $"Tổng {tongPhieu:N0} phiếu · Còn {tongChuaTra:N0} quyển chưa trả");
    }

    // 6. PHIẾU MƯỢN QUÁ HẠN
    private void ThongKeQuaHan(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var data = db.BorrowRecords
            .Include(r => r.Reader)
            .Include(r => r.BorrowDetails)
            .Where(r =>
                r.BorrowDate >= ngay.TuNgay &&
                r.BorrowDate < ngay.DenNgay &&
                r.DueDate < DateTime.Today &&
                r.Status != "Đã hủy")
            .ToList()
            .Where(r => r.BorrowDetails.Any(d =>
                d.Quantity > d.ReturnedQuantity))
            .Select(r => new
            {
                Ten = r.BorrowCode + " - " +
                    (r.Reader != null ? r.Reader.FullName : "Không rõ"),
                GiaTri = r.BorrowDetails.Sum(d =>
                    Math.Max(0, d.Quantity - d.ReturnedQuantity)),
                NgayHen = r.DueDate
            })
            .OrderBy(x => x.NgayHen)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("N0")
        }).ToList();

        SetData(
            rows,
            "Phiếu mượn - Độc giả",
            "Số quyển còn",
            $"Có {data.Count:N0} phiếu quá hạn");
    }

    // 7. LƯỢT MƯỢN THEO THÁNG
    private void ThongKeTheoThang(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var phieu = db.BorrowRecords
            .Where(r =>
                r.BorrowDate >= ngay.TuNgay &&
                r.BorrowDate < ngay.DenNgay &&
                r.Status != "Đã hủy")
            .Select(r => r.BorrowDate)
            .ToList();

        var data = phieu
            .GroupBy(d => new { d.Year, d.Month })
            .Select(g => new
            {
                Ten = $"{g.Key.Month:D2}/{g.Key.Year}",
                GiaTri = g.Count(),
                Nam = g.Key.Year,
                Thang = g.Key.Month
            })
            .OrderBy(x => x.Nam)
            .ThenBy(x => x.Thang)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("N0")
        }).ToList();

        SetData(
            rows,
            "Tháng",
            "Lượt mượn",
            $"Tổng {data.Sum(x => x.GiaTri):N0} lượt mượn");
    }

    // 8. PHÍ PHẠT THEO ĐỘC GIẢ
    private void ThongKeTienPhat(
        QuanLyThuVien.DAL.ThuVienDbContext db,
        (DateTime TuNgay, DateTime DenNgay) ngay)
    {
        var data = (
            from f in db.Fines
            join d in db.BorrowDetails
                on f.BorrowDetailID equals d.BorrowDetailID
            join r in db.BorrowRecords
                on d.BorrowID equals r.BorrowID
            join rd in db.Readers
                on r.ReaderID equals rd.ReaderID
            where f.FineDate >= ngay.TuNgay
                && f.FineDate < ngay.DenNgay
                && f.IsPaid
            group f by new
            {
                rd.ReaderID,
                rd.FullName
            } into g
            select new
            {
                Ten = g.Key.FullName,
                GiaTri = g.Sum(f => f.Amount)
            })
            .OrderByDescending(x => x.GiaTri)
            .ToList();

        var rows = data.Select((x, i) => new ThongKeDong
        {
            Hang = i + 1,
            Ten = x.Ten,
            GiaTri = x.GiaTri.ToString("#,##0") + " đ"
        }).ToList();

        SetData(
            rows,
            "Độc giả",
            "Tiền phạt",
            $"Tổng phí phạt đã thu: {data.Sum(x => x.GiaTri):#,##0} đ");
    }

    // HIỂN THỊ DỮ LIỆU LÊN BẢNG
    private void SetData(
    List<ThongKeDong> rows,
    string tenCot,
    string giaTriCot,
    string trangThai)
    {
        dgvThongKe.AutoGenerateColumns = false;

        colHang.HeaderText = "Hạng";
        colTen.HeaderText = tenCot;
        colGiaTri.HeaderText = giaTriCot;

        dgvThongKe.DataSource = null;
        dgvThongKe.DataSource = rows;

        lblTrangThai.Text = trangThai;
    }
}
