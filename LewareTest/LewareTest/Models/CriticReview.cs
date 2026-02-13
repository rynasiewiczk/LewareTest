namespace LewareTest.Data;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Components.Data;

public class CriticReview
{
    [Key]
    public int Id { get; set; }
    public string Feedback { get; set; }

    public int Iteration { get; set; }
    public int MessageId { get; set; }

    [ForeignKey(nameof(MessageId))]
    public Message? Message { get; set; }

    public bool IsApproved => Feedback.Contains("approved");
}