# Giải thích chi tiết: `GUI/ucLapPhieuMuon.cs` (Lập phiếu mượn)

> **Nhiệm vụ của file này:** Cho phép nhân viên thư viện chọn 1 độc giả, chọn 1 hoặc nhiều đầu sách (kèm số lượng mỗi đầu sách) đưa vào **giỏ tạm**, sau đó bấm **Lập phiếu** để lưu vào SQL Server (`BorrowRecords`, `BorrowDetails`) và **tự động trừ tồn kho** (`Books.AvailableQuantity`).

---

## 1. Luồng chạy tổng thể từ lúc mở màn hình đến khi lập phiếu xong

1. Mở màn hình → `ucLapPhieuMuon_Load` → gọi **`showData()`** để đổ danh sách Độc giả vào `cboDocGia` và danh sách Sách còn kho vào `cboSach`.
2. Chọn độc giả khác → `cboDocGia_SelectedIndexChanged` → gọi **`CapNhatThongTinDocGia()`** để hiện SĐT và tổng số cuốn độc giả đó đang mượn.
3. Chọn sách + số lượng rồi bấm **Thêm vào phiếu** → **`btnThemSach_Click()`** kiểm tra tồn kho và thêm (hoặc cộng dồn) vào danh sách tạm `_dsSachChon` → hiển thị lên bảng `dgvSachChon`.
4. Nếu chọn nhầm sách → bấm nút **Bỏ chọn** trên dòng bảng → **`dgvSachChon_CellContentClick()`** xóa khỏi `_dsSachChon`.
5. Bấm **Lập phiếu** → **`btnLapPhieu_Click()`** kiểm tra hợp lệ (thẻ hoạt động, chưa hết hạn, còn đủ kho) → hỏi xác nhận → lưu phiếu + chi tiết + trừ kho trong 1 lần `db.SaveChanges()`.

---

## 2. Giải thích các biến và lớp phụ ở đầu file

```csharp
private const int DefaultUserId = 1;
private List<SachChonItem> _dsSachChon = new List<SachChonItem>();
```
- **`DefaultUserId = 1`**: Trong bảng `BorrowRecords`, cột `UserID` có ràng buộc `NOT NULL` trỏ tới bảng `Users`. Vì nhóm bỏ màn hình đăng nhập nên gán mặc định `1` (tài khoản `admin` đã có sẵn trong SQL).
- **`_dsSachChon`**: Giống như **"giỏ hàng tạm"** nằm trên RAM. Người dùng bấm *Thêm vào phiếu* mới chỉ bỏ vào `_dsSachChon` (chưa lưu xuống SQL). Chỉ khi bấm *Lập phiếu* thì toàn bộ `_dsSachChon` mới được ghi xuống database một lượt.
- **`private class SachChonItem`**: Một lớp nhỏ chỉ dùng nội bộ để mô tả 1 dòng trong bảng `dgvSachChon` gồm đúng 5 cột: `BookID`, `BookCode`, `Title`, `Quantity`, `DueDate`.
  - *Lưu ý:* Tên các thuộc tính (`BookCode`, `Title`, `Quantity`, `DueDate`) khớp y hệt thuộc tính `DataPropertyName` của các cột trong `ucLapPhieuMuon.Designer.cs` nên `DataGridView` tự đổ dữ liệu đúng cột.

---

## 3. Giải thích từng hàm từ trên xuống dưới

### 3.1. Constructor `ucLapPhieuMuon()` và `ucLapPhieuMuon_Load`
- Đặt mặc định ngày mượn là hôm nay (`DateTime.Today`) và hạn trả sau 14 ngày (`DateTime.Today.AddDays(14)`).
- Gắn các sự kiện (`+=`) cho từng nút bấm, combobox, datepicker và bảng.
- Trong `ucLapPhieuMuon_Load`:
  ```csharp
  if (!DesignMode)
  {
      showData();
  }
  ```
  - **Tại sao phải có `if (!DesignMode)`?** Khi bạn double-click mở file trong Visual Studio để kéo thả giao diện (Designer), `DesignMode` bằng `true`. Nếu không chặn dòng này, Visual Studio sẽ cố kết nối SQL Server ngay lúc thiết kế và dễ báo lỗi trắng màn hình Designer.

### 3.2. Hàm `showData()`
- **Nạp `cboDocGia`**:
  ```csharp
  var dsDocGia = db.Readers
      .OrderBy(r => r.ReaderCode)
      .Select(r => new
      {
          r.ReaderID,
          HienThi = $"{r.ReaderCode} · {r.FullName}"
      })
      .ToList();

  cboDocGia.DataSource = dsDocGia;
  cboDocGia.DisplayMember = "HienThi";
  cboDocGia.ValueMember = "ReaderID";
  ```
  - **Hiểu `DisplayMember` và `ValueMember`:** Trên màn hình người dùng thấy chữ đẹp `DG001 · Trần Quốc Bảo` (`DisplayMember`), nhưng khi code lấy `cboDocGia.SelectedValue` thì nhận về con số `ReaderID = 1` (`ValueMember`) để lưu khóa ngoại vào SQL.
- **Nạp `cboSach`**:
  - Dùng `.Where(b => b.AvailableQuantity > 0)` để **chỉ hiện những đầu sách còn ít nhất 1 cuốn trong kho** (sách đã hết không hiện lên để tránh mượn nhầm).
- Cuối hàm gọi `CapNhatThongTinDocGia()` và `CapNhatBangSachChon()`.

### 3.3. Hàm `CapNhatThongTinDocGia()`
- Kiểm tra `cboDocGia.SelectedValue` có phải số `int` hợp lệ không (`int.TryParse`).
  - *Tại sao phải `TryParse`?* Lúc `ComboBox` đang nạp dữ liệu lần đầu, sự kiện `SelectedIndexChanged` có thể bắn sớm khi `SelectedValue` chưa phải là `int` — dùng `TryParse` giúp chương trình không bao giờ bị crash.
- Tìm độc giả bằng `db.Readers.FirstOrDefault(r => r.ReaderID == readerId)` để lấy `Phone`.
- Tính tổng số cuốn đang mượn:
  ```csharp
  var chiTietDangMuon = db.BorrowDetails
      .Where(d => d.BorrowRecord != null
               && d.BorrowRecord.ReaderID == readerId
               && (d.BorrowRecord.Status == "Đang mượn" || d.BorrowRecord.Status == "Quá hạn"))
      .ToList();

  int dangMuon = chiTietDangMuon.Sum(d => d.Quantity - d.ReturnedQuantity);
  ```
  - Giải thích: lấy tất cả các dòng sách thuộc những phiếu chưa trả của độc giả đó, rồi cộng hiệu `(Số lượng mượn - Số lượng đã trả)` của từng dòng.

### 3.4. Hàm `CapNhatBangSachChon()`
```csharp
dgvSachChon.AutoGenerateColumns = false;
dgvSachChon.DataSource = null;
dgvSachChon.DataSource = _dsSachChon.ToList();
```
- **Tại sao phải gán `DataSource = null;` trước khi gán lại?**
  - Vì `DataGridView` trong WinForms không tự biết một `List<T>` vừa bị thêm/xóa phần tử. Gán về `null` rồi gán danh sách mới ép bảng vẽ lại ngay lập tức.
- `AutoGenerateColumns = false`: bắt buộc bảng chỉ dùng đúng 5 cột mình đã vẽ sẵn trong Designer, không tự đẻ thêm cột thừa (`BookID`).

### 3.5. Hàm `btnThemSach_Click()` — Thêm sách vào giỏ tạm
Làm tuần tự 4 bước:
1. Kiểm tra đã chọn sách và số lượng > 0 chưa.
2. Truy vấn `db.Books.FirstOrDefault(b => b.BookID == bookId)` để lấy số lượng còn (`AvailableQuantity`) mới nhất từ SQL.
3. **Xử lý chọn trùng sách**: tìm xem sách này đã có trong `_dsSachChon` chưa (`var daCo = _dsSachChon.FirstOrDefault(x => x.BookID == bookId)`).
   - Tính `tongSauKhiThem = soLuongCu + soLuongThem`.
   - Nếu `tongSauKhiThem > sach.AvailableQuantity` → báo cảnh báo không đủ kho và `return`.
   - Nếu đã có → **cộng dồn `daCo.Quantity = tongSauKhiThem`** (rất quan trọng để tránh vi phạm ràng buộc `UNIQUE (BorrowID, BookID)` trong SQL!).
   - Nếu chưa có → `Add` một `SachChonItem` mới vào `_dsSachChon`.
4. Đặt lại `numSoLuongMuon.Value = 1` và gọi `CapNhatBangSachChon()`.

### 3.6. Hàm `dgvSachChon_CellContentClick()` — Nút "Bỏ chọn"
- `if (e.RowIndex < 0 || e.ColumnIndex != colBoChon.Index) return;`: bỏ qua nếu bấm vào tiêu đề bảng (`RowIndex < 0`) hoặc bấm vào các cột khác không phải cột nút **Bỏ chọn**.
- Lấy `BookCode` của dòng vừa bấm, gọi `_dsSachChon.RemoveAll(x => x.BookCode == bookCode);` để xóa khỏi giỏ tạm và vẽ lại bảng.

### 3.7. Hàm `TaoMaPhieuMoi(ThuVienDbContext db)`
- Tìm `BorrowID` lớn nhất trong bảng `BorrowRecords` rồi cộng 1, ghép thành chuỗi `"PM" + soMoi.ToString("000")` (ví dụ `18` → `"PM018"`).
- Vòng lặp `while (db.BorrowRecords.Any(p => p.BorrowCode == ma))` đảm bảo nếu mã đó lỡ tồn tại rồi thì tăng tiếp cho đến khi chắc chắn không trùng (`UNIQUE`).

### 3.8. Hàm `btnLapPhieu_Click()` — Lưu xuống SQL Server
Kiểm tra kỹ 5 điều kiện trước khi lưu:
1. Đã chọn độc giả, giỏ tạm có ít nhất 1 sách, `dtpHanTra >= dtpNgayMuon` (khớp `CK_BorrowRecords_Dates`).
2. Trạng thái thẻ độc giả phải là `"Đang hoạt động"` (chặn nếu `"Tạm khóa"`).
3. Hạn thẻ (`CardExpiryDate`) chưa hết hạn so với hôm nay.
4. Hiện hộp thoại `MessageBox.Show(..., YesNo)` hỏi xác nhận.
5. Kiểm tra lại tồn kho thực tế trong DB của từng sách trong giỏ.

Sau khi qua hết 5 bước kiểm tra:
```csharp
var phieu = new BorrowRecord { ... };

foreach (var item in _dsSachChon)
{
    phieu.BorrowDetails.Add(new BorrowDetail
    {
        BookID = item.BookID,
        Quantity = item.Quantity,
        ReturnedQuantity = 0,
        ReturnDate = null
    });

    var sach = db.Books.First(b => b.BookID == item.BookID);
    sach.AvailableQuantity = sach.AvailableQuantity - item.Quantity;
}

db.BorrowRecords.Add(phieu);
db.SaveChanges();
```
- **Tại sao chỉ cần 1 lần `db.SaveChanges()` mà lưu được cả 3 bảng?**
  - EF Core theo dõi mọi thay đổi: `phieu` mới, danh sách `phieu.BorrowDetails` gắn trong `phieu`, và các đối tượng `sach` bị giảm `AvailableQuantity`. Khi gọi `db.SaveChanges()`, EF Core tự mở transaction, chạy `INSERT BorrowRecords` → lấy `BorrowID` vừa sinh → chạy `INSERT BorrowDetails` → chạy `UPDATE Books` → chốt (commit) cùng lúc.
- Cuối cùng: báo thành công kèm mã phiếu (`PM018`), xóa sạch `_dsSachChon`, gọi `showData()` để số lượng còn trong dropdown cập nhật ngay.

---

## 4. Ví dụ chạy thử bằng tay
Giả sử độc giả `DG001 (Trần Quốc Bảo)` muốn mượn 1 cuốn `S001 (Dế Mèn, còn 4)` và 2 cuốn `S007 (C# cơ bản, còn 10)`:
1. Chọn `DG001` → hiện SĐT `0912345678`, Đang mượn `0 cuốn`.
2. Chọn `S001`, SL `1` → bấm **Thêm vào phiếu** → `_dsSachChon` có 1 dòng (`S001`, SL `1`).
3. Chọn `S007`, SL `2` → bấm **Thêm vào phiếu** → `_dsSachChon` có 2 dòng, `txtSoCuon = 3`.
4. Bấm **Lập phiếu** → xác nhận **Yes** → SQL tạo phiếu `PM018`, tạo 2 dòng trong `BorrowDetails`, `S001` còn `3`, `S007` còn `8`.

---

## 5. Câu hỏi giảng viên hay hỏi ở file này
1. **Nếu người dùng bấm "Thêm vào phiếu" 2 lần cho cùng 1 cuốn sách thì sao?**
   - *Trả lời:* Code kiểm tra `var daCo = _dsSachChon.FirstOrDefault(x => x.BookID == bookId);`, nếu có rồi thì cộng dồn `Quantity` và kiểm tra tổng không vượt quá `AvailableQuantity`, tránh vi phạm ràng buộc `UNIQUE (BorrowID, BookID)`.
2. **Nếu thầy muốn đổi hạn mượn mặc định từ 14 ngày thành 7 ngày thì sửa ở đâu?**
   - *Trả lời:* Đổi `AddDays(14)` thành `AddDays(7)` ở constructor, hàm `dtpNgayMuon_ValueChanged` và `btnLamMoi_Click`.
