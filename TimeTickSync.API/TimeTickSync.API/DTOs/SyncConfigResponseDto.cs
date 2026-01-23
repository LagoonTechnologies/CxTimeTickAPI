namespace TimeTickSync.API.DTOs
{
    public class SyncConfigResponseDto
    {
        public required string AreaAlias { get; set; }
        public bool IsSyncEnabled { get; set; }
    }
}
