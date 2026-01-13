using TimeTickSync.API.Models;

namespace TimeTickSync.API.Repositories
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByCompanyKeyAsync(Guid companyKey);
        //Task<SyncRecord> AddSyncRecordAsync(SyncRecord syncRecord);
    }
}
