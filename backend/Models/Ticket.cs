namespace backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public int StatusId { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Site? Site { get; set; }
    public Status? Status { get; set; }
    public User? CreatedByUser { get; set; }
    public User? AssigneeUser { get; set; }
}

public static class TicketStatuses
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { New, InProgress, Closed, Cancelled };
}