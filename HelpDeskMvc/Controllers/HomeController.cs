using HelpDeskMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskMvc.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalTickets = await _context.Tickets.CountAsync();

        // Exemplo de consulta SQL raw (requisito da vaga)
        ViewBag.OpenTickets = await _context.Database
            .SqlQuery<int>($"SELECT COUNT(*) AS \"Value\" FROM \"Tickets\" WHERE \"Status\" = {(int)Models.TicketStatus.Aberto}")
            .FirstAsync();

        ViewBag.HighPriority = await _context.Tickets.CountAsync(t => t.Priority >= Models.TicketPriority.Alta);
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
