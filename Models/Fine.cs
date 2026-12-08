using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models;

[Table("Fines")]
public class Fine
{
    [Key]
    public int FineID { get; set; }

    public int BorrowDetailID { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(300)]
    public string Reason { get; set; } = string.Empty;

    public DateTime FineDate { get; set; } = DateTime.Today;

    public bool IsPaid { get; set; }

    [ForeignKey(nameof(BorrowDetailID))]
    public BorrowDetail? BorrowDetail { get; set; }
}
