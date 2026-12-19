using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly List<Ticket> _items = new();
    private int _nextId = 1;

    public int Count() => _items.Count;

    public IReadOnlyList<Ticket> GetAll() => _items;

    public Ticket? GetById(int id) => _items.FirstOrDefault(t => t.Id == id);

    public Ticket Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Id = _nextId,
            Number = $"REC-{_nextId:D4}",
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            Status = TicketStatuses.New,
            SiteId = request.SiteId,
            CreatedByUserId = 1,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };
        _nextId++;
        _items.Add(ticket);
        return ticket;
    }

    public Ticket? Assign(int id, int assigneeUserId)
    {
        var ticket = GetById(id);
        if (ticket is null) return null;
        ticket.AssigneeUserId = assigneeUserId;
        return ticket;
    }

    public Ticket? ChangeStatus(int id, string status)
    {
        var ticket = GetById(id);
        if (ticket is null) return null;
        ticket.Status = status;
        if (status == TicketStatuses.Closed)
        {
            ticket.CompletedAt = DateTime.UtcNow;
        }
        return ticket;
    }
}