# Giải thích chi tiết: `GUI/ucThongKe.cs` (Thống kê & Báo cáo)

> **Nhiệm vụ của file này:** Tổng hợp số liệu của thư viện bằng các câu truy vấn LINQ (`Where`, `Join`, `GroupBy`, `Sum`, `Count`, `OrderByDescending`, `Take`) và hiển thị đồng nhất lên 1 bảng `dgvThongKe` gồm 3 cột (`Hạng`, `Tên / Hạng mục`, `Giá trị`) cùng dòng tổng kết ở cuối màn hình.

---

## 1. Cấu trúc dữ liệu & Giao diện

```csharp
private class ThongKeDong
{
    public int Hang { get; set; }
    public string Ten { get; set; } = "";
    public string GiaTri { get; set; } = "";
}
```
- **Ý tưởng thiết kế thông minh:** Thay vì tạo 8 cái bảng khác nhau cho 8 loại thống kê, tất cả đều quy về chung 1 khuôn 3 cột `ThongKeDong`:
  - `Hang`: số thứ tự xếp hạng (`1, 2, 3...`).
  - `Ten`: tên đối tượng thống kê (tên sách, thể loại, tên độc giả, tháng, tình trạng...).
  - `GiaTri`: con số kết quả đã định dạng sẵn thành chuỗi (ví dụ `"15"`, `"30,000 đ"`).
- Hàm **`SetData(rows, tenCot, giaTriCot, trangThai)`** ở cuối file chịu trách nhiệm đổi lại tiêu đề 2 cột (`colTen.HeaderText`, `colGiaTri.HeaderText`), gán `dgvThongKe.DataSource = rows` và cập nhật dòng tổng kết `lblTrangThai`.

---

## 2. Xử lý khoảng ngày (`LayKhoangNgay`, `Tháng này`, `Quý này`)

### 2.1. Khởi tạo mặc định trong Constructor
```csharp
dtpTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
dtpDenNgay.Value = DateTime.Today;
```
- Mặc định khi mở màn hình, khoảng ngày là **từ ngày mùng 1 đầu tháng hiện tại đến hôm nay**.

### 2.2. Hàm `LayKhoangNgay()` — Kỹ thuật nửa khoảng `[TuNgay, DenNgay + 1)`
```csharp
private (DateTime TuNgay, DateTime DenNgay) LayKhoangNgay()
{
    DateTime tuNgay = dtpTuNgay.Value.Date;
    DateTime denNgay = dtpDenNgay.Value.Date;

    if (tuNgay > denNgay)
        throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc!");

    return (tuNgay, denNgay.AddDays(1));
}
```
- **Tại sao lại trả về `denNgay.AddDays(1)` và các câu LINQ phía dưới so sánh `< ngay.DenNgay`?**
  - Giả sử người dùng chọn `Đến ngày = 12/12/2026`. Nếu DB lưu kèm giờ (ví dụ `12/12/2026 14:30:00`), mà ta viết `<= 12/12/2026 00:00:00` thì sẽ **bị sót** các bản ghi trong ngày 12!
  - Cộng thêm 1 ngày (`13/12/2026 00:00:00`) rồi so sánh `< ngay.DenNgay` đảm bảo **lấy trọn vẹn cả ngày cuối cùng** từ `00:00:00` đến `23:59:59`.
- Hàm trả về kiểu **Tuple** `(DateTime TuNgay, DateTime DenNgay)` để trả 2 giá trị cùng lúc mà không cần tạo class riêng.

### 2.3. Hai nút chọn nhanh `btnThangNay_Click` & `btnQuyNay_Click`
- **Tháng này:** đặt `dtpTuNgay` = ngày `1` của tháng hiện tại, `dtpDenNgay` = hôm nay, rồi gọi `ThucHienThongKe()`.
- **Quý này:** dùng công thức tính tháng đầu quý:
  ```csharp
  int thangBatDau = ((homNay.Month - 1) / 3) * 3 + 1;
  ```
  - Tháng 1, 2, 3 → `thangBatDau = 1` (Quý 1)
  - Tháng 4, 5, 6 → `thangBatDau = 4` (Quý 2)
  - Tháng 7, 8, 9 → `thangBatDau = 7` (Quý 3)
  - Tháng 10, 11, 12 → `thangBatDau = 10` (Quý 4)

---

## 3. Điều phối trung tâm `ThucHienThongKe()`

Dựa vào `cboLoaiThongKe.SelectedIndex` (`0` → `7`), dùng `switch` gọi đúng 1 trong 8 hàm thống kê tương ứng, toàn bộ bọc trong `try/catch` chung để nếu nhập sai ngày (`tuNgay > denNgay`) hoặc mất kết nối SQL đều hiện `MessageBox` gọn gàng.

---

## 4. Giải thích chi tiết 8 loại thống kê LINQ

### 4.1. Case 0 — `ThongKeSachMuonNhieuNhat()` (Top 10 sách mượn nhiều nhất)
```csharp
var data = db.BorrowDetails
    .Where(d =>
        d.BorrowRecord != null &&
        d.BorrowRecord.BorrowDate >= ngay.TuNgay &&
        d.BorrowRecord.BorrowDate < ngay.DenNgay)
    .GroupBy(d => d.Book != null ? d.Book.Title : "(Không rõ)")
    .Select(g => new
    {
        Ten = g.Key,
        GiaTri = g.Sum(d => d.Quantity)
    })
    .OrderByDescending(x => x.GiaTri)
    .Take(10)
    .ToList();
```
- Lọc các dòng chi tiết mượn thuộc các phiếu có `BorrowDate` trong khoảng ngày.
- Gom nhóm (`GroupBy`) theo tên sách, tính tổng số cuốn đã mượn (`g.Sum(d => d.Quantity)`), sắp giảm dần và lấy 10 đầu sách đầu tiên (`Take(10)`).

### 4.2. Case 1 — `ThongKeSachTheoTheLoai()` (Số lượng sách theo thể loại)
```csharp
var data = (
    from b in db.Books
    join c in db.Categories on b.CategoryID equals c.CategoryID
    group b by c.CategoryName into g
    select new
    {
        Ten = g.Key,
        GiaTri = g.Sum(b => b.Quantity)
    })
    .OrderByDescending(x => x.GiaTri)
    .ToList();
```
- Dùng **LINQ Query Syntax** (`from ... join ... group ... by ... into ...`) để nối `Books` với `Categories` và cộng tổng bản sách (`Quantity`) hiện có trong kho của từng thể loại.
- *Lưu ý:* Đây là thống kê tồn kho hiện tại nên **không phụ thuộc** vào `Từ ngày – Đến ngày`.

### 4.3. Case 2 — `ThongKeDocGiaMuonNhieuNhat()` (Top 10 độc giả mượn nhiều nhất)
```csharp
var data = db.BorrowRecords
    .Where(r =>
        r.BorrowDate >= ngay.TuNgay &&
        r.BorrowDate < ngay.DenNgay &&
        r.Status != "Đã trả")
    .GroupBy(r => r.Reader != null ? r.Reader.FullName : "(Không rõ)")
    .Select(g => new { Ten = g.Key, GiaTri = g.Count() })
    .OrderByDescending(x => x.GiaTri)
    .Take(10)
    .ToList();
```
- Đếm số phiếu mượn (`g.Count()`) theo từng độc giả trong khoảng ngày, sắp giảm dần, lấy Top 10.
- *Lưu ý cần chú ý khi kiểm tra/sửa:* Hiện tại dòng điều kiện đang ghi `r.Status != "Đã trả"` (nên các phiếu đã trả xong không được tính). Về nghiệp vụ đúng, nên đổi thành `r.Status != "Đã hủy"` và gom nhóm theo `new { r.ReaderID, r.Reader.FullName }` để tính đủ cả phiếu đã trả và không gộp nhầm người trùng tên.

### 4.4. Case 3 — `ThongKeTongDocGia()` (Tổng số độc giả)
- Chạy 2 câu đếm: `tong = db.Readers.Count()` và `dangHoatDong = db.Readers.Count(r => r.ReaderStatus == "Đang hoạt động")`.
- Tính `ngungHoatDong = tong - dangHoatDong` (tức các độc giả đang `"Tạm khóa"`).
- Hiển thị thành 3 dòng tổng hợp (không phụ thuộc khoảng ngày).

### 4.5. Case 4 — `ThongKeMuonTra()` (Tình hình mượn – trả)
- Nạp các phiếu (`Status != "Đã hủy"`) trong khoảng ngày kèm `.Include(r => r.BorrowDetails)`.
- Duyệt từng phiếu, tính `tong = tổng Quantity` và `conLai = tổng (Quantity - ReturnedQuantity)` (dùng `Math.Max(0, ...)` để không bao giờ ra số âm):
  - `tong > 0 && conLai == 0` → cộng vào **Phiếu đã trả**.
  - `conLai > 0 && p.DueDate.Date < DateTime.Today` → cộng vào **Phiếu quá hạn**.
  - `conLai > 0` (chưa quá hạn) → cộng vào **Phiếu đang mượn**.
- Cách tính dựa trực tiếp vào `BorrowDetails` và `DueDate` giúp số liệu **luôn chính xác kể cả khi chưa vào màn hình Trả sách để cập nhật cột `Status`**.

### 4.6. Case 5 — `ThongKeQuaHan()` (Danh sách phiếu mượn quá hạn)
- Lọc trên SQL các phiếu có `BorrowDate` trong khoảng ngày, `DueDate < DateTime.Today`, `Status != "Đã hủy"`, sau đó kéo về RAM (`.ToList()`) để lọc tiếp các phiếu thực sự còn sách chưa trả (`d.Quantity > d.ReturnedQuantity`).
- Hiển thị `Mã phiếu - Tên độc giả`, số quyển còn nợ, sắp xếp theo `DueDate` tăng dần (phiếu trễ hạn lâu nhất lên đầu).

### 4.7. Case 6 — `ThongKeTheoThang()` (Lượt mượn theo tháng)
```csharp
var phieu = db.BorrowRecords
    .Where(r => r.BorrowDate >= ngay.TuNgay && r.BorrowDate < ngay.DenNgay && r.Status != "Đã hủy")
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
    .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
    .ToList();
```
- **Tại sao lại `.Select(r => r.BorrowDate).ToList()` trước rồi mới `GroupBy` và format `"MM/yyyy"`?**
  - Chỉ kéo đúng 1 cột `BorrowDate` từ SQL về RAM (rất nhẹ), sau đó mới gom nhóm theo `{ Year, Month }` và ghép chuỗi `$"{Month:D2}/{Year}"` trên C# — tránh việc EF Core không dịch được format chuỗi `D2` sang SQL.
- Sắp xếp theo `Nam` rồi `Thang` tăng dần để xem xu hướng theo thời gian.

### 4.8. Case 7 — `ThongKeTienPhat()` (Phí phạt theo độc giả)
```csharp
var data = (
    from f in db.Fines
    join d in db.BorrowDetails on f.BorrowDetailID equals d.BorrowDetailID
    join r in db.BorrowRecords on d.BorrowID equals r.BorrowID
    join rd in db.Readers on r.ReaderID equals rd.ReaderID
    where f.FineDate >= ngay.TuNgay
        && f.FineDate < ngay.DenNgay
        && f.IsPaid
    group f by new { rd.ReaderID, rd.FullName } into g
    select new
    {
        Ten = g.Key.FullName,
        GiaTri = g.Sum(f => f.Amount)
    })
    .OrderByDescending(x => x.GiaTri)
    .ToList();
```
- Nối liên tiếp **4 bảng** (`Fines → BorrowDetails → BorrowRecords → Readers`) bằng LINQ Query Syntax vì bảng `Fines` chỉ lưu `BorrowDetailID`, không lưu trực tiếp `ReaderID`.
- Lọc theo ngày phạt `FineDate` và chỉ cộng các khoản **đã thanh toán** (`f.IsPaid == true`).
- Gom nhóm theo `new { rd.ReaderID, rd.FullName }` (tránh gộp nhầm 2 độc giả trùng tên) rồi định dạng tiền `#,##0 đ`.

---

## 5. Lưu ý nhỏ trong code hiện tại (để nắm rõ khi bảo vệ / sửa lỗi)

1. Trong constructor `ucThongKe()` (dòng 38–40), 3 nút `btnThongKe`, `btnThangNay`, `btnQuyNay` đang được gắn `Click += ...` **thêm lần thứ 2** (đã có sẵn trong `ucThongKe.Designer.cs`), khiến mỗi lần bấm nút chạy `ThucHienThongKe()` 2 lần. Nên xóa 3 dòng này.
2. Trong `ThongKeDocGiaMuonNhieuNhat()` (dòng 240), điều kiện `r.Status != "Đã trả"` đang bỏ qua các phiếu đã trả xong; nên đổi thành `r.Status != "Đã hủy"`.

---

## 6. Câu hỏi hay gặp khi bảo vệ

- **Hỏi: Vì sao hàm `LayKhoangNgay()` lại cộng thêm 1 ngày vào `DenNgay` (`denNgay.AddDays(1)`)?**
  - **Đáp:** Để dùng điều kiện nửa khoảng `BorrowDate >= TuNgay && BorrowDate < DenNgay + 1`, đảm bảo lấy trọn vẹn mọi bản ghi phát sinh trong ngày kết thúc bất kể giờ/phút/giây.
- **Hỏi: Tại sao `ThongKeTienPhat` phải `join` tới 4 bảng?**
  - **Đáp:** Vì theo chuẩn hóa CSDL, `Fines` gắn với từng dòng sách trả muộn (`BorrowDetailID`), `BorrowDetails` thuộc phiếu (`BorrowID`), và `BorrowRecords` mới gắn với độc giả (`ReaderID`), nên phải nối `Fines → BorrowDetails → BorrowRecords → Readers` để lấy được tên độc giả.
- **Hỏi: Một bảng `dgvThongKe` duy nhất sao hiển thị được cả 8 báo cáo khác nhau?**
  - **Đáp:** Vì mọi báo cáo đều ánh xạ về chung một lớp `ThongKeDong` (3 cột `Hang`, `Ten`, `GiaTri`), còn hàm `SetData()` sẽ đổi lại tiêu đề cột (`HeaderText`) tương ứng với từng loại thống kê.
