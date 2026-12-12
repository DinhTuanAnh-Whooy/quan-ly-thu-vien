# Giải thích chi tiết: `GUI/ucSach.cs` (Quản lý sách)

> **Nhiệm vụ của file này:** Quản lý toàn bộ danh mục đầu sách trong thư viện (phần việc Thành viên 1): hiển thị danh sách sách kèm thể loại & tình trạng kho, thêm mới sách (tự sinh mã `S001`, `S002`...), sửa thông tin sách (bảo toàn số lượng đang cho mượn), xóa sách an toàn (chặn xóa sách đã có lịch sử mượn), tìm kiếm/lọc/sắp xếp bằng LINQ.

---

## 1. Luồng chạy tổng thể

1. Mở màn hình → `ucSach_Load` → gọi **`showData()`**:
   - Nạp toàn bộ thể loại vào 2 `ComboBox`: `cboLocTheLoai` (thanh lọc trên cùng, có thêm mục `"Tất cả thể loại"`) và `cboTheLoai` (ô chọn thể loại khi thêm/sửa sách).
   - Truy vấn danh sách sách kèm bảng `Categories`, tính sẵn chuỗi hiển thị `Còn / Tổng` và `Tình trạng`, đổ lên bảng `dgvSach`.
2. Người dùng click vào 1 dòng trên `dgvSach` → **`dgvSach_CellClick`** lấy `BookCode` của dòng đó, truy vấn DB để đổ đủ thông tin lên form bên phải.
3. Người dùng thao tác với 4 nút bên phải:
   - **Thêm** (`btnThem_Click`): kiểm tra dữ liệu → tự sinh mã `S00x` không trùng → lưu vào bảng `Books` với `AvailableQuantity = Quantity`.
   - **Sửa** (`btnSua_Click`): kiểm tra dữ liệu → tính số cuốn đang cho mượn (`dangMuon`) → chặn giảm tổng số lượng nhỏ hơn `dangMuon` → cập nhật `Quantity` và `AvailableQuantity`.
   - **Xóa** (`btnXoa_Click`): xác nhận `Yes/No` → kiểm tra xem sách đã từng xuất hiện trong `BorrowDetails` chưa → nếu chưa mới xóa.
   - **Làm mới** (`btnLamMoi_Click`): xóa trắng các ô nhập, bỏ chọn dòng và gọi lại `showData()`.
4. Người dùng nhập từ khóa / chọn bộ lọc / chọn cách sắp xếp rồi bấm **Tìm** (`btnTim_Click`) → xây câu truy vấn LINQ động với `AsQueryable()` để lọc và sắp xếp ngay trên SQL Server.

---

## 2. Giải thích từng hàm từ trên xuống dưới

### 2.1. Constructor `ucSach()` và `ucSach_Load()`
```csharp
public ucSach()
{
    InitializeComponent();
    cboLocTheLoai.SelectedIndex = 0;
    cboLocTinhTrang.SelectedIndex = 0;
    cboSapXep.SelectedIndex = 0;
    dgvSach.CellClick += dgvSach_CellClick;
}
```
- Đặt mặc định 3 dropdown trên thanh công cụ về mục đầu tiên (`index = 0`: `"Tất cả thể loại"`, `"Mọi tình trạng"`, `"Tên A → Z"`).
- Gắn sự kiện `dgvSach.CellClick` bằng code (các nút `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi`, `btnTim` và `Load` đã được gắn sẵn trong `ucSach.Designer.cs`).
- Trong `ucSach_Load`: có `if (DesignMode) return;` để khi mở Designer trong Visual Studio sẽ không chạy truy vấn SQL.

---

### 2.2. Hàm `showData()` — Nạp thể loại & danh sách sách
```csharp
var dsTheLoai = db.Categories
    .OrderBy(c => c.CategoryName)
    .ToList();

cboLocTheLoai.Items.Clear();
cboLocTheLoai.Items.Add("Tất cả thể loại");
foreach (var tl in dsTheLoai)
    cboLocTheLoai.Items.Add(tl.CategoryName);
cboLocTheLoai.SelectedIndex = 0;

cboTheLoai.DataSource = dsTheLoai;
cboTheLoai.DisplayMember = "CategoryName";
cboTheLoai.ValueMember = "CategoryID";
```
- **Tại sao 2 `ComboBox` thể loại lại nạp theo 2 cách khác nhau?**
  - `cboLocTheLoai` cần có thêm dòng chữ `"Tất cả thể loại"` ở đầu (không tồn tại trong bảng `Categories`), nên dùng `Items.Add(...)` thủ công.
  - `cboTheLoai` dùng để chọn thể loại thật khi thêm/sửa sách và cần lấy ra `CategoryID` (số nguyên khóa ngoại), nên bind trực tiếp `DataSource = dsTheLoai` với `DisplayMember = "CategoryName"` và `ValueMember = "CategoryID"`.

Tiếp theo là truy vấn bảng `Books`:
```csharp
var dsSach = db.Books
    .Include(b => b.Category)
    .OrderBy(b => b.BookCode)
    .Select(b => new
    {
        b.BookCode,
        b.Title,
        b.Author,
        CategoryName = b.Category != null ? b.Category.CategoryName : "",
        ConTong = $"{b.AvailableQuantity} / {b.Quantity}",
        TinhTrang = b.AvailableQuantity == 0
            ? "Hết sách"
            : (b.AvailableQuantity <= 2 ? "Sắp hết sách" : "Còn sách")
    })
    .ToList();
```
- **`.Include(b => b.Category)`**: nối sang bảng `Categories` để lấy tên thể loại `CategoryName`.
- **`.Select(b => new { ... })`**: tạo đối tượng hiển thị (Projection) khớp đúng `DataPropertyName` của 6 cột trên `dgvSach`:
  - `ConTong`: ghép dạng `"4 / 5"` (số còn trong kho / tổng số cuốn).
  - `TinhTrang`: phân 3 mức rõ ràng:
    - `AvailableQuantity == 0` → `"Hết sách"`
    - `1` hoặc `2` cuốn → `"Sắp hết sách"`
    - Từ `3` cuốn trở lên → `"Còn sách"`
- **`dgvSach.AutoGenerateColumns = false;`**: giữ nguyên 6 cột đã thiết kế sẵn trong Designer, không tự đẻ thêm cột thừa.

---

### 2.3. Hàm `dgvSach_CellClick()` — Đổ dữ liệu lên form khi click dòng
```csharp
if (e.RowIndex < 0) return;

string maSach = dgvSach.Rows[e.RowIndex]
    .Cells["colMaSach"].Value?.ToString() ?? "";
```
- **`if (e.RowIndex < 0) return;`**: chặn trường hợp người dùng click vào dòng tiêu đề cột (`RowIndex == -1`), nếu không chặn sẽ lỗi `ArgumentOutOfRangeException`.
- Lấy `BookCode` từ cột `"colMaSach"`, sau đó tìm lại đối tượng `Book` đầy đủ trong DB (`FirstOrDefault(b => b.BookCode == maSach)`).
  - **Vì sao phải query lại DB mà không lấy trực tiếp từ bảng `dgvSach`?** Vì trên bảng `dgvSach` không hiển thị các cột phụ như `Publisher` (Nhà xuất bản), `PublishYear` (Năm XB) và `CategoryID`.
- **`Math.Clamp(giá_trị, Minimum, Maximum)`**:
  ```csharp
  numNamXB.Value = Math.Clamp(
      sach.PublishYear ?? 2024,
      (int)numNamXB.Minimum,
      (int)numNamXB.Maximum);
  ```
  - Ép giá trị nằm gọn trong khoảng `[Minimum, Maximum]` của ô `NumericUpDown` (ví dụ `1000..2100` cho năm XB, `0..1000` cho số lượng) để tránh crash nếu dữ liệu trong DB vượt biên.
- **`cboTheLoai.SelectedValue = sach.CategoryID;`**: tự động chọn đúng thể loại của cuốn sách trong dropdown.

---

### 2.4. Hàm `btnThem_Click()` — Thêm sách mới & tự sinh mã
1. **Kiểm tra đầu vào**: bắt buộc có `txtTenSach`, `txtTacGia`, và đã chọn `cboTheLoai.SelectedValue`.
2. **Tự sinh mã sách `S001`, `S002`...**:
   ```csharp
   int soSach = db.Books.Count() + 1;
   string maSach = "S" + soSach.ToString("D3");

   while (db.Books.Any(b => b.BookCode == maSach))
   {
       soSach++;
       maSach = "S" + soSach.ToString("D3");
   }
   ```
   - `ToString("D3")`: định dạng số có 3 chữ số, tự đệm số `0` phía trước (ví dụ `13` → `"013"` → `"S013"`).
   - Vòng `while (db.Books.Any(...))`: phòng trường hợp trước đó đã xóa bớt 1 cuốn ở giữa làm `Count() + 1` bị trùng mã đang có — vòng lặp tự tăng `soSach` cho đến khi gặp mã chưa tồn tại.
3. **Tạo và lưu `Models.Book`**:
   - Nếu `txtNhaXuatBan` để trống thì lưu `null` vào DB thay vì chuỗi rỗng `""`.
   - `Quantity = (int)numSoLuong.Value;` và `AvailableQuantity = (int)numSoLuong.Value;` — sách mới nhập chưa ai mượn nên **số còn = tổng số lượng**.
   - Gọi `db.Books.Add(sach); db.SaveChanges();` rồi tải lại bảng bằng `showData()`.

---

### 2.5. Hàm `btnSua_Click()` — Cập nhật sách & bảo toàn số lượng đang mượn
Đây là điểm xử lý nghiệp vụ quan trọng nhất của `ucSach`:
```csharp
int soLuongMoi = (int)numSoLuong.Value;
int dangMuon = sach.Quantity - sach.AvailableQuantity;

if (soLuongMoi < dangMuon)
{
    MessageBox.Show(
        $"Số lượng mới không được nhỏ hơn số sách đang mượn ({dangMuon})!");
    return;
}
...
sach.Quantity = soLuongMoi;
sach.AvailableQuantity = soLuongMoi - dangMuon;
```
- **Giải thích công thức:**
  - Giả sử sách `S001` có `Quantity = 5`, `AvailableQuantity = 3` → đang có `dangMuon = 5 - 3 = 2` cuốn ở ngoài tay độc giả.
  - Nếu thủ thư muốn giảm tổng số sách xuống `1` → **bị chặn ngay** vì đang có 2 cuốn chưa trả (`1 < 2`).
  - Nếu thủ thư nhập thêm 3 cuốn nữa, sửa tổng thành `soLuongMoi = 8` → số sách còn trong kho tự tính lại: `AvailableQuantity = 8 - 2 = 6` cuốn.
  - Công thức này đảm bảo luôn thỏa mãn ràng buộc `CHECK (AvailableQuantity >= 0 AND AvailableQuantity <= Quantity)` của SQL Server!

---

### 2.6. Hàm `btnXoa_Click()` — Xóa sách an toàn
```csharp
var sach = db.Books
    .Include(b => b.BorrowDetails)
    .FirstOrDefault(b => b.BookCode == txtMaSach.Text);
...
if (sach.BorrowDetails.Any())
{
    MessageBox.Show("Không thể xóa sách đã có lịch sử mượn!", ...);
    return;
}

db.Books.Remove(sach);
db.SaveChanges();
```
- Trước khi xóa, hỏi xác nhận `Yes/No`.
- Dùng `.Include(b => b.BorrowDetails)` rồi kiểm tra `sach.BorrowDetails.Any()`:
  - Trong SQL Server, `BorrowDetails.BookID` có khóa ngoại trỏ tới `Books.BookID` với `ON DELETE NO ACTION`.
  - Nếu cố xóa sách đã từng được mượn, SQL sẽ báo lỗi vi phạm khóa ngoại (Foreign Key Constraint). Kiểm tra trước giúp hiện thông báo tiếng Việt thân thiện thay vì lỗi kỹ thuật.

---

### 2.7. Hàm `btnTim_Click()` — Tìm kiếm, lọc & sắp xếp bằng LINQ
```csharp
var query = db.Books
    .Include(b => b.Category)
    .AsQueryable();
```
Xây câu truy vấn động theo 4 bước, chỉ gửi xuống SQL khi gọi `.ToList()`:
1. **Từ khóa (`txtTuKhoa`)**: lọc `b.Title.Contains(tuKhoa) || b.Author.Contains(tuKhoa)` (tìm theo tên sách hoặc tác giả).
2. **Thể loại (`cboLocTheLoai`)**: nếu `SelectedIndex > 0` (khác `"Tất cả thể loại"`) thì lọc `b.Category.CategoryName == theLoai`.
3. **Tình trạng (`cboLocTinhTrang`)**:
   - `"Còn sách"` → `b.AvailableQuantity > 2`
   - `"Sắp hết sách"` → `b.AvailableQuantity > 0 && b.AvailableQuantity <= 2`
   - `"Hết sách"` → `b.AvailableQuantity == 0`
4. **Sắp xếp (`cboSapXep`)**: dùng `switch expression` chọn giữa `OrderBy(Title)`, `OrderByDescending(Title)`, `OrderByDescending(PublishYear)`, `OrderByDescending(AvailableQuantity)`, mặc định theo `BookCode`.

---

## 3. Ví dụ chạy tay: Sửa số lượng sách đang cho mượn

Giả sử trong DB, sách `S001` ("Dế Mèn phiêu lưu ký") có `Quantity = 5`, `AvailableQuantity = 4`:
1. Click dòng `S001` trên bảng → `dgvSach_CellClick` đổ lên form: `txtMaSach = "S001"`, `numSoLuong = 5`.
2. Thủ thư mua thêm 2 cuốn mới, chỉnh `numSoLuong = 7`, bấm **Sửa**:
   - `dangMuon = 5 - 4 = 1`.
   - Kiểm tra `7 < 1` → `false` (hợp lệ).
   - Cập nhật: `Quantity = 7`, `AvailableQuantity = 7 - 1 = 6`.
   - `db.SaveChanges()` lưu xuống SQL, bảng cập nhật cột `Còn / Tổng` thành `"6 / 7"`.

---

## 4. Câu hỏi hay gặp khi bảo vệ

- **Hỏi: Vì sao khi sửa tổng số lượng sách không gán luôn `AvailableQuantity = soLuongMoi`?**
  - **Đáp:** Vì có thể đang có độc giả giữ sách chưa trả. Nếu gán bằng `soLuongMoi` sẽ làm sai lệch tồn kho thực tế (khi độc giả trả lại, số còn sẽ bị cộng dôi). Phải giữ nguyên số sách đang mượn `dangMuon = Quantity - AvailableQuantity` rồi tính `AvailableQuantity = soLuongMoi - dangMuon`.
- **Hỏi: Tại sao không xóa được sách đã có người mượn?**
  - **Đáp:** Để bảo toàn toàn vẹn lịch sử mượn trả trong bảng `BorrowDetails` (ràng buộc khóa ngoại `FK_BorrowDetails_Books`). Nếu xóa sách đi, các phiếu mượn cũ sẽ mất thông tin sách đã mượn.
- **Hỏi: Tìm kiếm nhiều điều kiện (từ khóa + thể loại + tình trạng + sắp xếp) chạy mấy câu SQL?**
  - **Đáp:** Chỉ chạy **1 câu SQL duy nhất**, nhờ dùng `AsQueryable()` ghép nối các điều kiện `.Where()` và `.OrderBy()` trước, đến cuối cùng mới gọi `.ToList()`.
