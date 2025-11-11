using Dapper;
using PartneriApi.Models;
using Microsoft.Data.SqlClient;

namespace PartneriApi.Repositories;

public class PartnerRepository : IPartnerRepository
{
    private readonly string _connectionString;

    public PartnerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new ArgumentNullException("DefaultConnection");
    }

    public async Task<IEnumerable<PartnerSummary>> GetAllPartnersAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, FirstName, LastName, FullName, Address, PartnerNumber, CroatianPIN,
                   PartnerTypeId, PartnerTypeName, CreatedAtUtc, CreateByUser, IsForeign,
                   ExternalCode, Gender, PolicyCount, TotalPolicyAmount, IsHighRisk
            FROM vw_PartnerSummary
            ORDER BY CreatedAtUtc DESC";
        
        return await connection.QueryAsync<PartnerSummary>(sql);
    }

    public async Task<Partner?> GetPartnerByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, FirstName, LastName, Address, PartnerNumber, CroatianPIN,
                   PartnerTypeId, CreatedAtUtc, CreateByUser, IsForeign, ExternalCode, Gender
            FROM Partners
            WHERE Id = @Id";
        
        return await connection.QueryFirstOrDefaultAsync<Partner>(sql, new { Id = id });
    }

    public async Task<PartnerSummary?> GetPartnerSummaryByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            SELECT Id, FirstName, LastName, FullName, Address, PartnerNumber, CroatianPIN,
                   PartnerTypeId, PartnerTypeName, CreatedAtUtc, CreateByUser, IsForeign,
                   ExternalCode, Gender, PolicyCount, TotalPolicyAmount, IsHighRisk
            FROM vw_PartnerSummary
            WHERE Id = @Id";
        
        return await connection.QueryFirstOrDefaultAsync<PartnerSummary>(sql, new { Id = id });
    }

    public async Task<int> CreatePartnerAsync(CreatePartnerDto partner)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"
            INSERT INTO Partners (FirstName, LastName, Address, PartnerNumber, CroatianPIN,
                                 PartnerTypeId, CreateByUser, IsForeign, ExternalCode, Gender)
            VALUES (@FirstName, @LastName, @Address, @PartnerNumber, @CroatianPIN,
                   @PartnerTypeId, @CreateByUser, @IsForeign, @ExternalCode, @Gender);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        return await connection.ExecuteScalarAsync<int>(sql, partner);
    }

    public async Task<bool> ExternalCodeExistsAsync(string externalCode)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "SELECT COUNT(1) FROM Partners WHERE ExternalCode = @ExternalCode";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { ExternalCode = externalCode });
        return count > 0;
    }

    public async Task<bool> PartnerNumberExistsAsync(string partnerNumber)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "SELECT COUNT(1) FROM Partners WHERE PartnerNumber = @PartnerNumber";
        var count = await connection.ExecuteScalarAsync<int>(sql, new { PartnerNumber = partnerNumber });
        return count > 0;
    }
}
