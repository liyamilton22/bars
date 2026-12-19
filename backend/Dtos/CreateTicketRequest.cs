namespace backend.Dtos;

public class CreateTicketRequest
{
    public string? Title { get; set; }
    public int SiteId { get; set; }
    public string? Description { get; set; }
}