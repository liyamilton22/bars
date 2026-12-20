using System.Security.Claims;
using backend.Dtos;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService service, ILogger<TicketsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    private string CurrentRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    [HttpGet]
    public ActionResult<IEnumerable<TicketResponse>> GetAll()
    {
        var items = _service.GetAll().Select(ToResponse);
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetById(int id)
    {
        var ticket = _service.GetById(id);
        if (ticket is null) return NotFound(new { error = "Заявка не найдена" });
        return Ok(ToResponse(ticket));
    }

    [HttpPost]
    [Authorize(Roles = "Dispatcher")]
    public ActionResult<TicketResponse> Create([FromBody] CreateTicketRequest request)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return BadRequest(new { error = validationError });
        }

        try
        {
            var ticket = _service.Create(request, CurrentUserId);
            var response = ToResponse(ticket);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateTicket failed; siteId={SiteId}; error={ErrorType}",
                request.SiteId, ex.GetType().Name);
            return StatusCode(500, new ProblemDetails
            {
                Title = "Внутренняя ошибка сервера",
                Detail = "Не удалось создать заявку. Попробуйте позже.",
                Status = 500
            });
        }
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Dispatcher")]
    public ActionResult<TicketResponse> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        if (request.AssigneeUserId <= 0)
        {
            return BadRequest(new { error = "Поле assigneeUserId должно быть больше нуля" });
        }

        var ticket = _service.Assign(id, request.AssigneeUserId);
        if (ticket is null) return NotFound(new { error = "Заявка не найдена" });
        return Ok(ToResponse(ticket));
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<TicketResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Status) ||
            !TicketStatuses.All.Contains(request.Status))
        {
            return BadRequest(new { error = "Недопустимый статус" });
        }

        var ticket = _service.GetById(id);
        if (ticket is null) return NotFound(new { error = "Заявка не найдена" });

        if (CurrentRole == "Executor" && ticket.AssigneeUserId != CurrentUserId)
        {
            return Forbid();
        }

        if (request.Status == TicketStatuses.InProgress && ticket.AssigneeUserId is null)
        {
            return Conflict(new { error = "Нельзя перевести в InProgress без исполнителя" });
        }

        var updated = _service.ChangeStatus(id, request.Status!);
        return Ok(ToResponse(updated!));
    }

    private static string? Validate(CreateTicketRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length < 5 || request.Title.Trim().Length > 80)
        {
            return "Поле title должно содержать от 5 до 80 символов";
        }
        if (string.IsNullOrWhiteSpace(request.Description) ||
            request.Description.Trim().Length < 10 || request.Description.Trim().Length > 500)
        {
            return "Поле description должно содержать от 10 до 500 символов";
        }
        if (request.SiteId <= 0)
        {
            return "Поле siteId должно быть больше нуля";
        }
        return null;
    }

    private static TicketResponse ToResponse(Ticket t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        SiteId = t.SiteId,
        CreatedByUserId = t.CreatedByUserId,
        AssigneeUserId = t.AssigneeUserId,
        AssigneeUserName = t.AssigneeUser?.FullName,
        CreatedAt = t.CreatedAt,
        PlannedDate = t.PlannedDate,
        CompletedAt = t.CompletedAt
    };
}