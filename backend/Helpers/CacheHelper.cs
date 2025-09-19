using System.Security.Cryptography;
using System.Text;


namespace backend.Helpers
{
    public class CacheHelper
    {
        public static string CreateCacheKey(IEnumerable<string> fileNames)
        {
            var sorted = string.Join(';', fileNames.OrderBy(e => e));
            var bytes = Encoding.UTF8.GetBytes(sorted);
            var hash = MD5.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}