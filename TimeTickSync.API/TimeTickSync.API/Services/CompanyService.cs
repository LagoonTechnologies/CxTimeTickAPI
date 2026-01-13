using TimeTickSync.API.DTOs;
using TimeTickSync.API.Repositories;

namespace TimeTickSync.API.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(ICompanyRepository companyRepository, ILogger<CompanyService> logger)
        {
            _companyRepository = companyRepository;
            _logger = logger;
        }

        public async Task<SyncConfigResponseDto> GetSyncConfigAsync(Guid companyKey)
        {
            var company = await _companyRepository.GetByCompanyKeyAsync(companyKey);

            if (company == null)
            {
                throw new KeyNotFoundException($"Company not found with key: {companyKey}");
            }

            return new SyncConfigResponseDto
            {
                AreaAlias = company.AreaAlias,
                IsSyncEnabled = company.IsSyncEnabled
            };
        }

        //public async Task<SyncDataResponseDto> SaveSyncDataAsync(Guid companyKey, object syncData)
        //{
        //    if (companyKey == Guid.Empty)
        //    {
        //        throw new ArgumentException("Company key cannot be empty", nameof(companyKey));
        //    }

        //    if (syncData == null)
        //    {
        //        throw new ArgumentNullException(nameof(syncData), "Sync data cannot be null");
        //    }

        //    var company = await _companyRepository.GetByCompanyKeyAsync(companyKey);

        //    if (company == null)
        //    {
        //        throw new KeyNotFoundException($"Company not found with key: {companyKey}");
        //    }

        //    if (!company.IsSyncEnabled)
        //    {
        //        throw new InvalidOperationException("Sync is disabled for this company");
        //    }

        //    // Serialize sync data to JSON
        //    var jsonPayload = JsonSerializer.Serialize(syncData, new JsonSerializerOptions
        //    {
        //        WriteIndented = false,
        //        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        //    });

        //    var syncRecord = new SyncRecord
        //    {
        //        CompanyId = company.CompanyId,
        //        JsonPayload = jsonPayload,
        //        SyncedDate = DateTime.UtcNow
        //    };

        //    var savedRecord = await _companyRepository.AddSyncRecordAsync(syncRecord);

        //    _logger.LogInformation($"Sync data saved for company {company.CompanyId}, record ID: {savedRecord.Id}");

        //    return new SyncDataResponseDto
        //    {
        //        RecordId = savedRecord.Id,
        //        SyncedDate = savedRecord.SyncedDate
        //    };
        //}
    }
}
