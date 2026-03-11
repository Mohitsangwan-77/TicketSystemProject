using TicketSystem.Helpers;
using TicketSystem.Models;

namespace TicketSystem.Repository.IRepository
{
    public interface ICategoryRepository
    {
        Task<ApiResponse> GetAllAsync();
        Task<ApiResponse> GetByIdAsync(int id);
        Task<ApiResponse> GetByNameAsync(string name);
        Task<ApiResponse> AddAsync(Categories categories);
        Task<ApiResponse> UpdateAsync(Categories categories);
        Task<ApiResponse> DeleteAsync(int id);
    }
}
