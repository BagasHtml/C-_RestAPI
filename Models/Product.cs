using System.ComponentModel.DataAnnotations;
using RestAPI.Types;

namespace RestAPI;

public class Product
{
    [Key]
    public int id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;
    public ProductType ProductEnum { get; set; }

    [Required]
    [MaxLength(30)]
    public decimal ProductWeigth { get; set; }
    public int ProductTotal { get; set; }
}
