# Giải thích chi tiết: `DAL/DBConnect.cs` và `DAL/ThuVienDbContext.cs`

> **Mục tiêu của 2 file này:** Làm "cầu nối" giữa chương trình C# (WinForms) và cơ sở dữ liệu **SQL Server (`QuanLyThuVien`)**. Mọi màn hình trong dự án muốn đọc hay lưu dữ liệu đều đi qua 2 file này.

---

## 1. Hiểu nhanh EF Core hoạt động thế nào?

Nếu viết kiểu cũ (ADO.NET thuần), mỗi lần lấy sách bạn phải tự mở `SqlConnection`, tự gõ chuỗi `"SELECT * FROM Books WHERE..."`, tự đọc từng cột `reader["Title"]` rất dễ gõ sai chính tả.

Với **Entity Framework Core (EF Core)**:
- Mỗi bảng trong SQL được ánh xạ thành **1 class C#** trong thư mục `Models/` (ví dụ bảng `Books` ↔ class `Book`).
- Lớp `ThuVienDbContext` đóng vai trò **đại diện cho cả database `QuanLyThuVien`**.
- Bạn chỉ cần viết code C# (LINQ) như `db.Books.Where(b => b.AvailableQuantity > 0).ToList()`, EF Core sẽ **tự dịch sang câu lệnh SQL**, gửi xuống SQL Server, rồi đóng gói kết quả trả về thành `List<Book>`.

---

## 2. Giải thích từng phần trong `DAL/DBConnect.cs`

### 2.1. Tại sao dùng `public static class DBConnect`?
- Từ khóa `static` nghĩa là bạn **không cần `new DBConnect()`** mỗi lần dùng. Ở bất cứ màn hình nào chỉ cần gõ thẳng `DBConnect.CreateContext()`.

### 2.2. Chuỗi dự phòng `DefaultFallback` và thuộc tính `ConnectionString`
```csharp
private const string DefaultFallback =
    @"Server=.\SQLEXPRESS;Database=QuanLyThuVien;Trusted_Connection=True;TrustServerCertificate=True;";
```
Ý nghĩa từng tham số trong chuỗi kết nối:
- `Server=.\SQLEXPRESS`: dấu `.` nghĩa là máy tính hiện tại (localhost), `\SQLEXPRESS` là tên SQL Server Express đã cài.
- `Database=QuanLyThuVien`: tên cơ sở dữ liệu cần kết nối.
- `Trusted_Connection=True`: đăng nhập bằng tài khoản Windows hiện tại (Windows Authentication), không cần mật khẩu `sa`.
- `TrustServerCertificate=True`: bỏ qua lỗi chứng chỉ SSL tự ký khi kết nối cục bộ trên SQL Server mới.

Trong `get` của `ConnectionString`:
```csharp
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .Build();
```
- **Tại sao không viết cứng chuỗi kết nối trong code mà lại đọc từ `appsettings.json`?**
  - Khi bạn đóng gói bản **Release** (`.exe`) nộp cho thầy/cô, nếu máy thầy/cô đặt tên SQL Server khác (ví dụ `.\MSSQLSERVER`), thầy/cô chỉ cần mở file `appsettings.json` cạnh file `.exe` bằng Notepad sửa tên Server là chạy được ngay, **không phải mở Visual Studio build lại**.
- `optional: true`: nếu lỡ quên file `appsettings.json` thì chương trình không crash mà tự lùi về dùng `DefaultFallback`.
- Biến `private static string? _connectionString;` đóng vai trò **bộ nhớ đệm (cache)**: chỉ đọc file JSON đúng 1 lần đầu tiên, các lần sau trả luôn giá trị đã đọc cho nhanh.

### 2.3. Hàm `CreateContext()` và cách dùng `using (...)`
```csharp
public static ThuVienDbContext CreateContext()
{
    return new ThuVienDbContext(ConnectionString);
}
```
Mỗi lần ở màn hình cần thao tác SQL, bạn sẽ thấy đoạn:
```csharp
using (var db = DBConnect.CreateContext())
{
    // Truy vấn hoặc lưu dữ liệu tại đây
}
```
- **Tại sao phải bọc trong `using (...) { ... }`?**
  - Mỗi `DbContext` giữ một kết nối tới SQL Server. Khi chạy tới dấu ngoặc nhọn đóng `}`, `using` tự động gọi `db.Dispose()` để **đóng kết nối và giải phóng RAM** — kể cả khi bên trong có xảy ra lỗi.

---

## 3. Giải thích từng phần trong `DAL/ThuVienDbContext.cs`

### 3.1. Kế thừa `: DbContext` và 7 `DbSet<T>`
```csharp
public DbSet<Category> Categories => Set<Category>();
public DbSet<Book> Books => Set<Book>();
public DbSet<Reader> Readers => Set<Reader>();
public DbSet<User> Users => Set<User>();
public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
public DbSet<BorrowDetail> BorrowDetails => Set<BorrowDetail>();
public DbSet<Fine> Fines => Set<Fine>();
```
- Mỗi `DbSet<T>` đại diện cho **1 bảng** trong SQL Server.
- Ví dụ: `db.Books` tương ứng bảng `Books`; `db.BorrowDetails` tương ứng bảng `BorrowDetails`.

### 3.2. Hàm `OnConfiguring`
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }
}
```
- Báo cho EF Core biết: *"Hãy dùng nhà cung cấp SQL Server (`UseSqlServer`) cùng chuỗi kết nối `_connectionString` để làm việc."*

### 3.3. Hàm `OnModelCreating` (Fluent API)
Hàm này chạy 1 lần lúc khởi tạo để mô tả chính xác các ràng buộc trong `QLthuvien.txt`:

1. **Ràng buộc không trùng (`IsUnique`)**:
   ```csharp
   modelBuilder.Entity<BorrowDetail>()
       .HasIndex(d => new { d.BorrowID, d.BookID })
       .IsUnique();
   ```
   - Đảm bảo 1 phiếu mượn (`BorrowID`) không thể có 2 dòng trùng cùng 1 đầu sách (`BookID`) — khớp ràng buộc `UQ_BorrowDetails_Book`.
   - Tương tự cho `CategoryCode`, `CategoryName`, `BookCode`, `ReaderCode`, `Username`, `BorrowCode`.

2. **6 mối quan hệ khóa ngoại `1–N` và `DeleteBehavior.NoAction`**:
   ```csharp
   modelBuilder.Entity<Fine>()
       .HasOne(f => f.BorrowDetail)
       .WithMany(d => d.Fines)
       .HasForeignKey(f => f.BorrowDetailID)
       .OnDelete(DeleteBehavior.NoAction);
   ```
   - Đọc bằng tiếng Việt: *"Một khoản phạt (`Fine`) thuộc về 1 chi tiết phiếu mượn (`BorrowDetail`); ngược lại 1 chi tiết phiếu mượn có thể có nhiều khoản phạt (`Fines`), nối với nhau qua cột `BorrowDetailID`."*
   - **`DeleteBehavior.NoAction`**: cấm xóa dây chuyền (xóa bảng cha không tự xóa bảng con), khớp 100% với `QLthuvien.txt`.

---

## 4. Câu hỏi giảng viên hay hỏi ở 2 file này

- **Hỏi: Tại sao app tắt SSMS rồi mà vẫn chạy lấy dữ liệu được?**
  - *Trả lời:* Vì SSMS chỉ là công cụ giao diện để xem database, còn SQL Server (`MSSQL$SQLEXPRESS`) là một Windows Service chạy ngầm liên tục. `DBConnect` kết nối thẳng vào service đó.
- **Hỏi: Nếu muốn đổi tên database hoặc máy chủ SQL thì sửa ở đâu?**
  - *Trả lời:* Sửa trực tiếp trong file `appsettings.json` ở mục `"DefaultConnection"`, không cần sửa code C#.
