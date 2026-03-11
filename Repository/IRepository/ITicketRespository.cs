using TicketSystem.DTOs;
using TicketSystem.Helpers;
using TicketSystem.Models;

namespace TicketSystem.Repository.IRepository
{
    public interface ITicketRespository
    {
        Task<ApiResponse> CreateTicketAsync(CreateTicketDto dto, Guid userId);

        Task<ApiResponse> GetMyTicketsAsync(string userId);

        Task<ApiResponse> GetAllTicketsAsync();

        Task<ApiResponse> AssignTicketAsync(AssignTicketDto dto);

        Task<ApiResponse> StartTicketAsync(int ticketId);

        Task<ApiResponse> ResolveTicketAsync(int ticketId);

        Task<ApiResponse> CloseTicketAsync(int ticketId);
    }
}
