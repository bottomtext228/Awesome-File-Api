using System.ComponentModel.DataAnnotations;

namespace backend.Options
{
    public class FilesOptions
    {
        [Required]
        public string FilesDirectory { get; set; } = string.Empty;
        [Required]
        public string ArchiveDirectory { get; set; } = string.Empty;
    }
}