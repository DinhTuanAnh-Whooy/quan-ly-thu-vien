using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models;

[Table("BorrowDetails")]
public class BorrowDetail
{
    [Key]
    public int BorrowDetailID { get; set; }

    public int BorrowID { get; set; }

    public int BookID { get; set; }

    public int Quantity { get; set; }

    public int ReturnedQuantity { get; set; }

    public DateTime? ReturnDate { get; set; }

    [ForeignKey(nameof(BorrowID))]
    public BorrowRecord? BorrowRecord { get; set; }

    [ForeignKey(nameof(BookID))]
    public Book? Book { get; set; }

    public ICollection<Fine> Fines { get; set; } = new List<Fine>();
}
