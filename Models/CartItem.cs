using System.ComponentModel.DataAnnotations;

namespace BookStoreMvc.Models;

public class CartItem
{
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }
    public User? User { get; set; }

    [Required]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Range(1, 999)]
    public int Quantity { get; set; }
}
