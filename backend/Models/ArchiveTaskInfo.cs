namespace backend.Models
{
    public class ArchiveTaskInfo
    {
        required public Guid Id { get; set; }
        required public List<string> FileNames { get; set; }
        required public ArchiveStatus Status { get; set; }
        required public string CacheKey { get; set; }
        required public string ArchiveName { get; set; }
    }
}