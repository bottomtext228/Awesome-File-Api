using backend.Results;

namespace backend.Errors
{
    public class FileErrors
    {
        private const string Prefix = "File";

        public static Error NotFound(IEnumerable<string> fileNames)
        {
            return Error.NotFound(Prefix, $"The following files not found: {string.Join(", ", fileNames)}");
        }

        public static Error NoFiles()
        {
            return Error.BadRequest(Prefix, $"No files provided.");
        }

        public static Error DuplicateFiles(IEnumerable<string> fileNames)
        {
            return Error.BadRequest(Prefix, $"The following files are duplicates: {string.Join(", ", fileNames)}");
        }
    }
}