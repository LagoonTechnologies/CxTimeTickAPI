using System.Text.Json;
namespace TimeTickSync.API.DTOs
{
    public class SyncDataRequestDto
    {
        public JsonElement Data { get; set; }
    }
}
