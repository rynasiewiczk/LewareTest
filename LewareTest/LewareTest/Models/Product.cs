namespace LewareTest.Components.Data;

using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    [Required]
    public decimal Price { get; set; }

    public string Description { get; set; } = null!;

}