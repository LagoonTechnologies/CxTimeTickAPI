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

        public async Task<List<SyncResultItem>> SyncAttendanceBatchAsync(Guid companyKey, List<JsonElement> dataArray)
        {
            if (companyKey == Guid.Empty)
                throw new ArgumentException("Company key cannot be empty", nameof(companyKey));

            if (dataArray == null || dataArray.Count == 0)
                throw new ArgumentException("Data array cannot be empty", nameof(dataArray));

            var company = await _companyRepository.GetByCompanyKeyAsync(companyKey);

            if (company == null)
                throw new KeyNotFoundException($"Company not found with key {companyKey}");

            if (!company.IsSyncEnabled)
                throw new InvalidOperationException("Sync is disabled for this company");

            _logger.LogInformation("Processing batch of {Count} records for company {CompanyId}",
                dataArray.Count, company.CompanyId);

            var results = new List<SyncResultItem>();

            foreach (var data in dataArray)
            {
                try
                {
                    var jsonPayload = data.GetRawText();

                    // Get the original ID from the JSON
                    long originalId = 0;
                    if (data.TryGetProperty("id", out var idProperty))
                    {
                        originalId = idProperty.GetInt64();
                    }

                    if (originalId == 0)
                    {
                        _logger.LogWarning("Record missing 'id' field, skipping");
                        continue;
                    }

                    var recordId = await _companyRepository.SyncAttendanceRecordAsync(company.CompanyId, jsonPayload);

                    results.Add(new SyncResultItem
                    {
                        Id = originalId,
                        RecordId = recordId
                    });

                    _logger.LogInformation("✓ Record ID {Id} → RecordId {RecordId}", originalId, recordId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to sync record");
                }
            }

            _logger.LogInformation("Batch sync completed: {Count} records synced", results.Count);

            return results;
        }
    }
}
