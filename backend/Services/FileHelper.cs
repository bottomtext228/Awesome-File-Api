using backend.Interfaces;
using backend.Options;
using Microsoft.Extensions.Options;

namespace backend.Helpers
{
    public class FileHelper : IFileHelper
    {
        private readonly string _filesDirectory;

        public FileHelper(IOptions<FilesOptions> options)
        {
            _filesDirectory = options.Value.FilesDirectory;
        }

        public List<string> GetAllFiles()
        {
            return Directory.EnumerateFiles(_filesDirectory)
             .Select(Path.GetFileName)
             .OrderBy(e => e)
             .ToList()!;
        }
        
        public string GetFilePath(string fileName)
        {
            return Path.Combine(_filesDirectory, fileName);
        }

        public List<string> GetMissingFiles(IEnumerable<string> fileNames)
        {
            return fileNames.Where(f => !File.Exists(GetFilePath(f))).ToList();
        }

        public List<string> GetDuplicateFiles(IEnumerable<string> fileNames)
        {
            return fileNames
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key).ToList();
        }
    }
}