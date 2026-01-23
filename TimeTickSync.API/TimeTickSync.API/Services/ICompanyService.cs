using System.Text.Json;
using TimeTickSync.API.DTOs;

namespace TimeTickSync.API.Services
{
    public interface ICompanyService
    {
        Task<SyncConfigResponseDto> GetSyncConfigAsync(Guid companyKey);
        Task<SyncDataResponseDto> SyncAttendanceDataAsync(Guid companyKey, JsonElement data);
    }
}
