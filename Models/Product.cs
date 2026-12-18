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
    
    []
}
