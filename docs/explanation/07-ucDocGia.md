# Giải thích chi tiết: `GUI/ucDocGia.cs` (Quản lý độc giả)

> **Nhiệm vụ của file này:** Quản lý hồ sơ độc giả trong bảng `Readers` (phần việc Thành viên 2): tìm kiếm theo mã thẻ / họ tên / SĐT, lọc theo trạng thái (`Đang hoạt động` / `Tạm khóa`), tính số sách độc giả đang mượn bằng LINQ, tự gợi ý mã thẻ `DG001`, `DG002`..., thêm/sửa/xóa độc giả có kiểm tra định dạng SĐT, Email và chặn xóa độc giả đã có lịch sử mượn.

---

## 1. Biến thành viên và lớp phụ

```csharp
private string? _maDangChon;

private sealed class DocGiaHienThi
{
    public string ReaderCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ReaderStatus { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime? CardExpiryDate { get; set; }
    public int DangMuon { get; set; }
}
```
- **`_maDangChon`**: lưu `ReaderCode` (ví dụ `"DG001"`) của dòng đang được chọn trên bảng.
  - Khi `_maDangChon == null`: đang ở chế độ **chưa chọn ai** (sẵn sàng thêm mới; bấm Sửa/Xóa sẽ nhắc chọn dòng).
  - Khi `_maDangChon != null`: đang chọn 1 độc giả cụ thể (ô `txtMaDocGia` bị khóa `ReadOnly = true` để không đổi mã thẻ khi sửa).
- **Lớp phụ `DocGiaHienThi`**: là một class DTO (Data Transfer Object) chứa đúng các trường cần hiển thị trên bảng `dgvDocGia` **và** các trường phụ (`Email`, `Address`, `DateOfBirth`) để khi click dòng (`DgvDocGia_CellClick`), có thể lấy trực tiếp từ `DataBoundItem` mà **không cần truy vấn lại SQL Server**.

> **Lưu ý tên control:** Trong `ucDocGia.Designer.cs`, `cboGioiTinh` và `cboLocGioiTinh` giữ tên biến cũ từ bản thiết kế giao diện đầu tiên, nhưng sau khi đồng bộ theo SQL mới (bỏ cột `Gender`, dùng `ReaderStatus`), 2 dropdown này thực chất dùng để chọn/lọc **Trạng thái thẻ** (`"Đang hoạt động"` / `"Tạm khóa"`).

---

## 2. Luồng chạy tổng thể

1. Mở màn hình → sự kiện `Load` chạy **`showData()`** rồi **`LamMoiForm()`**:
   - Nạp danh sách độc giả kèm cột `DangMuon` lên `dgvDocGia`.
   - Tự gợi ý mã thẻ trống tiếp theo (`DG009`...) vào ô `txtMaDocGia`.
2. Gõ từ khóa + bấm **Tìm** / nhấn `Enter`, hoặc đổi bộ lọc trạng thái `cboLocGioiTinh` → gọi lại **`showData()`**.
3. Click 1 dòng trên `dgvDocGia` → **`DgvDocGia_CellClick`** lấy luôn đối tượng `DocGiaHienThi` từ `DataBoundItem`, đổ lên form và khóa `txtMaDocGia.ReadOnly = true`.
4. Bấm **Thêm** / **Sửa** / **Xóa** / **Làm mới** → chạy kiểm tra dữ liệu (`KiemTraDuLieuNhap`), thao tác DB, rồi gọi lại `showData()` + `LamMoiForm()`.

---

## 3. Giải thích từng hàm từ trên xuống dưới

### 3.1. Hàm `showData()` — Lọc & tính số sách đang mượn bằng LINQ
```csharp
var query = db.Readers.AsNoTracking().AsQueryable();

if (!string.IsNullOrEmpty(tuKhoa))
{
    query = query.Where(r =>
        r.ReaderCode.ToLower().Contains(tuKhoa) ||
        r.FullName.ToLower().Contains(tuKhoa) ||
        (r.Phone != null && r.Phone.Contains(tuKhoa)));
}

if (trangThaiLoc != "Mọi trạng thái")
{
    query = query.Where(r => r.ReaderStatus == trangThaiLoc);
}
```
- **`AsNoTracking()`**: báo EF Core đây là truy vấn **chỉ đọc để hiển thị**, không cần theo dõi thay đổi trong bộ nhớ → nhanh hơn và tiết kiệm RAM.
- Phần tính `DangMuon` trong `.Select(...)`:
  ```csharp
  DangMuon = r.BorrowRecords
      .Where(p => p.Status == "Đang mượn" || p.Status == "Quá hạn")
      .SelectMany(p => p.BorrowDetails)
      .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0
  ```
  - **Đọc câu LINQ này theo từng bước:**
    1. `r.BorrowRecords.Where(...)`: chỉ lấy các phiếu **chưa trả xong** (`Đang mượn` hoặc `Quá hạn`) của độc giả `r`.
    2. `.SelectMany(p => p.BorrowDetails)`: gộp tất cả các dòng sách (`BorrowDetails`) của các phiếu đó thành 1 danh sách phẳng.
    3. `.Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0`: cộng tổng số cuốn còn nợ (`Quantity - ReturnedQuantity`).
    - **Tại sao phải ép kiểu `(int?)` và `?? 0`?** Vì trong SQL, nếu độc giả chưa từng mượn cuốn nào, hàm `SUM(...)` trả về `NULL`. Ép `(int?)` giúp nhận giá trị `null` an toàn rồi `?? 0` chuyển `null` thành `0`, tránh lỗi `InvalidOperationException` của EF Core.

---

### 3.2. Hàm `TaoMaTheTiepTheo()` — Tìm mã thẻ trống nhỏ nhất (`DG001`, `DG002`...)
```csharp
var tatCaMa = db.Readers
    .AsNoTracking()
    .Select(r => r.ReaderCode)
    .ToList();

var cacSoDaDung = new HashSet<int>();
foreach (var ma in tatCaMa)
{
    if (ma.StartsWith("DG", StringComparison.OrdinalIgnoreCase) &&
        int.TryParse(ma.Substring(2), out int so) &&
        so > 0)
    {
        cacSoDaDung.Add(so);
    }
}

int soTrong = 1;
while (cacSoDaDung.Contains(soTrong))
{
    soTrong++;
}

return $"DG{soTrong:D3}";
```
- **Điểm thông minh của cách viết này:**
  - Chỉ chạy **1 câu SQL duy nhất** lấy danh sách cột `ReaderCode` (không query lặp trong `while` như cách kiểm tra `db.Any(...)` nhiều lần).
  - Tách phần số sau chữ `"DG"` (ví dụ `"DG005"` → `5`), bỏ vào `HashSet<int>` (tra cứu `Contains` cực nhanh $O(1)$).
  - Tăng `soTrong` từ `1` lên cho tới khi gặp số chưa dùng rồi format thành 3 chữ số (`DG009`).
  - Nếu có lỗi kết nối DB thì `catch` trả về mặc định `"DG001"` để không làm sập form.

---

### 3.3. Hàm `DgvDocGia_CellClick()` — Lấy dữ liệu không cần gọi lại DB
```csharp
if (e.RowIndex < 0) return;
if (dgvDocGia.Rows[e.RowIndex].DataBoundItem is not DocGiaHienThi item) return;
```
- `DataBoundItem` chính là đối tượng `DocGiaHienThi` đã gắn vào dòng đó lúc `showData()`.
- Gán `_maDangChon = item.ReaderCode;`, khóa `txtMaDocGia.ReadOnly = true;`, đổ đầy đủ thông tin lên các ô nhập.
- Với `DateOfBirth`: kiểm tra `item.DateOfBirth.HasValue && item.DateOfBirth.Value >= dtpNgaySinh.MinDate` (vì `DateTimePicker` không nhận `null` và chỉ nhận ngày từ `01/01/1753` trở đi); nếu độc giả chưa có ngày sinh thì tạm để `01/01/2000`.

---

### 3.4. Hàm `BtnThem_Click()` — Thêm độc giả mới
1. Gọi `KiemTraDuLieuNhap(laThemMoi: true)` để kiểm tra các ô bắt buộc và định dạng.
2. Chuẩn hóa mã thẻ `maThe = txtMaDocGia.Text.Trim().ToUpper();`.
3. Kiểm tra trùng 2 thứ trong DB:
   - **Trùng mã thẻ** (không phân biệt hoa/thường): `db.Readers.Any(r => r.ReaderCode.ToLower() == maThe.ToLower())`.
   - **Trùng số điện thoại** (nếu có nhập SĐT): `sdt != null && db.Readers.Any(r => r.Phone == sdt)`.
4. Tạo đối tượng `Reader` mới:
   - `CardExpiryDate = DateTime.Today.AddYears(1)` → **tự động cấp hạn thẻ 1 năm** tính từ ngày hôm nay.
   - `CreatedDate` tự nhận mặc định `DateTime.Today` từ model `Reader`.
5. Lưu xuống DB (`Add` + `SaveChanges`), hiện thông báo và gọi `showData(); LamMoiForm();`.

---

### 3.5. Hàm `BtnSua_Click()` — Cập nhật thông tin độc giả
1. Kiểm tra `string.IsNullOrEmpty(_maDangChon)` — bắt buộc phải click chọn 1 độc giả trên bảng trước.
2. Gọi `KiemTraDuLieuNhap(laThemMoi: false)`.
3. Tìm `docGia` theo `_maDangChon`.
4. Kiểm tra trùng SĐT với **độc giả khác**:
   ```csharp
   if (sdt != null && db.Readers.Any(r => r.Phone == sdt && r.ReaderCode != docGia.ReaderCode))
   ```
   - Có điều kiện `r.ReaderCode != docGia.ReaderCode` để khi sửa họ tên/địa chỉ mà giữ nguyên SĐT cũ thì không bị báo trùng với chính mình.
5. Cập nhật `FullName`, `ReaderStatus`, `DateOfBirth`, `Phone`, `Email`, `Address` (không đổi `ReaderCode` và giữ nguyên `CardExpiryDate`) rồi `SaveChanges()`.

---

### 3.6. Hàm `BtnXoa_Click()` — Xóa độc giả an toàn theo 2 tầng kiểm tra
```csharp
var docGia = db.Readers
    .Include(r => r.BorrowRecords)
    .FirstOrDefault(r => r.ReaderCode == _maDangChon);
...
if (docGia.BorrowRecords.Any(p => p.Status == "Đang mượn" || p.Status == "Quá hạn"))
{
    MessageBox.Show("Không thể xóa độc giả đang có sách chưa trả.", ...);
    return;
}

if (docGia.BorrowRecords.Any())
{
    MessageBox.Show("Độc giả này đã có lịch sử mượn trả. Hãy chuyển trạng thái sang 'Tạm khóa' thay vì xóa.", ...);
    return;
}
```
- **Rất chuẩn nghiệp vụ thực tế:**
  - **Tầng 1:** Nếu đang còn sách chưa trả (`Đang mượn` / `Quá hạn`) → báo rõ *"đang có sách chưa trả"*.
  - **Tầng 2:** Nếu đã trả hết nhưng từng có phiếu mượn trong quá khứ → báo rõ *"đã có lịch sử mượn trả, hãy chuyển sang 'Tạm khóa' thay vì xóa"* (vừa đúng khóa ngoại `FK_BorrowRecords_Readers`, vừa hướng dẫn thủ thư cách xử lý đúng).
  - Chỉ khi chưa từng có phiếu mượn nào mới thực hiện `db.Readers.Remove(docGia)`.

---

### 3.7. Hàm `KiemTraDuLieuNhap(bool laThemMoi)` — Validate đầu vào
Kiểm tra 4 quy tắc:
1. Nếu đang thêm mới (`laThemMoi == true`) → `txtMaDocGia` không được trống.
2. `txtHoTen` không được trống.
3. Nếu có nhập SĐT → phải dài **9 đến 11 ký tự** và **100% là chữ số** (`sdt.All(char.IsDigit)`).
4. Nếu có nhập Email → phải chứa cả `'@'` và `'.'`.

---

## 4. Ví dụ chạy tay: Thêm độc giả mới rồi thử khóa thẻ

1. Trong DB hiện có `DG001` → `DG008`. Mở màn hình `ucDocGia` → `LamMoiForm()` gọi `TaoMaTheTiepTheo()` điền sẵn `"DG009"` vào `txtMaDocGia`.
2. Nhập họ tên `"Nguyễn Minh Quân"`, SĐT `"0911223344"`, Email `"quan@gmail.com"`, bấm **Thêm**:
   - `KiemTraDuLieuNhap(true)` → hợp lệ.
   - Không trùng `DG009` và không trùng SĐT.
   - Lưu vào `Readers` với `CardExpiryDate = hôm nay + 1 năm`, `ReaderStatus = "Đang hoạt động"`.
3. Click dòng `DG009` → đổi trạng thái sang `"Tạm khóa"` → bấm **Sửa**:
   - `docGia.ReaderStatus = "Tạm khóa"`, lưu xuống DB.
   - Sau đó sang màn hình **Lập phiếu mượn** (`ucLapPhieuMuon`), nếu chọn `DG009` để lập phiếu sẽ bị chặn ngay với thông báo thẻ đang bị Tạm khóa!

---

## 5. Câu hỏi hay gặp khi bảo vệ

- **Hỏi: `AsNoTracking()` trong `showData()` để làm gì?**
  - **Đáp:** Tắt cơ chế theo dõi thay đổi (Change Tracker) của EF Core cho truy vấn chỉ đọc, giúp tải danh sách nhanh hơn và tốn ít bộ nhớ hơn.
- **Hỏi: Vì sao lại tạo thêm class `DocGiaHienThi` thay vì dùng anonymous type `new { ... }`?**
  - **Đáp:** Vì khi click 1 dòng trên `DataGridView`, có thể ép kiểu an toàn `DataBoundItem is DocGiaHienThi item` để đọc thẳng mọi trường (`Email`, `Address`, `DateOfBirth`...) đổ lên form mà không cần gọi thêm 1 câu SQL nữa.
- **Hỏi: Độc giả đã từng mượn sách rồi nhưng đã trả hết thì có xóa được không?**
  - **Đáp:** Không xóa cứng để giữ nguyên lịch sử mượn trả và thống kê (và bảng `BorrowRecords` có khóa ngoại trỏ về `Readers`). Thay vào đó, thủ thư chuyển `ReaderStatus` sang `"Tạm khóa"`.
