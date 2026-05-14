using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreMvc.Models;

public class Book
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Author")]
    public string Author { get; set; } = string.Empty;

    [StringLength(800)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 9999)]
    [Display(Name = "Price")]
    [DisplayFormat(DataFormatString = "{0:F2}")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(0, 9999)]
    [Display(Name = "Stock Quantity")]
    public int Quantity { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "Category")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = string.Empty;
}
