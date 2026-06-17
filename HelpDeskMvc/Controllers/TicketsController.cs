using HelpDeskMvc.Data;
using HelpDeskMvc.Models;
using HelpDeskMvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskMvc.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TicketsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(TicketStatus? status, TicketPriority? priority, string? search)
    {
        var query = _context.Tickets
            .Include(t => t.CreatedBy)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t =>
                EF.Functions.ILike(t.Title, $"%{search}%") ||
                EF.Functions.ILike(t.Description, $"%{search}%"));

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var viewModel = new TicketFilterViewModel
        {
            Status = status,
            Priority = priority,
            Search = search,
            Tickets = tickets
        };

        PopulateFilterDropdowns(status, priority);
        return View(viewModel);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var ticket = await _context.Tickets
            .Include(t => t.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null) return NotFound();

        return View(ticket);
    }

    public IActionResult Create()
    {
        PopulateTicketDropdowns();
        return View(new Ticket());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (!ModelState.IsValid)
        {
            PopulateTicketDropdowns();
            return View(ticket);
        }

        var user = await _userManager.GetUserAsync(User);
        ticket.CreatedById = user?.Id;
        ticket.CreatedAt = DateTime.UtcNow;

        _context.Add(ticket);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Ticket criado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        PopulateTicketDropdowns();
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Ticket ticket)
    {
        if (id != ticket.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateTicketDropdowns();
            return View(ticket);
        }

        var existing = await _context.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        if (existing is null) return NotFound();

        ticket.CreatedById = existing.CreatedById;
        ticket.CreatedAt = existing.CreatedAt;
        ticket.UpdatedAt = DateTime.UtcNow;

        _context.Update(ticket);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Ticket atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var ticket = await _context.Tickets
            .Include(t => t.CreatedBy)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null) return NotFound();

        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is not null)
        {
            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ticket excluído com sucesso!";
        }

        return RedirectToAction(nameof(Index));
    }

    private void PopulateFilterDropdowns(TicketStatus? status, TicketPriority? priority)
    {
        ViewBag.StatusList = Enum.GetValues<TicketStatus>()
            .Select(s => new SelectListItem(s.ToString(), ((int)s).ToString(), status == s))
            .Prepend(new SelectListItem("Todos", ""))
            .ToList();

        ViewBag.PriorityList = Enum.GetValues<TicketPriority>()
            .Select(p => new SelectListItem(p.ToString(), ((int)p).ToString(), priority == p))
            .Prepend(new SelectListItem("Todas", ""))
            .ToList();
    }

    private void PopulateTicketDropdowns()
    {
        ViewBag.StatusList = Enum.GetValues<TicketStatus>()
            .Select(s => new SelectListItem(s.ToString(), ((int)s).ToString()))
            .ToList();

        ViewBag.PriorityList = Enum.GetValues<TicketPriority>()
            .Select(p => new SelectListItem(p.ToString(), ((int)p).ToString()))
            .ToList();
    }
}
