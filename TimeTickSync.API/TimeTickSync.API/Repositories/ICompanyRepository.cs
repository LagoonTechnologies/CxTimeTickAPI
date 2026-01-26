using TimeTickSync.API.DTOs;
using TimeTickSync.API.Models;

namespace TimeTickSync.API.Repositories
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByCompanyKeyAsync(Guid companyKey);
        Task<long> SyncAttendanceRecordAsync(int companyId, string jsonPayload);
    }
}
