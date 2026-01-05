using BazarAPI.Model;

namespace BazarAPI.Interface
{
    public interface IAdminRepository
    {
        Task<List<CustomerWithAmountDto>> GetAllCustomersAsync(int? userId, string? name);
    }
}
