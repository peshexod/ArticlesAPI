using System.Security.Cryptography;
using System.Text;

namespace ArticlesAPI.Core.Utils;

public static class TagsetHashCalculator
{
    public static string CalculateHash(IEnumerable<int> tagIds)
    {
        var sortedIds = tagIds.OrderBy(x => x).ToList();
        var concatenated = string.Join(",", sortedIds);
        
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(concatenated));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
    
    public static string GenerateSectionTitle(IEnumerable<string> tagNames, int maxLength = 1024)
    {
        var sortedNames = tagNames.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        var title = string.Join(", ", sortedNames);
        
        if (title.Length > maxLength)
        {
            title = title.Substring(0, maxLength - 3) + "...";
        }
        
        return title;
    }
}
