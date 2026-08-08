using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;

namespace HelpDesk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketRepository _repository;

        public TicketController(ITicketRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("All")]
        public async Task<ActionResult<List<Ticket>>> GetAll()
        {
            var tickets = await _repository.GetAllTicketsAsync();
            return Ok(tickets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Ticket>> GetById(int id)
        {
            var ticket = await _repository.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return Ok(ticket);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] Ticket? ticket)
        {
            if (ticket == null)
            {
                return BadRequest("Ticket is null");
            }
            var createdId = await _repository.CreateTicketAsync(ticket);
            return Ok(createdId);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Ticket? ticket)
        {
            if (ticket == null || ticket.Id != id)
            {
                return BadRequest("Invalid ticket data or ID mismatch");
            }
            var existing = await _repository.GetTicketByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }
            await _repository.UpdateTicketAsync(ticket);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repository.GetTicketByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }
            await _repository.DeleteTicketAsync(id);
            return Ok();
        }

        [HttpGet("Status/{status}")]
        public async Task<ActionResult<List<Ticket>>> GetByStatus(string status)
        {
            var tickets = await _repository.GetTicketsByStatusAsync(status);
            return Ok(tickets);
        }
    }
}
