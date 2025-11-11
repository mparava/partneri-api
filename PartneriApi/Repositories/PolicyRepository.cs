using Dapper;
using PartneriApi.Models;
using Microsoft.Data.SqlClient;

namespace PartneriApi.Repositories;

public class PolicyRepository : IPolicyRepository
{
    private readonly string _connectionString;

    public PolicyRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException("DefaultConnection");
    }

    public async Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, PartnerId, PolicyNumber, PolicyAmount, CreatedAtUtc
            FROM Policies
            WHERE PartnerId = @PartnerId
            ORDER BY CreatedAtUtc DESC";
        
        return await connection.QueryAsync<Policy>(sql, new { PartnerId = partnerId });
    }

    public async Task<int> CreatePolicyAsync(CreatePolicyDto policy)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            INSERT INTO Policies (PartnerId, PolicyNumber, PolicyAmount)
            VALUES (@PartnerId, @PolicyNumber, @PolicyAmount);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.ExecuteScalarAsync<int>(sql, policy);
    }
}
