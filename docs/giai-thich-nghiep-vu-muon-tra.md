# Giải thích Logic Xử lý Nghiệp vụ — Phân hệ Mượn / Trả / Phí phạt (Thành viên 3)

Tài liệu này mô tả luồng xử lý, quy tắc ràng buộc dữ liệu, các truy vấn LINQ và cách tổ chức code cho 3 màn hình thuộc phân hệ Mượn – Trả sách trong dự án **Quản lý thư viện**:

- **Lập phiếu mượn**: `GUI/ucLapPhieuMuon.cs`
- **Trả sách & Tính phí phạt**: `GUI/ucTraSach.cs`
- **Danh sách phiếu & Chi tiết phiếu**: `GUI/ucDanhSachPhieu.cs`

---

## 1. Các bảng SQL tham gia

| Bảng | Vai trò trong phân hệ |
|---|---|
| `BorrowRecords` | Lưu thông tin chung của phiếu mượn (`BorrowID`, `ReaderID`, `UserID`, `BorrowDate`, `DueDate`, `Status`). |
| `BorrowDetails` | Lưu từng đầu sách trong phiếu, số lượng mượn (`Quantity`) và số lượng đã trả (`ReturnedQuantity`). Ràng buộc `UNIQUE (BorrowID, BookID)`. |
| `Fines` | Lưu các khoản tiền phạt phát sinh khi trả trễ (`BorrowID`, `Amount`, `Reason`, `FineDate`, `IsPaid`). |
| `Books` | Kiểm tra số lượng còn (`AvailableQuantity`) khi mượn; **trừ** khi lập phiếu và **cộng lại** khi trả sách. |
| `Readers` | Chọn độc giả lập phiếu, thống kê số cuốn đang mượn và tìm kiếm phiếu theo tên/mã thẻ. |
| `Users` | Lưu nhân viên lập phiếu (`UserID`, tạm gán mặc định `UserID = 1` khi chưa bật màn hình đăng nhập). |

---

## 2. Nghiệp vụ 1: Lập phiếu mượn (`ucLapPhieuMuon.cs`)

### Đầu vào & Đầu ra
- **Đầu vào**: Độc giả (`cboDocGia`), danh sách sách & số lượng mượn (`_dsSachChon`), Ngày mượn (`dtpNgayMuon`), Hạn trả (`dtpHanTra`, mặc định = Ngày mượn + 14 ngày).
- **Đầu ra**: 1 bản ghi mới trong `BorrowRecords`, N bản ghi mới trong `BorrowDetails`, và cập nhật giảm `Books.AvailableQuantity`.

### Luồng xử lý

```mermaid
flowchart TD
    A["Chọn độc giả & sách cần mượn"] --> B["Bấm 'Thêm vào phiếu'"]
    B --> C{"Sách đã có trong danh sách tạm?"}
    C -- "Có" --> D["Cộng dồn số lượng mới + cũ"]
    C -- "Chưa" --> E["Lấy số lượng mới"]
    D --> F{"Tổng <= AvailableQuantity?"}
    E --> F
    F -- "Không" --> G["Cảnh báo không đủ sách trong kho"]
    F -- "Có" --> H["Cập nhật bảng tạm & Tổng số cuốn"]
    H --> I["Bấm 'Lập phiếu'"]
    I --> J{"Hợp lệ: có độc giả, có sách, DueDate >= BorrowDate?"}
    J -- "Không" --> K["Hiện cảnh báo lỗi nhập liệu"]
    J -- "Có" --> L["Hỏi xác nhận (Yes/No)"]
    L -- "Yes" --> M["Mở Transaction: Lưu BorrowRecords -> Lưu BorrowDetails -> Trừ AvailableQuantity -> Commit"]
```

### Điểm kỹ thuật quan trọng
1. **Cộng dồn khi chọn trùng sách**: Trong SQL có ràng buộc `UQ_BorrowDetails_Book UNIQUE (BorrowID, BookID)`. Vì vậy nếu người dùng chọn thêm cuốn sách đã nằm sẵn trong `_dsSachChon`, hàm `btnThemSach_Click` sẽ **cộng dồn `Quantity`** thay vì tạo 2 dòng trùng `BookID`.
2. **Dùng Transaction (`db.Database.BeginTransaction()`)**: Việc tạo phiếu, lưu chi tiết và trừ tồn kho phải thành công đồng thời. Nếu có lỗi giữa chừng (mất kết nối, vi phạm ràng buộc `CHECK`), toàn bộ giao dịch sẽ tự rollback, không bao giờ xảy ra tình trạng tạo phiếu mà quên trừ kho.
3. **Kiểm tra tồn kho 2 lần**: Kiểm tra 1 lần lúc bấm *Thêm vào phiếu* và kiểm tra lại trực tiếp trong SQL ngay trước khi lưu ở `btnLapPhieu_Click` để tránh sai lệch dữ liệu.

### Các hàm chính trong `ucLapPhieuMuon.cs`
- `showData()`: Nạp danh sách độc giả (`Readers`) và sách còn kho (`Books.Where(b => b.AvailableQuantity > 0)`).
- `CapNhatThongTinDocGia()`: Dùng LINQ tính tổng số cuốn độc giả đang chọn hiện chưa trả (`Sum(d => d.Quantity - d.ReturnedQuantity)`).
- `btnThemSach_Click()`: Kiểm tra tồn kho và thêm/cộng dồn vào `_dsSachChon`.
- `dgvSachChon_CellContentClick()`: Xử lý nút **Bỏ chọn** để xóa 1 đầu sách khỏi phiếu tạm.
- `btnLapPhieu_Click()`: Kiểm tra dữ liệu, xác nhận và lưu xuống SQL trong Transaction.

---

## 3. Nghiệp vụ 2: Trả sách & Tính phí phạt (`ucTraSach.cs`)

### Bố cục & Đầu vào
- **Tìm kiếm**: Ô `txtTuKhoa` lọc nhanh phiếu chưa trả theo mã phiếu, tên độc giả hoặc mã thẻ.
- **Bảng trên (`dgvPhieuChuaTra`)**: Liệt kê toàn bộ các phiếu có `Status` là `"Đang mượn"` hoặc `"Quá hạn"`.
- **Bảng dưới (`dgvSachTra`)**: Khi chọn 1 phiếu ở bảng trên, tự đổ ra các sách chưa trả hết (`Quantity > ReturnedQuantity`), cho phép tích chọn (`ChonTra`) và chỉnh số lượng trả (`SoLuongTra` — hỗ trợ **trả từng phần**).
- **Khung phải**: Chọn `Ngày trả`, tự tính `Số cuốn trả`, `Tổng phí phạt`, nhập `Lý do phạt` và tích `Đã thanh toán tiền phạt`.

### Công thức tính ngày trễ & tiền phạt
- **Số ngày trễ**:
  $$\text{SoNgayTre} = \max\big(0,\; (\text{NgayTra} - \text{DueDate}).\text{Days}\big)$$
- **Tổng tiền phạt** (đơn giá `PhiPhatMoiNgay = 2.000 đ / ngày / cuốn`):
  $$\text{TongPhiPhat} = \sum (\text{SoLuongTra} \times \text{SoNgayTre} \times 2.000)$$

### Luồng xử lý

```mermaid
flowchart TD
    A["Mở màn Trả sách / Bấm Tìm phiếu"] --> B["Tự chuyển phiếu 'Đang mượn' có DueDate < hôm nay sang 'Quá hạn'"]
    B --> C["Hiển thị danh sách phiếu chưa trả (Bảng trên)"]
    C --> D["Chọn 1 phiếu -> Nạp các sách chưa trả hết (Bảng dưới)"]
    D --> E["Tích chọn sách, chỉnh SL trả hoặc đổi Ngày trả"]
    E --> F["Tự động tính lại Số cuốn trả & Tổng phí phạt"]
    F --> G["Bấm 'Trả sách đã chọn'"]
    G --> H{"Đã chọn sách & 1 <= SL trả <= Còn nợ?"}
    H -- "Không" --> I["Cảnh báo lỗi"]
    H -- "Có" --> J["Hỏi xác nhận (Yes/No)"]
    J -- "Yes" --> K["Mở Transaction"]
    K --> L["Cộng ReturnedQuantity & Cộng lại Books.AvailableQuantity"]
    L --> M{"Tất cả chi tiết trong phiếu đã trả đủ?"}
    M -- "Có" --> N["Đổi BorrowRecords.Status = 'Đã trả'"]
    M -- "Chưa" --> O["Giữ nguyên trạng thái phiếu"]
    N --> P{"TongPhiPhat > 0?"}
    O --> P
    P -- "Có" --> Q["Thêm bản ghi vào bảng Fines (Amount, Reason, FineDate, IsPaid)"]
    P -- "Không" --> R["Commit & Làm mới giao diện"]
    Q --> R
```

### Điểm kỹ thuật quan trọng
- **Cập nhật tức thì khi tích checkbox**: Trong WinForms, `DataGridViewCheckBoxColumn` mặc định chỉ báo thay đổi khi rời ô. Sự kiện `CurrentCellDirtyStateChanged` gọi `CommitEdit(...)` giúp số cuốn trả và tiền phạt nhảy ngay lập tức khi bấm chuột vào ô tích.
- **Bảo vệ tồn kho**: Khi cộng lại kho luôn dùng `Math.Min(sach.Quantity, sach.AvailableQuantity + dong.SoLuongTra)` để không bao giờ vi phạm ràng buộc `CHECK (AvailableQuantity <= Quantity)` của SQL Server.
- **Bắt lỗi nhập sai định dạng**: Sự kiện `dgvSachTra_DataError` chặn lỗi nếu người dùng gõ chữ cái vào cột `SL trả`.

---

## 4. Nghiệp vụ 3: Danh sách phiếu & Chi tiết (`ucDanhSachPhieu.cs`)

- **Tự động cập nhật trạng thái quá hạn**: Mỗi khi tải lại (`showData()`), hệ thống tìm các phiếu đang ở `"Đang mượn"` có `DueDate < DateTime.Today` và tự cập nhật thành `"Quá hạn"` trong SQL.
- **Tìm kiếm & Lọc kết hợp bằng LINQ**:
  - Lọc theo `cboTrangThai` (`Mọi trạng thái`, `Đang mượn`, `Quá hạn`, `Đã trả`, `Đã hủy`).
  - Lọc theo `txtTuKhoa`: nếu nhập số thì khớp `BorrowID`, đồng thời tìm gần đúng theo `Reader.FullName` và `Reader.ReaderCode`.
- **Xem chi tiết phiếu (`HienChiTietPhieuDangChon`)**: Khi bấm chọn một dòng ở `dgvPhieuMuon`, truy vấn `BorrowDetails` (kèm `Book.Title`, `Quantity`, `ReturnedQuantity`, `ConLai = Quantity - ReturnedQuantity`) và tổng tiền phạt từ `Fines` của phiếu đó.

---

## 5. Tổng hợp các tình huống dùng LINQ (phục vụ bảo vệ)

| Loại truy vấn LINQ | Phương thức đã dùng | Vị trí sử dụng |
|---|---|---|
| **Lọc dữ liệu theo điều kiện** | `.Where(...)` | Lọc sách còn kho (`AvailableQuantity > 0`), lọc phiếu quá hạn (`DueDate < DateTime.Today`), lọc phiếu theo trạng thái và từ khóa tìm kiếm. |
| **Sắp xếp dữ liệu** | `.OrderBy(...)`, `.OrderByDescending(...)` | Sắp xếp độc giả theo `ReaderCode`, sắp xếp phiếu chưa trả theo `DueDate` (ưu tiên hạn gần nhất), sắp xếp danh sách phiếu mới nhất lên đầu. |
| **Chuyển đổi dữ liệu hiển thị (Projection)** | `.Select(x => new { ... })` | Chuyển đổi sang đối tượng hiển thị đúng cột `DataGridView` (`ConLai`, `ReaderName`, `StaffName`, `HienThi`). |
| **Truy vấn liên kết nhiều bảng (Join / Include)** | `.Include(...)`, `.ThenInclude(...)` | Nối `BorrowRecords` ↔ `Readers` ↔ `Users`, nối `BorrowDetails` ↔ `Books` để hiển thị tên độc giả, nhân viên lập và tên sách. |
| **Tổng hợp & Kiểm tra tập hợp** | `.Sum(...)`, `.All(...)`, `.FirstOrDefault(...)` | Tính tổng cuốn đang mượn của độc giả, tính tổng tiền phạt theo phiếu (`Fines`), kiểm tra toàn bộ sách trong phiếu đã trả đủ chưa (`.All(...)`). |

---

## 6. Ghi nhớ nhanh khi thầy/cô hỏi lúc bảo vệ

1. **Hỏi: Nếu muốn đổi mức phạt từ 2.000 đ/ngày sang 5.000 đ/ngày thì sửa ở đâu?**
   - Đáp: Sửa hằng số `private const decimal PhiPhatMoiNgay = 2000m;` ở đầu file `GUI/ucTraSach.cs`.
2. **Hỏi: Nếu muốn đổi hạn mượn mặc định từ 14 ngày sang 7 ngày thì sửa ở đâu?**
   - Đáp: Sửa `AddDays(14)` trong `GUI/ucLapPhieuMuon.cs`.
3. **Hỏi: Tại sao phải dùng `BeginTransaction()` khi lập phiếu và trả sách?**
   - Đáp: Vì mỗi thao tác đều ghi vào nhiều bảng cùng lúc (`BorrowRecords`, `BorrowDetails`, `Books`, `Fines`). Transaction đảm bảo hoặc tất cả cùng thành công, hoặc tất cả cùng hoàn tác nếu có lỗi, giữ dữ liệu nhất quán.
4. **Hỏi: Độc giả mượn 2 cuốn cùng một đầu sách nhưng hôm nay mới trả 1 cuốn thì phần mềm xử lý thế nào?**
   - Đáp: Ở bảng dưới màn *Trả sách*, người dùng sửa cột `SL trả` thành `1`. Hệ thống chỉ tăng `ReturnedQuantity` thêm `1`, cộng `1` vào `AvailableQuantity`, và **giữ nguyên trạng thái phiếu** vì vẫn còn 1 cuốn chưa trả. Khi nào trả nốt cuốn còn lại (`All(d => d.ReturnedQuantity >= d.Quantity)`) thì phiếu mới tự chuyển sang `"Đã trả"`.
