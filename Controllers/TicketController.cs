using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketSystem.Data;
using TicketSystem.DTOs;
using TicketSystem.Models;
using TicketSystem.Repository.IRepository;

namespace TicketSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ITicketRespository _ticketRepository;
        public TicketController(ApplicationDbContext context,ITicketRespository ticketRespository)
        {
            _context = context;
            _ticketRepository = ticketRespository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ticket=await _ticketRepository.GetAllTicketsAsync();
            return Ok(ticket);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            Guid userId = Guid.Parse(userIdClaim);

            var result = await _ticketRepository.CreateTicketAsync(dto, userId);

            return Ok(result);
        }
     
        
    }
}
