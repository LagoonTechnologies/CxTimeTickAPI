using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TimeTickSync.API.DTOs;
using TimeTickSync.API.Services;

namespace TimeTickSync.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SyncController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ILogger<SyncController> _logger;
        private const string COMPANY_KEY_HEADER = "x-company-key";

        public SyncController(ICompanyService companyService, ILogger<SyncController> logger)
        {
            _companyService = companyService;
            _logger = logger;
        }

        [HttpGet("config")]
        [ProducesResponseType(typeof(SyncConfigResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSyncConfig()
        {
            try
            {
                bool isCompanyKeyValid = ValidateCompanyKey(out var companyKey, out var errorResult);
                if (!isCompanyKeyValid) return errorResult!;

                var syncConfig = await _companyService.GetSyncConfigAsync(companyKey);

                return Ok(syncConfig);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetSyncConfig: {ex.Message}");
                return StatusCode(500, new ApiErrorResponse
                {
                    Message = $"An unexpected error occurred: {ex.Message}",
                });
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(SyncDataResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SyncData([FromBody] SyncDataRequestDto request)
        {
            try
            {
                bool isCompanyKeyValid = ValidateCompanyKey(out var companyKey, out var errorResult);
                if (!isCompanyKeyValid) return errorResult!;

                if (request?.Data.ValueKind == JsonValueKind.Undefined ||
                    request?.Data.ValueKind == JsonValueKind.Null)
                {
                    return BadRequest(new ApiErrorResponse
                    {
                        Message = "Data cannot be empty",
                    });
                }

                if (request?.Data.ValueKind != JsonValueKind.Object)
                {
                    return BadRequest(new ApiErrorResponse
                    {
                        Message = "Data must be a JSON object",
                    });
                }

                _logger.LogInformation(
                    "Syncing record for company {CompanyKey}",
                    companyKey
                );

                var result = await _companyService.SyncAttendanceDataAsync(companyKey, request.Data);

                return CreatedAtAction(nameof(GetSyncConfig), result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SaveSyncData: {ex.Message}");
                return StatusCode(500, new ApiErrorResponse
                {
                    Message = $"An unexpected error occurred: {ex.Message}",
                });
            }
        }

        #region Private Helper Methods

        private bool ValidateCompanyKey(out Guid companyKey, out IActionResult? errorResult)
        {
            companyKey = Guid.Empty;
            errorResult = null;

            if (!Request.Headers.TryGetValue(COMPANY_KEY_HEADER, out var header) ||
                !Guid.TryParse(header, out companyKey) ||
                companyKey == Guid.Empty)
            {
                _logger.LogWarning($"Invalid or missing company key: {header}");

                errorResult = Unauthorized(new ApiErrorResponse
                {
                    Message = "Invalid or missing company key",
                });

                return false;
            }

            return true;
        }

        #endregion
    }
}
