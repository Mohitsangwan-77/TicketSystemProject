using TicketSystem.DTOs;
using TicketSystem.Helpers;

namespace TicketSystem.Repository.IRepository
{
    public interface IAuthRepository
    {
        Task<ApiResponse> RegisterAsync(RegisterDto registerDto);
        Task<ApiResponse> LoginAsync(LoginDto loginDto);
        Task<ApiResponse> GetCurrentUserAsync(string userId);
    }
}
