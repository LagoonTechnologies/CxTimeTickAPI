using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using TimeTickSync.API.Data;
using TimeTickSync.API.Models;

namespace TimeTickSync.API.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _context;

        public CompanyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Company?> GetByCompanyKeyAsync(Guid companyKey)
        {
            return await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyKey == companyKey);
        }

        public async Task<long> SyncAttendanceRecordAsync(int companyId, string jsonPayload)
        {
            var companyIdParam = new SqlParameter("@CompanyId", companyId);
            var jsonParam = new SqlParameter("@JsonPayload", jsonPayload);
            var recordIdParam = new SqlParameter
            {
                ParameterName = "@RecordId",
                SqlDbType = SqlDbType.BigInt,
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [dbo].[sp_SyncAttendanceData] @CompanyId, @JsonPayload, @RecordId OUTPUT",
                companyIdParam,
                jsonParam,
                recordIdParam);

            return (long)recordIdParam.Value;
        }
    }
}
