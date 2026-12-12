# Giải thích chi tiết: `GUI/ucTraSach.cs` (Trả sách & Tính phí phạt)

> **Nhiệm vụ của file này:** Hiển thị danh sách các phiếu chưa trả ở bảng trên, cho phép tìm nhanh theo mã phiếu/độc giả; khi bấm chọn 1 phiếu sẽ đổ các sách chưa trả xuống bảng dưới để nhân viên tích chọn (có thể trả một phần hoặc trả hết), tự tính số ngày trễ và tiền phạt (`2.000 đ / ngày / cuốn`), rồi lưu vào SQL (`BorrowDetails`, `Books`, `BorrowRecords`, `Fines`).

---

## 1. Luồng chạy tổng thể

1. Mở màn hình → `ucTraSach_Load` → **`showData()`**:
   - Tự cập nhật phiếu quá hạn (`Status = "Đang mượn"` và `DueDate < hôm nay` → `"Quá hạn"`).
   - Đổ toàn bộ phiếu chưa trả (`Đang mượn` / `Quá hạn`) lên bảng trên `dgvPhieuChuaTra`.
   - Tự động chọn phiếu đầu tiên gọi **`TaiPhieuTheoMa(...)`**.
2. Nhân viên bấm vào dòng phiếu khác trên bảng trên → `dgvPhieuChuaTra_SelectionChanged` → gọi **`TaiPhieuTheoMa(...)`** đổ các sách chưa trả của phiếu đó xuống bảng dưới `dgvSachTra`.
3. Nhân viên tích/bỏ tích ô `Trả`, sửa ô `SL trả`, hoặc đổi `Ngày trả` → tự động gọi **`TinhTongVaTienPhat()`** để nhảy số cuốn trả & tiền phạt ngay lập tức.
4. Bấm **Trả sách đã chọn** → **`btnTraSach_Click()`** kiểm tra hợp lệ → hỏi xác nhận → cập nhật `ReturnedQuantity`, `ReturnDate`, cộng lại kho `Books.AvailableQuantity`, lưu `Fines` (nếu có phạt), đổi `Status = "Đã trả"` (nếu đã trả hết) trong 1 lần `db.SaveChanges()`.

---

## 2. Giải thích các biến và lớp phụ ở đầu file

```csharp
private const decimal PhiPhatMoiNgay = 2000m;
private BorrowRecord? _phieuHienTai;
private List<DongTraSach> _dsDongTra = new List<DongTraSach>();
```
- **`PhiPhatMoiNgay = 2000m`**: Hằng số đơn giá phạt (`2.000 đ / ngày trễ / cuốn`). Chữ `m` ở cuối báo C# đây là kiểu `decimal` (kiểu số dùng cho tiền tệ để không bị sai số dấu phẩy động như `float`/`double`).
- **`_phieuHienTai`**: Lưu phiếu mượn đang được chọn ở bảng trên để các hàm tính ngày trễ và nút *Trả sách* biết đang thao tác trên phiếu nào.
- **`_dsDongTra`** (kiểu `List<DongTraSach>`): Danh sách các dòng sách chưa trả hiện trên bảng dưới `dgvSachTra`. Mỗi dòng có thêm thuộc tính **`ChonTra`** (bool — ô checkbox) và **`SoLuongTra`** (int — số cuốn muốn trả lần này) để người dùng chỉnh trực tiếp trên bảng.

---

## 3. Giải thích từng hàm từ trên xuống dưới

### 3.1. Hàm `showData()`
1. **Tự động cập nhật quá hạn**:
   ```csharp
   var phieuQuaHan = db.BorrowRecords
       .Where(p => p.Status == "Đang mượn" && p.DueDate < DateTime.Today)
       .ToList();

   if (phieuQuaHan.Count > 0)
   {
       foreach (var p in phieuQuaHan)
       {
           p.Status = "Quá hạn";
       }
       db.SaveChanges();
   }
   ```
   - Giúp trạng thái trong SQL luôn đúng thực tế mỗi khi mở màn hình mà không cần nhân viên sửa tay.
2. **Lọc phiếu chưa trả theo từ khóa**:
   - Chỉ lấy phiếu có `Status == "Đang mượn" || Status == "Quá hạn"` (phiếu đã trả rồi không cần hiện ở màn Trả sách).
   - Nếu `txtTuKhoa` không rỗng, lọc khớp `BorrowCode` (VD: `PM014`), `Reader.FullName`, hoặc `Reader.ReaderCode`.
   - Sắp xếp `.OrderBy(p => p.DueDate)` để những phiếu **sắp hoặc đã quá hạn** hiện lên đầu bảng cho nhân viên dễ thấy.

### 3.2. Hàm `TinhSoNgayTre(DateTime hanTra)`
```csharp
private int TinhSoNgayTre(DateTime hanTra)
{
    int soNgay = (dtpNgayTra.Value.Date - hanTra.Date).Days;
    if (soNgay < 0)
    {
        return 0;
    }
    return soNgay;
}
```
- Trừ ngày trả cho hạn trả để lấy số ngày chênh lệch (`.Days`).
- Nếu độc giả trả **trước hạn**, hiệu số sẽ bị âm (VD: `-5` ngày) → trả về `0` ngày trễ (không phạt).

### 3.3. Hàm `TaiPhieuTheoMa(string borrowCode)`
```csharp
var phieu = db.BorrowRecords
    .Include(p => p.Reader)
    .Include(p => p.BorrowDetails)
        .ThenInclude(d => d.Book)
    .FirstOrDefault(p => p.BorrowCode == borrowCode);
```
- **Tại sao phải dùng `.Include` và `.ThenInclude`?**
  - Mặc định EF Core chỉ tải bảng `BorrowRecords`, các thuộc tính liên kết như `phieu.Reader` hay `d.Book` sẽ bị `null`.
  - `.Include(p => p.Reader)` bảo EF Core `JOIN` thêm bảng `Readers`.
  - `.Include(p => p.BorrowDetails).ThenInclude(d => d.Book)` bảo EF Core `JOIN` sang `BorrowDetails`, rồi từ `BorrowDetails` `JOIN` tiếp sang `Books` để lấy được tên sách `d.Book.Title`.
- Trong vòng `foreach (var d in phieu.BorrowDetails)`:
  - Chỉ đưa vào `_dsDongTra` những dòng còn nợ (`if (d.Quantity > d.ReturnedQuantity)`).
  - Mặc định tích sẵn `ChonTra = true` và điền sẵn `SoLuongTra = d.Quantity - d.ReturnedQuantity` (trả hết số còn nợ) để nhân viên đỡ phải sửa tay nếu độc giả trả đủ.

### 3.4. Hai hàm xử lý bảng `DataGridView` rất hay bị hỏi
```csharp
private void dgvSachTra_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
{
    if (dgvSachTra.IsCurrentCellDirty)
    {
        dgvSachTra.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }
}
```
- **Nếu bỏ hàm này thì sao?** Trong WinForms, khi bạn click vào ô Checkbox trong `DataGridView`, dữ liệu vẫn nằm ở trạng thái "đang sửa dở" (`IsCurrentCellDirty = true`) — phải bấm chuột ra ô khác thì `CellValueChanged` mới chạy. Gọi `CommitEdit(...)` ép bảng xác nhận ngay lập tức để ô **Số cuốn trả** và **Tổng phí phạt** cập nhật ngay khi bạn vừa tích chuột.

```csharp
private void dgvSachTra_DataError(object? sender, DataGridViewDataErrorEventArgs e)
{
    MessageBox.Show("Số lượng trả phải là một số nguyên hợp lệ.", "Sai định dạng",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
    e.ThrowException = false;
}
```
- **Nếu bỏ hàm này thì sao?** Nếu người dùng gõ chữ `"abc"` vào cột `SL trả` (cột này bind với thuộc tính `int SoLuongTra`), WinForms sẽ hiện hộp thoại lỗi hệ thống mặc định rất xấu. Hàm này bắt lỗi và hiện thông báo tiếng Việt gọn gàng.

### 3.5. Hàm `TinhTongVaTienPhat()`
- Duyệt từng dòng trong `_dsDongTra`:
  - Dòng nào không tích (`!dong.ChonTra`) thì `continue` (bỏ qua).
  - Ép giá trị tính nháp `sl` nằm trong khoảng `[0 .. toiDa]` bằng 2 câu `if`.
  - Cộng dồn `tongTra` và `tongPhat = tongPhat + (sl * dong.SoNgayTre * PhiPhatMoiNgay)`.
- Hiển thị lên `txtSoCuonTra`, `txtTongPhiPhat` (`#,##0 đ`) và thanh trạng thái `lblTrangThai`.

### 3.6. Hàm `btnTraSach_Click()` — Ghi kết quả xuống SQL Server
1. Gọi `dgvSachTra.EndEdit();` để chắc chắn ô người dùng vừa gõ số được lưu vào `_dsDongTra`.
2. Lọc các dòng được tích: `var cacDongDuocChon = _dsDongTra.Where(d => d.ChonTra).ToList();`.
3. Kiểm tra từng dòng được tích phải có `1 <= SoLuongTra <= (Quantity - ReturnedQuantity)`.
4. Tính tổng số cuốn trả, số ngày trễ, tổng tiền phạt → hiện `MessageBox` hỏi xác nhận **Yes / No**.
5. Khi chọn **Yes**, mở `using (var db = DBConnect.CreateContext())` và xử lý 3 việc:
   - **Cập nhật chi tiết & kho**:
     ```csharp
     chiTiet.ReturnedQuantity = chiTiet.ReturnedQuantity + dong.SoLuongTra;
     chiTiet.ReturnDate = dtpNgayTra.Value.Date;

     var sach = db.Books.First(b => b.BookID == dong.BookID);
     sach.AvailableQuantity = sach.AvailableQuantity + dong.SoLuongTra;
     if (sach.AvailableQuantity > sach.Quantity)
     {
         sach.AvailableQuantity = sach.Quantity;
     }
     ```
     *(Kiểm tra `AvailableQuantity > Quantity` để đảm bảo không bao giờ vi phạm ràng buộc `CK_Books_Quantity` trong SQL.)*
   - **Lưu tiền phạt theo từng đầu sách (`BorrowDetailID`)**:
     ```csharp
     decimal phiPhatDong = dong.SoLuongTra * soNgayTre * PhiPhatMoiNgay;
     if (phiPhatDong > 0)
     {
         db.Fines.Add(new Fine
         {
             BorrowDetailID = chiTiet.BorrowDetailID,
             Amount = phiPhatDong,
             Reason = lyDo,
             FineDate = dtpNgayTra.Value.Date,
             IsPaid = chkDaThanhToan.Checked
         });
     }
     ```
   - **Kiểm tra đã trả hết toàn bộ phiếu chưa**:
     ```csharp
     daTraHet = phieuDb.BorrowDetails.All(d => d.ReturnedQuantity >= d.Quantity);
     if (daTraHet)
     {
         phieuDb.Status = "Đã trả";
     }
     ```
     - Hàm LINQ `.All(...)` chỉ trả về `true` khi **tất cả** các đầu sách trong phiếu đều đã trả đủ. Nếu độc giả chỉ trả 1 trong 2 cuốn (trả từng phần), `daTraHet` là `false` → phiếu vẫn giữ nguyên trạng thái để lần sau trả tiếp.
6. Gọi `db.SaveChanges()` 1 lần duy nhất. Nếu `daTraHet == true` thì gọi `showData()` (phiếu đó biến mất khỏi danh sách chưa trả); ngược lại gọi `TaiPhieuTheoMa(maPhieu)` để hiện số sách còn nợ.

---

## 4. Ví dụ chạy thử bằng tay
Giả sử phiếu `PM014` có 2 cuốn (`S005` mượn 1, `S006` mượn 1), hạn trả 10 ngày trước (trễ 10 ngày):
1. Bấm chọn dòng `PM014` ở bảng trên → bảng dưới hiện `S005` và `S006`, cột `Ngày trễ = 10`, mặc định tích cả 2 → `Số cuốn trả = 2`, `Tổng phí phạt = 40,000 đ`.
2. Nếu độc giả hôm nay chỉ mang trả `S005`: bỏ tích `S006` → `Số cuốn trả` nhảy về `1`, `Tổng phí phạt` nhảy về `20,000 đ`.
3. Bấm **Trả sách đã chọn** → `S005` được cập nhật `ReturnedQuantity = 1`, `ReturnDate = hôm nay`, kho `S005` tăng thêm `1`, bảng `Fines` thêm 1 dòng `20.000 đ` gắn với `BorrowDetailID` của `S005`, và phiếu `PM014` vẫn còn `S006` chưa trả!

---

## 5. Câu hỏi giảng viên hay hỏi ở file này
1. **Nếu độc giả trả trễ mà trả thành 2 đợt thì tiền phạt lưu thế nào?**
   - *Trả lời:* Bảng `Fines` có khóa ngoại `BorrowDetailID` trỏ tới từng dòng chi tiết sách. Mỗi lần trả trễ cuốn nào sẽ lưu 1 bản ghi phạt tương ứng với `BorrowDetailID` đó và số tiền phạt của đợt trả đó.
2. **Muốn đổi mức phạt từ 2.000 đ/ngày sang 5.000 đ/ngày thì sửa ở đâu?**
   - *Trả lời:* Đổi duy nhất hằng số `private const decimal PhiPhatMoiNgay = 2000m;` ở dòng 9.
