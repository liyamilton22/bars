using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public int Count() => _db.Tickets.Count();

    public IReadOnlyList<Ticket> GetAll() =>
        _db.Tickets.AsNoTracking()
            .Include(t => t.AssigneeUser)
            .OrderBy(t => t.Id)
            .ToList();

    public Ticket? GetById(int id) =>
        _db.Tickets
            .Include(t => t.AssigneeUser)
            .FirstOrDefault(t => t.Id == id);

    public Ticket Create(CreateTicketRequest request, int createdByUserId)
    {
        var nextId = (_db.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;
        var ticket = new Ticket
        {
            Number = $"REC-{nextId:D4}",
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            Status = TicketStatuses.New,
            SiteId = request.SiteId,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };
        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        return ticket;
    }

    public Ticket? Assign(int id, int assigneeUserId)
    {
        var ticket = _db.Tickets
            .Include(t => t.AssigneeUser)
            .FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        ticket.AssigneeUserId = assigneeUserId;
        _db.SaveChanges();

        // подгружаем имя назначенного исполнителя для ответа
        _db.Entry(ticket).Reference(t => t.AssigneeUser).Load();
        return ticket;
    }

    public Ticket? ChangeStatus(int id, string status)
    {
        var ticket = _db.Tickets
            .Include(t => t.AssigneeUser)
            .FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        ticket.Status = status;
        if (status == TicketStatuses.Closed)
        {
            ticket.CompletedAt = DateTime.UtcNow;
        }
        _db.SaveChanges();
        return ticket;
    }
}