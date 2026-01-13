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

        public SyncController(ICompanyService companyService, ILogger<SyncController> logger)
        {
            _companyService = companyService;
            _logger = logger;
        }

        [HttpGet("config")]
        [ProducesResponseType(typeof(ApiResponse<SyncConfigResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSyncConfig()
        {
            try
            {
                var validationResult = ValidateCompanyKey(out var companyKey);
                if (validationResult != null) return validationResult;

                var syncConfig = await _companyService.GetSyncConfigAsync(companyKey);

                return Ok(new ApiResponse<SyncConfigResponseDto>
                {
                    Success = true,
                    Message = "Sync configuration retrieved successfully",
                    Data = syncConfig
                });
            }
            catch (KeyNotFoundException)
            {
                return Unauthorized(new ApiErrorResponse
                {
                    Message = "Company not found",
                    ErrorCode = "COMPANY_NOT_FOUND"
                });
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(new ApiErrorResponse
                {
                    Message = ex.Message,
                    ErrorCode = "SYNC_DISABLED"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetSyncConfig: {ex.Message}");
                return StatusCode(500, new ApiErrorResponse
                {
                    Message = "An unexpected error occurred",
                    ErrorCode = "INTERNAL_ERROR"
                });
            }
        }

        //[HttpPost]
        //[ProducesResponseType(typeof(ApiResponse<SyncDataResponseDto>), StatusCodes.Status201Created)]
        //[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        //public async Task<IActionResult> SaveSyncData([FromBody] SyncDataRequestDto request)
        //{
        //    try
        //    {
        //        var validationResult = ValidateCompanyKey(out var companyKey);
        //        if (validationResult != null) return validationResult;

        //        if (request?.SyncData == null)
        //        {
        //            return BadRequest(new ApiErrorResponse
        //            {
        //                Message = "Sync data cannot be empty",
        //                ErrorCode = "EMPTY_SYNC_DATA"
        //            });
        //        }

        //        //var result = await _companyService.SaveSyncDataAsync(companyKey, request.SyncData);

        //        return CreatedAtAction(nameof(GetSyncConfig), new ApiResponse<SyncDataResponseDto>
        //        {
        //            Success = true,
        //            Message = "Sync data saved successfully",
        //            Data = result
        //        });
        //    }
        //    catch (KeyNotFoundException)
        //    {
        //        return Unauthorized(new ApiErrorResponse
        //        {
        //            Message = "Company not found",
        //            ErrorCode = "COMPANY_NOT_FOUND"
        //        });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        return Unauthorized(new ApiErrorResponse
        //        {
        //            Message = ex.Message,
        //            ErrorCode = "SYNC_DISABLED"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError($"Error in SaveSyncData: {ex.Message}");
        //        return StatusCode(500, new ApiErrorResponse
        //        {
        //            Message = "An unexpected error occurred",
        //            ErrorCode = "INTERNAL_ERROR"
        //        });
        //    }
        //}

        #region Private Helper Methods

        private IActionResult ValidateCompanyKey(out Guid companyKey)
        {
            companyKey = Guid.Empty;

            if (!Request.Headers.TryGetValue("X-Company-Key", out var header) ||
                !Guid.TryParse(header, out companyKey) ||
                companyKey == Guid.Empty)
            {
                _logger.LogWarning($"Invalid or missing company key: {header}");
                return Unauthorized(new ApiErrorResponse
                {
                    Message = "Invalid or missing company key",
                    ErrorCode = "INVALID_COMPANY_KEY"
                });
            }

            return null;
        }

        #endregion
    }
}
