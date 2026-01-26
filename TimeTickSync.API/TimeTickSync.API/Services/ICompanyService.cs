using System.Text.Json;
using TimeTickSync.API.DTOs;

namespace TimeTickSync.API.Services
{
    public interface ICompanyService
    {
        Task<SyncConfigResponseDto> GetSyncConfigAsync(Guid companyKey);
        Task<List<SyncResultItem>> SyncAttendanceBatchAsync(Guid companyKey, List<JsonElement> dataArray);
    }
}
