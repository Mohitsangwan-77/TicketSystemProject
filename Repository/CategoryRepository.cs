using Microsoft.EntityFrameworkCore;
using System.Net;
using TicketSystem.Data;
using TicketSystem.Helpers;
using TicketSystem.Models;
using TicketSystem.Repository.IRepository;

namespace TicketSystem.Repository
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse> AddAsync(Categories categories)
        {
            var response = new ApiResponse();
            try
            {
                await _context.Categories.AddAsync(categories);
                await _context.SaveChangesAsync();
                response.StatusCode = HttpStatusCode.OK.ToString();
                response.IsSuccess = true;
                response.Message = "category Add Successfully";
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"Internal Server Error{ex.Message}";
                response.Data = null;
            }
            return response;


        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var response = new ApiResponse();
            try
            {
                var category = await _context.Categories.FirstOrDefaultAsync();
                if (category == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound.ToString();
                    response.IsSuccess = false;
                    response.Message = "Category is not found";
                    return response;
                }
                category.IsActive = false;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"Internal Server Error{ex.Message}";
                response.Data = null;
            }
            return response;

        }
           
        

        public async Task<ApiResponse> GetAllAsync()
        {
            var response = new ApiResponse();
            try
            {
                var categories = await _context.Categories.Where(x => x.IsActive).Select(c => new Categories()
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive
                }).ToListAsync();

                response.StatusCode = HttpStatusCode.OK.ToString();
                response.IsSuccess = true;
                response.Message = "Categories fetched successfully.";
                response.Data = categories;

            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"Internal server error {ex.Message}";
                response.Data = null;

            }
            return response;
        }
        

        public async Task<ApiResponse> GetByIdAsync(int id)
        {
            var response = new ApiResponse();
            try
            {
                var categories = await _context.Categories.Where(x => x.Id == id).Select(c => new Categories()
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive
                }).FirstOrDefaultAsync();
                if (categories == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound.ToString();
                    response.IsSuccess = false;
                    response.Message = "Category is not found";
                    return response;
                }
                response.StatusCode = HttpStatusCode.OK.ToString();
                response.IsSuccess = true;
                response.Message = "Category fetched successfully";
                response.Data = categories;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"Internal Server error{ex.Message}";
                response.Data = null;
            }
            return response;
        }
        

        public async Task<ApiResponse> GetByNameAsync(string name)
        {
            var response = new ApiResponse();
            try
            {
                var category = await _context.Categories.Where(x => x.Name.ToLower() == name.ToLower()).Select(c => new Categories()
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsActive = c.IsActive,
                }).FirstOrDefaultAsync();

                if (category == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound.ToString();
                    response.IsSuccess = false;
                    response.Message = "Category is not found";
                    return response;
                }
                response.StatusCode = HttpStatusCode.OK.ToString();
                response.IsSuccess = true;
                response.Message = "Category fetched successfully";
                response.Data = category;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"Internal Server Error{ex.Message}";
                response.Data = null;

            }
            return response;
        }
        

        public async Task<ApiResponse> UpdateAsync(Categories categories)
        {
            var response = new ApiResponse();
            try
            {
                _context.Categories.Update(categories);
                await _context.SaveChangesAsync();
                response.StatusCode = HttpStatusCode.OK.ToString();
                response.IsSuccess = true;
                response.Message = "Category successfully updated";

            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError.ToString();
                response.IsSuccess = false;
                response.Message = $"internal server error{ex.Message}";

            }
            return response;
        }
    }
}
