namespace JobTracker.Api.Domain;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Website { get; set; }
    public string? Location { get; set; }

    public List<Job> Jobs { get; set; } = new();
}