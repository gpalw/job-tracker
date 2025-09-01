namespace JobTracker.Api.Domain;

public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? TechStack { get; set; }
    public string? Source { get; set; }
    public DateTime? PostedAt { get; set; }

    public int CompanyId { get; set; }
    public Company Company { get; set; } = default!;

    public List<Application> Applications { get; set; } = new();
}
