using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketService _ticketService;

        public TicketController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: Ticket/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();
            ViewBag.TotalTickets = tickets.Count;
            ViewBag.OpenTickets = tickets.Count(t => t.Status.Equals("Open", StringComparison.OrdinalIgnoreCase));
            ViewBag.ClosedTickets = tickets.Count(t => t.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase));
            return View();
        }

        // GET: Ticket (Index)
        public async Task<IActionResult> Index(string? status)
        {
            var tickets = string.IsNullOrEmpty(status)
                ? await _ticketService.GetAllTicketsAsync()
                : await _ticketService.GetTicketsByStatusAsync(status);

            ViewBag.SelectedStatus = status ?? string.Empty;
            return View(tickets);
        }

        // GET: Ticket/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // GET: Ticket/Create
        public IActionResult Create()
        {
            var ticket = new Ticket
            {
                Status = "Open", // Hardcoded
                CreatedDate = DateTime.Now
            };
            return View(ticket);
        }

        // POST: Ticket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            ticket.Status = "Open"; // Force hardcoded Status to Open
            ticket.CreatedDate = DateTime.Now;

            ModelState.Remove(nameof(ticket.Status));

            if (ModelState.IsValid)
            {
                await _ticketService.CreateTicketAsync(ticket);
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // GET: Ticket/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // POST: Ticket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket ticket)
        {
            if (id != ticket.Id)
            {
                return BadRequest();
            }

            var validStatuses = new[] { "Open", "In Progress", "Closed" };
            if (!validStatuses.Contains(ticket.Status))
            {
                ModelState.AddModelError(nameof(ticket.Status), "Status must be Open, In Progress, or Closed.");
            }

            var validPriorities = new[] { "Low", "Medium", "High" };
            if (!validPriorities.Contains(ticket.Priority))
            {
                ModelState.AddModelError(nameof(ticket.Priority), "Priority must be Low, Medium, or High.");
            }

            if (ModelState.IsValid)
            {
                await _ticketService.UpdateTicketAsync(id, ticket);
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // POST: Ticket/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            await _ticketService.DeleteTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
