using System.Text.Json;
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
                throw new KeyNotFoundException($"Company not found with key {companyKey}");

            return new SyncConfigResponseDto
            {
                AreaAlias = company.AreaAlias,
                IsSyncEnabled = company.IsSyncEnabled
            };
        }

        public async Task<SyncDataResponseDto> SyncAttendanceDataAsync(Guid companyKey, JsonElement data)
        {
            if (companyKey == Guid.Empty)
                throw new ArgumentException("Company key cannot be empty", nameof(companyKey));

            var company = await _companyRepository.GetByCompanyKeyAsync(companyKey);

            if (company == null)
                throw new KeyNotFoundException($"Company not found with key {companyKey}");

            if (!company.IsSyncEnabled)
                throw new InvalidOperationException("Sync is disabled for this company");

            var jsonPayload = data.GetRawText();

            _logger.LogInformation("Processing record for company {CompanyId}", company.CompanyId);

            var recordId = await _companyRepository.SyncAttendanceRecordAsync(company.CompanyId, jsonPayload);

            _logger.LogInformation("Sync completed: Record ID {RecordId}", recordId);

            return new SyncDataResponseDto
            {
                RecordId = recordId
            };
        }
    }
}
