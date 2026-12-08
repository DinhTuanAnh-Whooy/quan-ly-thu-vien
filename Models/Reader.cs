using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models;

[Table("Readers")]
public class Reader
{
    [Key]
    public int ReaderID { get; set; }

    [Required, MaxLength(20)]
    public string ReaderCode { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(15)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    public DateTime? CardExpiryDate { get; set; }

    [Required, MaxLength(30)]
    public string ReaderStatus { get; set; } = "Đang hoạt động";

    public DateTime CreatedDate { get; set; } = DateTime.Today;

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
