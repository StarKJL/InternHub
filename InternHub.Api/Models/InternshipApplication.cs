namespace InternHub.Api.Models
{
    public enum ApplicationStatus
    {
    Applied,
    FollowUp,
    Interview,
    Offer,
    Rejected,
        
    }

    public class InternshipApplication
{
    public int Id { get; set; }
    public string Company { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
    public DateOnly? Deadline { get; set; }
    public DateOnly? DateSent { get; set; }
    public string? JobUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}