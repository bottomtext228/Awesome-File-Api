namespace backend.Interfaces
{
    public interface IFileHelper
    {
        List<string> GetAllFiles();
        string GetFilePath(string fileName);
        List<string> GetMissingFiles(IEnumerable<string> fileNames);
        List<string> GetDuplicateFiles(IEnumerable<string> fileNames);
    }
}