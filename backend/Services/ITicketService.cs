using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITicketService
{
    IReadOnlyList<Ticket> GetAll();
    Ticket? GetById(int id);
    Ticket Create(CreateTicketRequest request, int createdByUserId);
    Ticket? Assign(int id, int assigneeUserId);
    Ticket? ChangeStatus(int id, string status);
    int Count();
}