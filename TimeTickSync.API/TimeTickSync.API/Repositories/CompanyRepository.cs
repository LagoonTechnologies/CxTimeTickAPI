using Microsoft.EntityFrameworkCore;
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

        //public async Task<SyncRecord> AddSyncRecordAsync(SyncRecord syncRecord)
        //{
        //    await _context.SyncRecords.AddAsync(syncRecord);
        //    await _context.SaveChangesAsync();
        //    return syncRecord;
        //}
    }
}
