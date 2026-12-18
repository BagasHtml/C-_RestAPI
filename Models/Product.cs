using System.ComponentModel.DataAnnotations;

namespace RestAPI;

public class Product
{
    [Key]
    public int id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;
    public Product Product { get; set; }

    [Required]
    [MaxLength(30)]
    public decimal ProductWeigth { get; set; } = decimal.Empty;
    public int ProductTotal { get; set; } = int.Empty;
}
