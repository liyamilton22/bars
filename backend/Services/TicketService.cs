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
            .Include(t => t.Status)
            .OrderBy(t => t.Id)
            .ToList();

    public Ticket? GetById(int id) =>
        _db.Tickets
            .Include(t => t.AssigneeUser)
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);

    public Ticket Create(CreateTicketRequest request, int createdByUserId)
    {
        var newStatus = _db.Statuses.First(s => s.Code == TicketStatuses.New);
        var nextId = (_db.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;
        var ticket = new Ticket
        {
            Number = $"REC-{nextId:D4}",
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            StatusId = newStatus.Id,
            SiteId = request.SiteId,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };
        _db.Tickets.Add(ticket);
        _db.SaveChanges();

        _db.Entry(ticket).Reference(t => t.Status).Load();
        return ticket;
    }

    public Ticket? Assign(int id, int assigneeUserId)
    {
        var ticket = _db.Tickets
            .Include(t => t.AssigneeUser)
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        ticket.AssigneeUserId = assigneeUserId;
        _db.SaveChanges();
        _db.Entry(ticket).Reference(t => t.AssigneeUser).Load();
        return ticket;
    }

    public Ticket? ChangeStatus(int id, string statusCode)
    {
        var ticket = _db.Tickets
            .Include(t => t.AssigneeUser)
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        var status = _db.Statuses.First(s => s.Code == statusCode);
        ticket.StatusId = status.Id;
        ticket.Status = status;
        if (statusCode == TicketStatuses.Closed)
        {
            ticket.CompletedAt = DateTime.UtcNow;
        }
        _db.SaveChanges();
        return ticket;
    }
}