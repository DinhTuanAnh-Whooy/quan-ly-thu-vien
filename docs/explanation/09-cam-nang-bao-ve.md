# Cẩm nang bảo vệ bài tập lớn — Quản lý thư viện

> Tài liệu này bám sát **5 gạch đầu dòng** trong mục **IV.2. Yêu cầu bảo vệ** của đề bài `Yeu_cau_bai_tap_lon_Lap_trinh_DotNet_WinForms_LINQ.docx`, gắn đúng tên file, số dòng và dữ liệu mẫu trong dự án.

---

## 1. Kịch bản trình diễn trực tiếp (Demo 5–7 phút)

> **Chuẩn bị trước khi lên bàn bảo vệ:** Chạy lại script `docs/QLthuvien.txt` trong SSMS để dữ liệu mẫu sạch đẹp, mở sẵn Visual Studio (bật sẵn Solution Explorer) và mở sẵn 2–3 sơ đồ trong `docs/diagram/`.

### Luồng demo mượt theo 5 bước:
1. **Quản lý danh mục (Thể loại & Sách):**
   - Mở **Thể loại**: chỉ cột `Số đầu sách` tự đếm bằng LINQ. Thử xóa `TL01` ("Văn học") → app chặn vì đang có sách. Thêm `TL07` ("Lịch sử") rồi xóa `TL07` → xóa được.
   - Mở **Sách**: gõ `"Lập trình"` + chọn thể loại `"Công nghệ"` + chọn sắp xếp `"Còn nhiều nhất"` → bấm **Tìm**. Click 1 cuốn sách → sửa số lượng tăng lên 1 → bấm **Sửa** để thấy cột `Còn / Tổng` tự tăng đúng theo số sách đang mượn.
2. **Quản lý độc giả:**
   - Mở **Độc giả**: lọc trạng thái `"Tạm khóa"` → hiện `DG004` (Đỗ Ngọc Lan). Thử xóa `DG001` (đã có lịch sử mượn) → app chặn và nhắc chuyển sang `"Tạm khóa"`.
3. **Nghiệp vụ Lập phiếu mượn (điểm ăn tiền):**
   - Mở **Lập phiếu mượn**:
     - Chọn `DG004` (đang bị Tạm khóa), chọn sách, bấm **Lập phiếu** → app **chặn** vì thẻ đang tạm khóa.
     - Đổi sang `DG001` (Trần Quốc Bảo), thêm 2 đầu sách (ví dụ `S001` số lượng 1, `S002` số lượng 1). Thử nhập số lượng lớn hơn tồn kho → app cảnh báo không đủ sách.
     - Bấm **Lập phiếu** → báo thành công mã phiếu mới. Quay lại màn **Sách** kiểm tra `AvailableQuantity` của `S001`, `S002` đã tự giảm đúng 1 cuốn.
4. **Nghiệp vụ Trả sách & Tính phạt:**
   - Mở **Trả sách**: bảng trên hiện danh sách phiếu chưa trả. Chọn phiếu `PM014` (hoặc phiếu vừa lập).
   - **Thử trả từng phần & quá hạn:** chỉnh `Ngày trả` vượt quá `Hạn trả` 3 ngày → thấy `Số ngày trễ = 3` và `Tổng phí phạt` tự tính ngay (`số cuốn × 3 × 2.000đ`).
   - Bỏ tích 1 cuốn hoặc giảm `Số lượng trả` rồi bấm **Xác nhận trả sách** → phiếu vẫn còn trong danh sách chưa trả cho đến khi trả đủ hết thì tự chuyển sang `"Đã trả"`.
5. **Tra cứu & Thống kê:**
   - Mở **Danh sách phiếu**: lọc theo `"Đã trả"` / `"Đang mượn"`, bấm vào `PM013` → bảng dưới hiện chi tiết sách và tổng tiền phạt `10,000 đ`.
   - Mở **Thống kê**: bấm **Quý này** (hoặc kéo `Từ ngày` lùi lại 2 tháng để có đủ dữ liệu mẫu), chọn lần lượt `Sách mượn nhiều nhất`, `Lượt mượn theo tháng`, `Phí phạt theo độc giả` → bấm **Thống kê**.

---

## 2. Giải thích kiến trúc, vai trò thành phần & luồng chạy

Khi thầy hỏi *"Chương trình của em tổ chức thế nào, chạy từ đâu?"*, bạn mở sơ đồ `docs/diagram/01-kien-truc-tong-the.html` và trả lời gọn 4 ý:

1. **Điểm khởi chạy:** `Program.cs` gọi `Application.Run(new frmMain())`.
2. **Kiến trúc tách lớp theo thư mục:**
   - **`GUI/` (Giao diện & xử lý sự kiện):**
     - `frmMain.cs`: Form khung chính có menu trái (`pnlMenu`) và vùng nội dung phải (`pnlNoiDung`). Bấm nút menu nào thì `HienThi(...)` giải phóng (`Dispose`) màn hình cũ và nạp `UserControl` mới vào.
     - 7 `UserControl`: `ucSach`, `ucTheLoai`, `ucDocGia`, `ucLapPhieuMuon`, `ucTraSach`, `ucDanhSachPhieu`, `ucThongKe`.
     - `GUI/ThanhPhan/`: các control dùng chung (`BangDuLieu`, `NutBam`, `NutMenu`, `KhungTrang`, `Mau`) để đồng bộ màu xanh lá và giao diện.
   - **`DAL/` (Truy cập dữ liệu):**
     - `DBConnect.cs`: đọc chuỗi kết nối từ `appsettings.json` (không hardcode mật khẩu/tên server trong code), cung cấp `CreateContext()`.
     - `ThuVienDbContext.cs`: lớp `DbContext` của EF Core, ánh xạ 7 `DbSet<T>` tới 7 bảng SQL và cấu hình `UNIQUE`, `ForeignKey`, `OnDelete(DeleteBehavior.NoAction)` trong `OnModelCreating`.
   - **`Models/` (Thực thể dữ liệu):** 7 class C# (`Category`, `Book`, `Reader`, `User`, `BorrowRecord`, `BorrowDetail`, `Fine`) khớp 1-1 với 7 bảng trong SQL Server.
3. **Luồng đi của dữ liệu (1 vòng khép kín):**
   `Người dùng thao tác trên UserControl` → `Code sự kiện mở using (var db = DBConnect.CreateContext())` → `Viết truy vấn LINQ qua ThuVienDbContext` → `EF Core dịch LINQ sang SQL gửi tới SQL Server` → `Trả kết quả về List/Object` → `Gán vào DataGridView / ComboBox / Label` → `Đóng kết nối tự động khi hết khối using`.

---

## 3. Giải thích cơ sở dữ liệu (7 bảng, Khóa chính, Khóa ngoại & Quan hệ)

Mở sơ đồ `docs/diagram/06-erd-co-so-du-lieu.html` và nhớ nhanh bảng tóm tắt này:

| Bảng | Khóa chính (PK) | Khóa ngoại (FK) | Ràng buộc quan trọng | Vai trò |
| :--- | :--- | :--- | :--- | :--- |
| **Categories** | `CategoryID` | — | `CategoryCode`, `CategoryName` (`UNIQUE`) | Danh mục thể loại |
| **Books** | `BookID` | `CategoryID → Categories` | `BookCode` (`UNIQUE`), `0 <= AvailableQuantity <= Quantity` | Danh mục sách & tồn kho |
| **Readers** | `ReaderID` | — | `ReaderCode` (`UNIQUE`), `ReaderStatus IN ('Đang hoạt động', 'Tạm khóa')` | Hồ sơ độc giả & hạn thẻ |
| **Users** | `UserID` | — | `Username` (`UNIQUE`) | Nhân viên lập phiếu |
| **BorrowRecords** | `BorrowID` | `ReaderID → Readers`, `UserID → Users` | `BorrowCode` (`UNIQUE`), `DueDate >= BorrowDate`, `Status` 4 giá trị | Thông tin chung phiếu mượn |
| **BorrowDetails** | `BorrowDetailID` | `BorrowID → BorrowRecords`, `BookID → Books` | `UNIQUE(BorrowID, BookID)`, `0 <= ReturnedQuantity <= Quantity` | Chi tiết từng đầu sách trong phiếu |
| **Fines** | `FineID` | `BorrowDetailID → BorrowDetails` | `Amount >= 0` | Ghi nhận tiền phạt trả muộn |

### 3 câu hỏi CSDL thầy hay hỏi nhất:
- **Tại sao tách `BorrowRecords` và `BorrowDetails`?**
  → Vì quan hệ giữa **Phiếu mượn** và **Sách** là **nhiều–nhiều (N–N)** (1 phiếu mượn nhiều sách, 1 sách được mượn ở nhiều phiếu). Tách bảng trung gian `BorrowDetails` chuyển thành hai quan hệ **1–N**, đồng thời lưu được số lượng mượn (`Quantity`), số lượng đã trả (`ReturnedQuantity`) và ngày trả riêng của từng cuốn.
- **Tại sao `Fines` nối với `BorrowDetails` mà không nối với `BorrowRecords`?**
  → Vì một phiếu có thể mượn 3 đầu sách và độc giả **trả từng phần** vào các ngày khác nhau (cuốn 1 trả đúng hạn, cuốn 2 trả muộn 5 ngày). Nối vào `BorrowDetailID` giúp ghi nhận chính xác khoản phạt của từng đầu sách trả muộn.
- **Tại sao tất cả khóa ngoại đều để `NO ACTION` (không dùng `CASCADE DELETE`)?**
  → Để tránh xóa nhầm 1 thể loại hay 1 độc giả làm mất dây chuyền toàn bộ sách hoặc lịch sử mượn trả. Ứng dụng chủ động kiểm tra bằng LINQ `.Any(...)` trước khi xóa và báo thông báo rõ ràng.

---

## 4. Bản đồ 5 nhóm truy vấn LINQ bắt buộc (mở đúng file để chỉ thầy)

Đề bài yêu cầu ít nhất **5 tình huống LINQ thực tế**. Khi thầy hỏi *"Em dùng LINQ ở đâu, chỉ cho thầy xem"*, bạn mở thẳng các vị trí sau:

| Yêu cầu LINQ (mục II.4) | File & Dòng | Đoạn code tiêu biểu & Giải thích ngắn |
| :--- | :--- | :--- |
| **1. Lọc theo điều kiện (`Where`)** | `GUI/ucSach.cs` (dòng 258–293)<br>`GUI/ucDanhSachPhieu.cs` (dòng 77–93) | Dùng `AsQueryable()` ghép nhiều điều kiện `.Where(...)` động (từ khóa, thể loại, tình trạng / trạng thái), chỉ gửi 1 câu SQL khi gọi `.ToList()`. |
| **2. Sắp xếp (`OrderBy` / `OrderByDescending`)** | `GUI/ucSach.cs` (dòng 297–304)<br>`GUI/ucTraSach.cs` (dòng 107) | Sắp xếp sách theo tên A→Z, Z→A, năm XB mới nhất, còn nhiều nhất; sắp xếp phiếu chưa trả theo `DueDate` tăng dần (phiếu sắp/đã quá hạn lên đầu). |
| **3. Chuyển đổi hiển thị — Projection (`Select`)** | `GUI/ucSach.cs` (dòng 49–59)<br>`GUI/ucDocGia.cs` (dòng 83–97) | Dùng `.Select(b => new { ... })` chỉ lấy đúng cột cần hiển thị, tính thêm `ConTong = $"{AvailableQuantity} / {Quantity}"`, `TinhTrang`, và cột `DangMuon`. |
| **4. Truy vấn liên quan >= 2 bảng (`Include` / `join`)** | `GUI/ucDanhSachPhieu.cs` (dòng 145–158)<br>`GUI/ucThongKe.cs` (dòng 452–460) | Nối **4 bảng**: `BorrowDetails` + `BorrowRecords` + `Books` + `Fines` (dùng `.Include`) và `Fines` join `BorrowDetails` join `BorrowRecords` join `Readers` (dùng Query Syntax `join`). |
| **5. Nhóm & tổng hợp (`GroupBy`, `Sum`, `Count`, `Take`)** | `GUI/ucThongKe.cs` (dòng 169–184, 420–431, 463–474) | `GroupBy` theo tên sách / `{Year, Month}` / `{ReaderID, FullName}` kết hợp `.Sum(...)`, `.Count()`, `.OrderByDescending(...)`, `.Take(10)`. |

---

## 5. Thực hành: 8 yêu cầu "sửa code trực tiếp tại chỗ" thầy hay ra

Mục cuối của đề bài ghi rõ: *"Có thể được yêu cầu điều chỉnh điều kiện truy vấn hoặc thao tác trực tiếp để kiểm tra khả năng hiểu chương trình."* Dưới đây là 8 đề sửa nhanh hay gặp nhất (mỗi bài sửa 1–5 dòng):

### Bài 1: Đổi mức phạt từ `2.000đ/ngày` sang `5.000đ/ngày`
- **File:** `GUI/ucTraSach.cs` (dòng 9)
- **Sửa:**
  ```csharp
  private const decimal PhiPhatMoiNgay = 5000m;
  ```

### Bài 2: Đổi hạn mượn mặc định từ `14 ngày` sang `7 ngày`
- **File:** `GUI/ucLapPhieuMuon.cs` (dòng 26, 157, 402)
- **Sửa:** Đổi `AddDays(14)` thành `AddDays(7)` ở cả 3 chỗ.

### Bài 3: Đổi thống kê "Sách mượn nhiều nhất" từ Top 10 thành Top 5
- **File:** `GUI/ucThongKe.cs` (dòng 183)
- **Sửa:** Đổi `.Take(10)` thành `.Take(5)`.

### Bài 4: Đổi ngưỡng "Sắp hết sách" từ `<= 2` sang `<= 5`
- **File:** `GUI/ucSach.cs` (dòng 58, 284, 289, 316)
- **Sửa:** Đổi số `2` thành `5` ở cả điều kiện hiển thị `TinhTrang` và điều kiện lọc `cboLocTinhTrang`.

### Bài 5: Bổ sung tìm kiếm sách theo **Nhà xuất bản** (`Publisher`)
- **File:** `GUI/ucSach.cs` (dòng 265–267)
- **Sửa:**
  ```csharp
  query = query.Where(b =>
      b.Title.Contains(tuKhoa) ||
      b.Author.Contains(tuKhoa) ||
      (b.Publisher != null && b.Publisher.Contains(tuKhoa)));
  ```
  *(Nhớ kiểm tra `b.Publisher != null` vì cột `Publisher` cho phép `NULL`.)*

### Bài 6: Chặn độc giả không được mượn quá **5 cuốn** cùng lúc
- **File:** `GUI/ucLapPhieuMuon.cs` (trong `btnLapPhieu_Click`, ngay sau đoạn kiểm tra hạn thẻ dòng 332)
- **Thêm:**
  ```csharp
  int dangMuon = db.BorrowDetails
      .Where(d => d.BorrowRecord != null
               && d.BorrowRecord.ReaderID == readerId
               && (d.BorrowRecord.Status == "Đang mượn" || d.BorrowRecord.Status == "Quá hạn"))
      .Sum(d => (int?)(d.Quantity - d.ReturnedQuantity)) ?? 0;

  if (dangMuon + _dsSachChon.Sum(x => x.Quantity) > 5)
  {
      MessageBox.Show($"Độc giả đang mượn {dangMuon} cuốn, tổng mượn không được vượt quá 5 cuốn!");
      return;
  }
  ```

### Bài 7: Thống kê tiền phạt tính **tất cả khoản phạt** (kể cả chưa thanh toán)
- **File:** `GUI/ucThongKe.cs` (dòng 462)
- **Sửa:** Xóa dòng `&& f.IsPaid` trong câu `where` của `ThongKeTienPhat`.

### Bài 8: Sửa lỗi lọc "Độc giả mượn nhiều nhất" để tính cả phiếu đã trả
- **File:** `GUI/ucThongKe.cs` (dòng 240)
- **Sửa:** Đổi `r.Status != "Đã trả"` thành `r.Status != "Đã hủy"`.

---

## 6. Checklist 5 phút trước giờ bảo vệ

- [ ] SQL Server Express đang chạy (`MSSQL$SQLEXPRESS` = Running) và đã chạy lại `QLthuvien.txt`.
- [ ] `dotnet build` không có lỗi; chạy thử app bấm qua đủ 7 mục menu.
- [ ] Nhớ rõ vị trí 5 ví dụ LINQ ở Mục 4 để mở đúng file ngay khi thầy hỏi.
- [ ] Chuẩn bị sẵn hồ sơ nộp đủ 4 thành phần: Mã nguồn (`.sln`/`.csproj`), thư mục `Release/Publish`, file `QLthuvien.sql`, và Tài liệu đặc tả (10–15 trang A4).
