using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net;
using TicketSystem.Data;
using TicketSystem.DTOs;
using TicketSystem.Helpers;
using TicketSystem.Models;
using TicketSystem.Repository.IRepository;

namespace TicketSystem.Repository
{
    public class TicketRepository :ITicketRespository
    {
        private readonly ApplicationDbContext _context;
        public TicketRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<ApiResponse> AssignTicketAsync(AssignTicketDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse> CloseTicketAsync(int ticketId)
        {
            throw new NotImplementedException();
        }


        public async Task<ApiResponse> CreateTicketAsync(CreateTicketDto dto, Guid userId)
        {
            var response = new ApiResponse();

            try
            {
                var ticket = new Tickets
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    CategoryId = dto.CategoryId,
                    Priority = dto.Priority,
                    Status = "OPEN",
                    CreatedByUserId=userId,
                    CreatedAt = DateTime.UtcNow
                   
                };



                await _context.Tickets.AddAsync(ticket);
                await _context.SaveChangesAsync();

                response.IsSuccess = true;
                response.Message = "Ticket Created";
                response.Data = ticket;
                response.StatusCode = HttpStatusCode.OK.ToString();
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message;
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
            }

            return response;
        }

        

        public async Task<ApiResponse> GetAllTicketsAsync()
        {
            var response = new ApiResponse();

            var tickets = await _context.Tickets.ToListAsync();

            response.IsSuccess = true;
            response.Data = tickets;

            return response;


        }

        public Task<ApiResponse> GetMyTicketsAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse> ResolveTicketAsync(int ticketId)
        {
            throw new NotImplementedException();
        }

        public Task<ApiResponse> StartTicketAsync(int ticketId)
        {
            throw new NotImplementedException();
        }
    }
}
