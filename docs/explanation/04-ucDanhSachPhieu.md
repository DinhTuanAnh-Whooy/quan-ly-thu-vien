# Giải thích chi tiết: `GUI/ucDanhSachPhieu.cs` (Danh sách phiếu & Chi tiết)

> **Nhiệm vụ của file này:** Cho phép tra cứu **toàn bộ** phiếu mượn trong lịch sử (cả `Đang mượn`, `Quá hạn`, `Đã trả`, `Đã hủy`), hỗ trợ tìm kiếm theo mã phiếu / tên độc giả / mã thẻ kết hợp lọc trạng thái bằng LINQ, và khi bấm vào 1 phiếu ở bảng trên sẽ hiện chi tiết từng đầu sách, ngày trả và tiền phạt ở bảng dưới.

---

## 1. Luồng chạy tổng thể

1. Mở màn hình → `ucDanhSachPhieu_Load` → gọi **`showData()`**:
   - Tự động chuyển các phiếu `Đang mượn` đã quá `DueDate` sang `"Quá hạn"`.
   - Lọc danh sách phiếu theo `txtTuKhoa` và `cboTrangThai`, sắp xếp phiếu mới nhất lên đầu, đổ lên bảng trên `dgvPhieuMuon`.
   - Tự động gọi **`HienChiTietPhieuDangChon()`** cho dòng đang chọn.
2. Người dùng gõ từ khóa + bấm **Tìm** (hoặc nhấn `Enter`), hoặc đổi dropdown **Trạng thái** → gọi lại **`showData()`**.
3. Người dùng bấm sang dòng phiếu khác ở bảng trên → `dgvPhieuMuon_SelectionChanged` → gọi **`HienChiTietPhieuDangChon()`** để nạp bảng dưới `dgvChiTiet`.

---

## 2. Giải thích từng hàm từ trên xuống dưới

### 2.1. Constructor và các hàm sự kiện
```csharp
cboTrangThai.SelectedIndex = 0;

Load += ucDanhSachPhieu_Load;
btnTim.Click += btnTim_Click;
cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
dgvPhieuMuon.SelectionChanged += dgvPhieuMuon_SelectionChanged;
```
- `cboTrangThai.SelectedIndex = 0;`: chọn mặc định mục đầu tiên là `"Mọi trạng thái"`.
- Trong `cboTrangThai_SelectedIndexChanged`:
  ```csharp
  if (IsHandleCreated)
  {
      showData();
  }
  ```
  - **Tại sao có `if (IsHandleCreated)`?** Vì dòng `cboTrangThai.SelectedIndex = 0;` trong constructor chạy **trước khi màn hình được vẽ xong** (`IsHandleCreated == false`). Kiểm tra này giúp tránh việc gọi `showData()` 2 lần liên tiếp lúc mới mở màn hình.

### 2.2. Hàm `showData()` — Lọc động bằng `AsQueryable()`
Đây là kỹ thuật LINQ rất hay và chuẩn để trình bày khi bảo vệ:
```csharp
var query = db.BorrowRecords
    .Include(p => p.Reader)
    .Include(p => p.User)
    .AsQueryable();

if (trangThai != "Mọi trạng thái")
{
    query = query.Where(p => p.Status == trangThai);
}

if (!string.IsNullOrEmpty(tuKhoa))
{
    query = query.Where(p =>
        p.BorrowCode.ToLower().Contains(tuKhoa) ||
        (p.Reader != null && p.Reader.FullName.ToLower().Contains(tuKhoa)) ||
        (p.Reader != null && p.Reader.ReaderCode.ToLower().Contains(tuKhoa)));
}

var dsPhieu = query
    .OrderByDescending(p => p.BorrowID)
    .Select(p => new
    {
        p.BorrowCode,
        ReaderName = p.Reader != null ? p.Reader.FullName : "",
        StaffName = p.User != null ? p.User.FullName : "",
        p.BorrowDate,
        p.DueDate,
        p.Status
    })
    .ToList();
```
- **Hiểu `AsQueryable()` là gì?**
  - Khi bạn chưa gọi `.ToList()`, biến `query` mới chỉ là **một "bản nháp" câu lệnh SQL** chưa chạy xuống database.
  - Nếu người dùng chọn lọc trạng thái → gắn thêm `.Where(p => p.Status == trangThai)` vào bản nháp.
  - Nếu người dùng có gõ từ khóa → gắn thêm `.Where(...)` tìm theo `BorrowCode`, `FullName`, `ReaderCode` vào bản nháp.
  - Chỉ đến dòng cuối `.ToList()`, EF Core mới dịch toàn bộ thành **đúng 1 câu `SELECT ... JOIN ... WHERE ... ORDER BY ...` duy nhất** gửi xuống SQL Server.
- **Tại sao dùng `.ToLower().Contains(tuKhoa)`?**
  - Để tìm kiếm gần đúng (không cần gõ đủ cả họ tên) và không phân biệt chữ hoa/thường.
- **`.OrderByDescending(p => p.BorrowID)`**: đưa phiếu mới lập nhất lên trên cùng cho dễ theo dõi.
- **`.Select(p => new { ... })`**: chỉ lấy đúng 6 cột mà `dgvPhieuMuon` cần hiển thị (`BorrowCode`, `ReaderName`, `StaffName`, `BorrowDate`, `DueDate`, `Status`) — đây chính là yêu cầu **Projection (chuyển đổi dữ liệu hiển thị)** trong đề bài!

### 2.3. Hàm `HienChiTietPhieuDangChon()` — Nối 4 bảng để xem chi tiết
1. Kiểm tra `dgvPhieuMuon.CurrentRow` và ô `colMaPhieu` có khác `null` không → lấy ra chuỗi `borrowCode` (VD: `"PM013"`).
2. Truy vấn chi tiết phiếu bằng LINQ:
   ```csharp
   var dsChiTiet = db.BorrowDetails
       .Include(d => d.BorrowRecord)
       .Include(d => d.Book)
       .Include(d => d.Fines)
       .Where(d => d.BorrowRecord != null && d.BorrowRecord.BorrowCode == borrowCode)
       .ToList()
       .Select(d => new
       {
           Title = d.Book != null ? d.Book.Title : "",
           d.Quantity,
           d.ReturnedQuantity,
           d.ReturnDate,
           PhiPhat = d.Fines.Sum(f => f.Amount)
       })
       .ToList();
   ```
   - Đoạn này nối liền **4 bảng**: `BorrowDetails` ↔ `BorrowRecords` (lọc theo `BorrowCode`), ↔ `Books` (lấy tên sách `Title`), ↔ `Fines` (tính tổng tiền phạt `d.Fines.Sum(f => f.Amount)` của riêng đầu sách đó).
   - **Tại sao có `.ToList()` ở giữa trước `.Select(...)`?**
     - Vì khi gọi `.ToList()` trước, danh sách `d.Fines` của từng dòng đã được nạp về RAM (nhờ `.Include(d => d.Fines)`). Lúc đó `d.Fines.Sum(f => f.Amount)` chạy trên C# `List` nên nếu một đầu sách không bị phạt (`Fines` rỗng), `.Sum()` tự trả về `0` một cách an toàn mà không cần ép kiểu `(decimal?)... ?? 0m`.
3. Tính tổng phạt của cả phiếu `decimal tongPhat = dsChiTiet.Sum(x => x.PhiPhat);` rồi hiện lên tiêu đề `lblChiTiet` (ví dụ: `Chi tiết phiếu PM013 · Tổng phạt: 10,000 đ`).

### 2.4. Hàm `txtTuKhoa_KeyDown()`
```csharp
if (e.KeyCode == Keys.Enter)
{
    e.SuppressKeyPress = true;
    showData();
}
```
- Cho phép người dùng gõ xong nhấn `Enter` là tìm ngay không cần rê chuột bấm nút **Tìm**.
- `e.SuppressKeyPress = true;` để tắt tiếng kêu "tinh!" mặc định của Windows khi bấm Enter trong `TextBox` 1 dòng.

---

## 3. Ví dụ chạy thử bằng tay
1. Mở màn hình **Danh sách phiếu** → bảng trên hiện 6 phiếu mẫu (`PM017` → `PM012`).
2. Chọn dropdown **Trạng thái = `Đã trả`** → `query` tự gắn thêm `Where(p => p.Status == "Đã trả")` → bảng trên lọc còn 4 phiếu đã trả.
3. Gõ `"Thu Hà"` vào ô tìm kiếm rồi bấm `Enter` → bảng trên lọc còn đúng phiếu `PM013` của độc giả `Lê Thu Hà`.
4. Bấm vào dòng `PM013` → bảng dưới hiện 2 cuốn (`Nhà giả kim` phạt `10,000 đ`, `Clean Code` phạt `0 đ`), tiêu đề hiện `Chi tiết phiếu PM013 · Tổng phạt: 10,000 đ`.

---

## 4. Câu hỏi giảng viên hay hỏi ở file này
1. **Thầy yêu cầu ngay tại chỗ: "Hãy sửa lại để bảng danh sách phiếu sắp xếp theo Hạn trả tăng dần thay vì Mã phiếu giảm dần"?**
   - *Trả lời:* Đổi duy nhất dòng `.OrderByDescending(p => p.BorrowID)` trong `showData()` thành `.OrderBy(p => p.DueDate)`.
2. **Thầy hỏi: "Nếu muốn tìm thêm theo tên nhân viên lập phiếu (`User.FullName`) thì sửa ở đâu?"**
   - *Trả lời:* Trong câu `query = query.Where(...)` của `showData()`, thêm 1 điều kiện `|| (p.User != null && p.User.FullName.ToLower().Contains(tuKhoa))`.
