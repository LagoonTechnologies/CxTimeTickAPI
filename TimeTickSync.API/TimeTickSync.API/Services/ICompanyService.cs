using TimeTickSync.API.DTOs;

namespace TimeTickSync.API.Services
{
    public interface ICompanyService
    {
        Task<SyncConfigResponseDto> GetSyncConfigAsync(Guid companyKey);
        //Task<SyncDataResponseDto> SaveSyncDataAsync(Guid companyKey, object syncData);
    }
}
