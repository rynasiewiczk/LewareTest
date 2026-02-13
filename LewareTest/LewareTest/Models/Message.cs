namespace LewareTest.Components.Data;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LewareTest.Data;

public class Message
{
    public const int MaxTextLength = 2000;

    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Source { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public CriticReview? CriticReview { get; set; }
}