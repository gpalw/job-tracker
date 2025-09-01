namespace JobTracker.Api.Domain;

public enum AppStatus { Applied, Screening, Interview, Offer, Rejected }

public class Application
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public Job Job { get; set; } = default!;

    public string UserId { get; set; } = default!;
    public User User { get; set; } = default!;

    public AppStatus Status { get; set; } = AppStatus.Applied;
    public string? Note { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
