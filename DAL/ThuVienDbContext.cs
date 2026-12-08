using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.DAL;

/// <summary>
/// DbContext của Entity Framework Core ánh xạ 7 bảng trong cơ sở dữ liệu QuanLyThuVien.
/// </summary>
public class ThuVienDbContext : DbContext
{
    private readonly string _connectionString;

    public ThuVienDbContext()
    {
        _connectionString = DBConnect.ConnectionString;
    }

    public ThuVienDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public ThuVienDbContext(DbContextOptions<ThuVienDbContext> options) : base(options)
    {
        _connectionString = DBConnect.ConnectionString;
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<User> Users => Set<User>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    public DbSet<BorrowDetail> BorrowDetails => Set<BorrowDetail>();
    public DbSet<Fine> Fines => Set<Fine>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.CategoryCode)
            .IsUnique();

        modelBuilder.Entity<Category>()
            .HasIndex(c => c.CategoryName)
            .IsUnique();

        modelBuilder.Entity<Book>()
            .HasIndex(b => b.BookCode)
            .IsUnique();

        modelBuilder.Entity<Reader>()
            .HasIndex(r => r.ReaderCode)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<BorrowRecord>()
            .HasIndex(r => r.BorrowCode)
            .IsUnique();

        modelBuilder.Entity<BorrowDetail>()
            .HasIndex(d => new { d.BorrowID, d.BookID })
            .IsUnique();

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<BorrowRecord>()
            .HasOne(r => r.Reader)
            .WithMany(rd => rd.BorrowRecords)
            .HasForeignKey(r => r.ReaderID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<BorrowRecord>()
            .HasOne(r => r.User)
            .WithMany(u => u.BorrowRecords)
            .HasForeignKey(r => r.UserID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<BorrowDetail>()
            .HasOne(d => d.BorrowRecord)
            .WithMany(r => r.BorrowDetails)
            .HasForeignKey(d => d.BorrowID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<BorrowDetail>()
            .HasOne(d => d.Book)
            .WithMany(b => b.BorrowDetails)
            .HasForeignKey(d => d.BookID)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Fine>()
            .HasOne(f => f.BorrowDetail)
            .WithMany(d => d.Fines)
            .HasForeignKey(f => f.BorrowDetailID)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
