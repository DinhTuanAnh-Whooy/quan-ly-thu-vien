using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models;

[Table("BorrowRecords")]
public class BorrowRecord
{
    [Key]
    public int BorrowID { get; set; }

    [Required, MaxLength(20)]
    public string BorrowCode { get; set; } = string.Empty;

    public int ReaderID { get; set; }

    public int UserID { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.Today;

    public DateTime DueDate { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Đang mượn";

    [ForeignKey(nameof(ReaderID))]
    public Reader? Reader { get; set; }

    [ForeignKey(nameof(UserID))]
    public User? User { get; set; }

    public ICollection<BorrowDetail> BorrowDetails { get; set; } = new List<BorrowDetail>();
}
