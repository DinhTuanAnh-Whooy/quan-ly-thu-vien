# Giải thích chi tiết: `GUI/ucTheLoai.cs` (Quản lý thể loại)

> **Nhiệm vụ của file này:** Quản lý danh mục thể loại sách trong bảng `Categories` (phần việc Thành viên 1): hiển thị danh sách thể loại kèm số đầu sách thuộc mỗi thể loại, thêm mới (tự sinh mã `TL01`..`TL99`, chặn trùng tên), sửa thông tin (chặn trùng tên với thể loại khác), và xóa an toàn (chặn xóa thể loại đang có sách).

---

## 1. Luồng chạy tổng thể

1. Mở màn hình → sự kiện `Load` gọi **`showData()`** → nạp danh sách thể loại kèm số đầu sách (`SoDauSach`) lên bảng `dgvTheLoai`.
2. Người dùng click 1 dòng trên `dgvTheLoai` → **`dgvTheLoai_CellClick`** đọc `CategoryCode`, truy vấn DB và đổ `Mã thể loại`, `Tên thể loại`, `Mô tả` lên form bên phải.
3. Người dùng bấm các nút CRUD bên phải:
   - **Thêm** (`btnThem_Click`): kiểm tra rỗng & trùng tên → tự sinh mã `TL01`..`TL99` chưa dùng → lưu vào `Categories`.
   - **Sửa** (`btnSua_Click`): kiểm tra đã chọn & tên không trùng với thể loại **khác** → cập nhật `CategoryName` và `Description`.
   - **Xóa** (`btnXoa_Click`): xác nhận `Yes/No` → kiểm tra còn sách nào thuộc thể loại này không → nếu không mới xóa và xóa trắng form.
   - **Làm mới** (`btnLamMoi_Click`): xóa trắng 3 ô nhập, bỏ chọn dòng và gọi lại `showData()`.

---

## 2. Giải thích từng hàm từ trên xuống dưới

### 2.1. Constructor `ucTheLoai()`
```csharp
public ucTheLoai()
{
    InitializeComponent();
    dgvTheLoai.CellClick += dgvTheLoai_CellClick;

    Load += (_, _) => { if (!DesignMode) showData(); };
}
```
- Gắn sự kiện click dòng trên bảng (`dgvTheLoai_CellClick`).
- Khi màn hình load xong (và không phải đang mở trong Visual Studio Designer) thì gọi `showData()` để nạp dữ liệu ngay.
- Các nút `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` đã được nối sự kiện `Click` trong `ucTheLoai.Designer.cs`.

---

### 2.2. Hàm `showData()` — Hiển thị thể loại & đếm số đầu sách bằng LINQ
```csharp
var dsTheLoai = db.Categories
    .OrderBy(c => c.CategoryCode)
    .Select(c => new
    {
        c.CategoryCode,
        c.CategoryName,
        c.Description,
        SoDauSach = c.Books.Count()
    })
    .ToList();
```
- **Điểm hay ở đây là `SoDauSach = c.Books.Count()`:**
  - Nhờ có navigation property `ICollection<Book> Books` trong `Models/Category.cs`, ta không cần viết `GroupJoin` thủ công hay vòng lặp query từng thể loại.
  - EF Core tự dịch `c.Books.Count()` thành 1 câu subquery `SELECT COUNT(*) FROM Books WHERE Books.CategoryID = c.CategoryID` ngay trong câu `SELECT` chính — chạy nhanh chỉ với **1 truy vấn SQL duy nhất**.
- Đổ kết quả lên `dgvTheLoai` (`AutoGenerateColumns = false`) và cập nhật `lblTrangThai`.

---

### 2.3. Hàm `dgvTheLoai_CellClick()` — Chọn dòng để xem/sửa/xóa
```csharp
if (e.RowIndex < 0)
    return;

string maTheLoai = dgvTheLoai.Rows[e.RowIndex]
    .Cells["colMaTheLoai"].Value?.ToString() ?? "";
```
- Bỏ qua nếu bấm vào tiêu đề cột (`e.RowIndex < 0`).
- Lấy `CategoryCode` từ ô `"colMaTheLoai"`, truy vấn `db.Categories.FirstOrDefault(c => c.CategoryCode == maTheLoai)`.
- Đổ `CategoryCode`, `CategoryName`, `Description` (nếu `null` thì đổi thành `""` bằng toán tử `??`) lên 3 ô `TextBox`.
- Có bọc `try/catch` nên nếu lỗi kết nối DB vẫn báo gọn qua `MessageBox`.

---

### 2.4. Hàm `btnThem_Click()` — Thêm thể loại & sinh mã `TL01..TL99`
1. **Kiểm tra rỗng**: nếu `txtTenTheLoai` trống thì báo lỗi và đưa con trỏ về (`Focus()`).
2. **Kiểm tra trùng tên**:
   ```csharp
   bool daTonTai = db.Categories
       .Any(c => c.CategoryName == tenTheLoai);
   ```
   - Bảng `Categories` trong SQL có ràng buộc `UNIQUE` cho cột `CategoryName`. Kiểm tra trước bằng `.Any(...)` giúp báo tiếng Việt rõ ràng thay vì để SQL ném `DbUpdateException`.
3. **Sinh mã tự động tìm chỗ trống từ `TL01` đến `TL99`**:
   ```csharp
   int soThuTu = 1;
   string maTheLoai = "TL" + soThuTu.ToString("D2");

   while (db.Categories.Any(c => c.CategoryCode == maTheLoai))
   {
       soThuTu++;
       if (soThuTu > 99)
       {
           MessageBox.Show("Đã đạt giới hạn 99 thể loại!");
           return;
       }
       maTheLoai = "TL" + soThuTu.ToString("D2");
   }
   ```
   - `ToString("D2")` định dạng 2 chữ số (`1` → `"01"` → `"TL01"`).
   - Vì chạy từ `1` trở lên, nếu trước đó từng xóa `TL03` thì lần thêm tiếp theo sẽ tự tái sử dụng lại mã `TL03`.
   - Có chốt chặn `soThuTu > 99` để tránh vòng lặp vượt quá chuẩn 2 chữ số.
4. **Lưu vào DB**: tạo `Models.Category`, `db.Categories.Add(theLoai)`, `db.SaveChanges()`, báo thành công và gọi `showData()`.

---

### 2.5. Hàm `btnSua_Click()` — Sửa thể loại (chú ý kiểm tra trùng tên)
```csharp
bool tenBiTrung = db.Categories.Any(c =>
    c.CategoryName == tenTheLoai &&
    c.CategoryID != theLoai.CategoryID);
```
- **Tại sao phải có điều kiện `&& c.CategoryID != theLoai.CategoryID`?**
  - Giả sử người dùng chọn thể loại `TL01` ("Văn học"), chỉ muốn sửa lại phần **Mô tả** còn **Tên thể loại** vẫn giữ nguyên `"Văn học"`.
  - Nếu chỉ kiểm tra `c.CategoryName == tenTheLoai`, DB sẽ tìm thấy chính dòng `TL01` và báo nhầm *"Tên thể loại đã được sử dụng!"*.
  - Thêm `c.CategoryID != theLoai.CategoryID` nghĩa là: *"chỉ báo trùng nếu có **thể loại khác** đang dùng tên này"*.
- Sau đó gán lại `CategoryName`, `Description` (rỗng → `null`) và gọi `db.SaveChanges()`.

---

### 2.6. Hàm `btnXoa_Click()` — Xóa thể loại an toàn
```csharp
bool coSach = db.Books
    .Any(b => b.CategoryID == theLoai.CategoryID);

if (coSach)
{
    MessageBox.Show(
        "Không thể xóa thể loại đang có sách!\n" +
        "Vui lòng chuyển hoặc xóa các sách thuộc thể loại này trước.", ...);
    return;
}
```
- Trong SQL Server, `Books.CategoryID` là khóa ngoại `NOT NULL` trỏ về `Categories.CategoryID` (`ON DELETE NO ACTION`).
- Vì vậy bắt buộc phải kiểm tra `db.Books.Any(b => b.CategoryID == theLoai.CategoryID)` trước khi `Remove(theLoai)`.
- Xóa xong thì dọn sạch 3 ô `txtMaTheLoai`, `txtTenTheLoai`, `txtMoTa`, bỏ chọn bảng và gọi `showData()`.

---

## 3. Ví dụ chạy tay: Thêm rồi xóa 1 thể loại

1. Trong DB hiện có 6 thể loại `TL01` → `TL06`.
2. Nhập tên `"Lịch sử"`, mô tả `"Sách lịch sử Việt Nam & Thế giới"`, bấm **Thêm**:
   - Kiểm tra `"Lịch sử"` chưa tồn tại.
   - Vòng lặp thử `TL01..TL06` đều đã có → chọn `TL07`.
   - Lưu `TL07` vào bảng `Categories`. Cột `Số đầu sách` trên bảng hiện `0`.
3. Click lại dòng `TL07`, bấm **Xóa** → xác nhận `Yes`:
   - Kiểm tra `db.Books.Any(b => b.CategoryID == id_TL07)` → `false` (chưa có sách nào).
   - Xóa thành công, xóa trắng form và tải lại bảng.
4. Nếu thử click `TL01` ("Văn học", đang có 3 đầu sách) rồi bấm **Xóa** → `coSach == true` → hiện cảnh báo và **không xóa**.

---

## 4. Câu hỏi hay gặp khi bảo vệ

- **Hỏi: Số đầu sách trong bảng thể loại có lưu sẵn một cột trong SQL không?**
  - **Đáp:** Không cần lưu cột dư thừa (tránh lỗi đồng bộ khi thêm/xóa sách). Code tính động trực tiếp bằng LINQ `SoDauSach = c.Books.Count()` mỗi lần hiển thị.
- **Hỏi: Vì sao khi sửa thể loại phải thêm điều kiện `c.CategoryID != theLoai.CategoryID`?**
  - **Đáp:** Để khi người dùng chỉ sửa mô tả mà giữ nguyên tên thể loại, hệ thống không tự báo trùng với chính bản ghi đang sửa.
- **Hỏi: Tại sao `txtMaTheLoai` để `ReadOnly = true`?**
  - **Đáp:** Vì mã thể loại (`TL01`, `TL02`...) được hệ thống tự sinh để đảm bảo đúng định dạng và không bị người dùng sửa nhầm mã khi cập nhật.
