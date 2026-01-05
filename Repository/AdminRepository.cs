using BazarAPI.Interface;
using BazarAPI.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

public class AdminRepository : IAdminRepository
{ 
    private readonly IDbConnection _db;
    private readonly IConfiguration _config;

    public AdminRepository(IDbConnection db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<List<CustomerWithAmountDto>> GetAllCustomersAsync(int? userId, string? name)
    {
        var parameters = new DynamicParameters();

        parameters.Add("@UserId", userId);
        parameters.Add("@Name", name);

        var result = await _db.QueryAsync<CustomerWithAmountDto>(
            "sp_GetAllCustomers",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return result.ToList();
    }
}
