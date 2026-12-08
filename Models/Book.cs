using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models;

[Table("Books")]
public class Book
{
    [Key]
    public int BookID { get; set; }

    [Required, MaxLength(20)]
    public string BookCode { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Publisher { get; set; }

    public int? PublishYear { get; set; }

    public int CategoryID { get; set; }

    public int Quantity { get; set; }

    public int AvailableQuantity { get; set; }

    [ForeignKey(nameof(CategoryID))]
    public Category? Category { get; set; }

    public ICollection<BorrowDetail> BorrowDetails { get; set; } = new List<BorrowDetail>();
}
