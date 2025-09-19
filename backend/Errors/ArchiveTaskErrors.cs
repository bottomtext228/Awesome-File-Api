using backend.Results;

namespace backend.Errors
{
    public class ArchiveTaskErrors
    {
        private const string Prefix = "ArchiveTask";

        public static Error NotFound(Guid id)
        {
            return Error.NotFound(Prefix, $"Archive task with ID {id} not found.");
        }

        public static Error NotReady(Guid id)
        {
            return Error.BadRequest(Prefix, $"Archive task with ID {id} not ready");
        }
    }
}