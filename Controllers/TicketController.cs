using IdentityCore.Data;
using IdentityCore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityCore.Controllers;

[Authorize]
public class TicketController : Controller
{
    private readonly AppDbContext _context;

    public TicketController(AppDbContext context)
    {
        _context = context;
    }

    // -------------------------------------------------------
    // INDEX — lista de tickets según cargo
    // -------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        // Leer el claim "cargo" del usuario autenticado
        var cargo = User.FindFirst("cargo")?.Value;

        List<Ticket> tickets;

        if (cargo == "Supervisor")
        {
            // El supervisor ve todos los tickets
            tickets = await _context.Tickets.ToListAsync();
        }
        else
        {
            // El técnico solo ve sus propios tickets
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            tickets = await _context.Tickets
                .Where(t => t.UsuarioId == userId)
                .ToListAsync();
        }

        ViewBag.Cargo = cargo;
        return View(tickets);
    }

    // -------------------------------------------------------
    // CREATE — crear un nuevo ticket
    // -------------------------------------------------------
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (!ModelState.IsValid)
            return View(ticket);

        // Asignar el ID del usuario autenticado al ticket
        ticket.UsuarioId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        ticket.FechaCreacion = DateTime.UtcNow;

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // -------------------------------------------------------
    // PANEL SUPERVISOR — protegido por policy
    // -------------------------------------------------------
    [Authorize(Policy = "SoloSupervisores")]
    public async Task<IActionResult> PanelSupervisor()
    {
        var totalTickets = await _context.Tickets.CountAsync();
        ViewBag.TotalTickets = totalTickets;
        return View();
    }
}