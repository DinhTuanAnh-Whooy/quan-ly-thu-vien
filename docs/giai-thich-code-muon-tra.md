# Giải thích Code Chi tiết — Dự án Quản lý Thư viện (Phần kết nối SQL & Mượn / Trả)

Tài liệu này giải thích chi tiết từng khối code, từng hàm và các cú pháp C# / WinForms / EF Core / LINQ đang dùng trong dự án, giúp bạn đọc hiểu rõ từng dòng khi tự chỉnh sửa hoặc trả lời giảng viên lúc bảo vệ.

---

## 1. Bức tranh tổng thể các file liên quan

| File | Vai trò |
|---|---|
| `appsettings.json` | Chứa chuỗi kết nối SQL Server (`DefaultConnection`) đặt ngoài `.exe`. |
| `Models/*.cs` | 7 lớp ánh xạ 1–1 với 7 bảng trong SQL Server (`Category`, `Book`, `Reader`, `User`, `BorrowRecord`, `BorrowDetail`, `Fine`). |
| `DAL/DBConnect.cs` | Đọc `appsettings.json` và tạo `ThuVienDbContext` dùng chung. |
| `DAL/ThuVienDbContext.cs` | Lớp `DbContext` của EF Core, khai báo 7 bảng (`DbSet`) và các ràng buộc quan hệ. |
| `GUI/ucLapPhieuMuon.cs` | Code xử lý màn hình **Lập phiếu mượn**. |
| `GUI/ucTraSach.cs` | Code xử lý màn hình **Trả sách & Tính phí phạt**. |
| `GUI/ucDanhSachPhieu.cs` | Code xử lý màn hình **Danh sách phiếu & Chi tiết phiếu**. |

---

## 2. Giải thích tầng truy cập dữ liệu (`DAL/`)

### 2.1. `DAL/DBConnect.cs`
- **`ConnectionString`**:
  ```csharp
  var config = new ConfigurationBuilder()
      .SetBasePath(AppContext.BaseDirectory)
      .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
      .Build();
  ```
  - `AppContext.BaseDirectory` là thư mục chứa file `.exe` đang chạy (ví dụ `bin\Debug\net10.0-windows\`).
  - `optional: true`: nếu lỡ thiếu file `appsettings.json` thì app không crash mà dùng `DefaultFallback` (`.\SQLEXPRESS`).
- **`CreateContext()`**: trả về một đối tượng `new ThuVienDbContext(ConnectionString)`.
- **Tại sao luôn viết `using var db = DBConnect.CreateContext();`?**
  - Từ khóa `using` đảm bảo khi chạy hết hàm, `db` tự động gọi `Dispose()` để **đóng kết nối SQL và giải phóng RAM**, tránh rò rỉ kết nối.

### 2.2. `DAL/ThuVienDbContext.cs`
- **7 thuộc tính `DbSet<T>`** (ví dụ `public DbSet<Book> Books => Set<Book>();`): mỗi `DbSet` đại diện cho 1 bảng trong SQL Server để viết LINQ trực tiếp lên đó (`db.Books.Where(...)`).
- **`OnConfiguring`**: báo cho EF Core biết dùng SQL Server với chuỗi kết nối lấy từ `DBConnect`.
- **`OnModelCreating`**: dùng Fluent API để khai báo:
  - `HasIndex(...).IsUnique()`: các cột không được trùng (`CategoryName`, `ReaderCode`, `Username`, và cặp `(BorrowID, BookID)`).
  - `HasOne(...).WithMany(...).HasForeignKey(...).OnDelete(DeleteBehavior.NoAction)`: khai báo 6 khóa ngoại `1–N` và chặn xóa dây chuyền (`NoAction`) cho khớp với script `QLthuvien.txt`.

---

## 3. Giải thích code `GUI/ucLapPhieuMuon.cs`

### 3.1. Biến & lớp phụ ở đầu file
- `private const int DefaultUserId = 1;`: vì chưa bật chức năng đăng nhập nên tạm gán nhân viên lập phiếu là `UserID = 1` (`admin`).
- `private class SachChonItem`: lớp nhỏ chỉ dùng bên trong màn hình này để lưu các sách đang nằm trong **giỏ tạm** (`_dsSachChon`) trước khi người dùng bấm *Lập phiếu*.

### 3.2. Constructor `ucLapPhieuMuon()`
```csharp
Load += (_, _) => { if (!DesignMode) showData(); };
```
- `Load += ...`: gắn hàm chạy tự động khi màn hình vừa mở lên.
- **`if (!DesignMode)` rất quan trọng**: khi mở file trong Visual Studio Designer, `DesignMode == true`, nên đoạn này **bỏ qua không gọi SQL** để Designer không bị lỗi treo/crash.
- Các dòng `btnThemSach.Click += btnThemSach_Click;`: nối nút bấm trên giao diện với hàm xử lý tương ứng.

### 3.3. Nạp `ComboBox` trong `showData()`
```csharp
cboDocGia.DataSource = dsDocGia;
cboDocGia.DisplayMember = "HienThi";   // Chữ hiện cho người dùng đọc (DG001 · Nguyễn Văn An)
cboDocGia.ValueMember = "ReaderID";    // Giá trị ẩn phía sau (int ReaderID) để lưu vào SQL
```
- Nhờ đặt `DisplayMember` và `ValueMember`, khi người dùng chọn tên độc giả trên màn hình, code chỉ cần lấy `cboDocGia.SelectedValue` là có ngay `ReaderID` kiểu `int`.

### 3.4. Đếm số cuốn độc giả đang mượn (`CapNhatThongTinDocGia`)
```csharp
int dangMuon = db.BorrowRecords
    .Where(p => p.ReaderID == readerId && (p.Status == "Đang mượn" || p.Status == "Quá hạn"))
    .SelectMany(p => p.BorrowDetails)
    .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0;
```
- `Where(...)`: lọc ra các phiếu chưa trả của độc giả đó.
- `SelectMany(...)`: gom tất cả các dòng chi tiết (`BorrowDetails`) của các phiếu đó thành 1 danh sách phẳng.
- `Sum(d => (int?)...) ?? 0`: ép sang `int?` (nullable) để nếu độc giả chưa mượn cuốn nào (tập rỗng), SQL trả `null` và toán tử `?? 0` chuyển thành `0` (tránh lỗi crash khi `Sum` trên tập rỗng).

### 3.5. Lưu phiếu bằng Transaction (`btnLapPhieu_Click`)
```csharp
using var tran = db.Database.BeginTransaction();
...
db.BorrowRecords.Add(phieu);
db.SaveChanges(); // Lần 1: SQL sinh ra phieu.BorrowID tự tăng (IDENTITY)

foreach (var item in _dsSachChon)
{
    db.BorrowDetails.Add(new BorrowDetail { BorrowID = phieu.BorrowID, ... });
    var sach = db.Books.First(b => b.BookID == item.BookID);
    sach.AvailableQuantity -= item.Quantity; // Trừ tồn kho
}

db.SaveChanges(); // Lần 2: Lưu toàn bộ chi tiết và cập nhật tồn kho
tran.Commit();    // Chốt giao dịch
```
- **Tại sao phải gọi `SaveChanges()` 2 lần?** Vì `BorrowID` là `IDENTITY` do SQL tự sinh — phải lưu `BorrowRecord` trước thì `phieu.BorrowID` mới có giá trị thật để gán vào từng `BorrowDetail`.
- Nếu có bất kỳ lỗi nào xảy ra trước dòng `tran.Commit()`, `using var tran` tự hủy và SQL hoàn tác toàn bộ (không lưu dở dang).

---

## 4. Giải thích code `GUI/ucTraSach.cs`

### 4.1. Tại sao cần `Include` và `ThenInclude` trong `TaiPhieuTheoMa()`?
```csharp
var phieu = db.BorrowRecords
    .Include(p => p.Reader)
    .Include(p => p.BorrowDetails)
        .ThenInclude(d => d.Book)
    .FirstOrDefault(p => p.BorrowID == maPhieu);
```
- Mặc định EF Core chỉ tải đúng 1 bảng (`BorrowRecords`), các thuộc tính liên kết như `p.Reader` hay `p.BorrowDetails` sẽ bị `null`.
- `Include` yêu cầu EF Core viết câu lệnh `SQL JOIN` để lấy kèm dữ liệu bảng liên quan; `ThenInclude` đi sâu thêm 1 cấp (`BorrowDetails` → `Book`) để lấy được `d.Book.Title`.

### 4.2. Xử lý ô Checkbox & nhập số trong `DataGridView`
```csharp
private void dgvSachTra_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
{
    if (dgvSachTra.IsCurrentCellDirty)
        dgvSachTra.CommitEdit(DataGridViewDataErrorContexts.Commit);
}
```
- Bình thường khi tích vào checkbox trong `DataGridView`, WinForms chờ bạn bấm sang ô khác mới cập nhật dữ liệu. Dòng `CommitEdit` ép bảng xác nhận ngay lập tức → kích hoạt `CellValueChanged` → gọi `TinhTongVaTienPhat()` để số tiền phạt nhảy ngay trên màn hình.
- `dgvSachTra_DataError`: nếu người dùng gõ chữ cái (ví dụ `"abc"`) vào cột `SL trả` (kiểu `int`), sự kiện này bắt lỗi và hiện `MessageBox` thân thiện thay vì văng lỗi hệ thống.

### 4.3. Tính ngày trễ, giới hạn số lượng & kiểm tra trả hết
- `Math.Max(0, (dtpNgayTra.Value.Date - phieu.DueDate.Date).Days)`: nếu trả trước hạn thì hiệu số bị âm → `Math.Max(0, ...)` giữ kết quả tối thiểu là `0` ngày trễ.
- `Math.Clamp(dong.SoLuongTra, 0, toiDa)`: ép giá trị nằm trong khoảng `[0 .. toiDa]` khi tính nháp tiền phạt.
- `Math.Min(sach.Quantity, sach.AvailableQuantity + dong.SoLuongTra)`: khi cộng lại kho, đảm bảo `AvailableQuantity` không bao giờ vượt quá tổng `Quantity`.
- `bool daTraHet = phieuDb.BorrowDetails.All(d => d.ReturnedQuantity >= d.Quantity);`: hàm LINQ `.All(...)` trả về `true` **chỉ khi mọi đầu sách** trong phiếu đều đã trả đủ → lúc đó mới đổi `phieuDb.Status = "Đã trả"`.

---

## 5. Giải thích code `GUI/ucDanhSachPhieu.cs`

### 5.1. Ghép điều kiện tìm kiếm linh hoạt với `AsQueryable()`
```csharp
var query = db.BorrowRecords
    .Include(p => p.Reader)
    .Include(p => p.User)
    .AsQueryable();

if (trangThai != "Mọi trạng thái")
    query = query.Where(p => p.Status == trangThai);

if (!string.IsNullOrEmpty(tuKhoa))
{
    bool laSo = int.TryParse(tuKhoa, out int maPhieu);
    query = query.Where(p =>
        (laSo && p.BorrowID == maPhieu) ||
        (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
        (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
}
```
- `AsQueryable()` cho phép nối thêm bao nhiêu `.Where(...)` tùy ý **mà chưa gửi xuống SQL ngay**. Chỉ khi gọi `.ToList()` ở cuối, EF Core mới dịch toàn bộ thành **1 câu lệnh `SELECT ... WHERE ...` duy nhất** chạy trên SQL Server (rất nhanh và tiết kiệm bộ nhớ).
- `int.TryParse(tuKhoa, out int maPhieu)`: kiểm tra xem người dùng có đang gõ số mã phiếu không (nếu gõ chữ thì `laSo = false`, không bị lỗi ép kiểu).

### 5.2. Lấy mã phiếu khi bấm chọn dòng (`HienChiTietPhieuDangChon`)
```csharp
if (dgvPhieuMuon.CurrentRow?.Cells[colMaPhieu.Name].Value is not int borrowId)
    return;
```
- `CurrentRow?.Cells[...].Value`: toán tử `?.` kiểm tra an toàn nếu bảng chưa có dòng nào đang chọn thì không bị lỗi `NullReferenceException`.
- `is not int borrowId`: vừa kiểm tra giá trị có phải `int` không, vừa gán luôn vào biến `borrowId` nếu đúng.

---

## 6. Từ điển nhanh các ký hiệu C# dùng trong dự án

| Ký hiệu / Cú pháp | Ý nghĩa dễ hiểu |
|---|---|
| `x => x.BookID` | **Biểu thức Lambda**: hàm ngắn gọn, đọc là *"với mỗi phần tử `x`, lấy `x.BookID`"*. |
| `?.` (ví dụ `p.Reader?.FullName`) | Nếu `p.Reader` bị `null` thì trả `null` chứ không văng lỗi. |
| `??` (ví dụ `tong ?? 0`) | Nếu vế trái là `null` thì lấy giá trị mặc định bên phải (`0`). |
| `new { p.BorrowID, ReaderName = ... }` | **Anonymous type** (kiểu ẩn danh): tạo nhanh một đối tượng chỉ để đổ cột lên `DataGridView`, không cần tạo thêm class DTO riêng. |
| `dgv.AutoGenerateColumns = false;` | Báo `DataGridView` chỉ dùng đúng các cột đã thiết kế sẵn trong Designer (theo `DataPropertyName`), không tự đẻ thêm cột thừa. |
| `$"{tongPhat:#,##0} đ"` | **String interpolation**: chèn biến vào chuỗi và định dạng số có dấu phân cách hàng nghìn (VD: `22,000 đ`). |
