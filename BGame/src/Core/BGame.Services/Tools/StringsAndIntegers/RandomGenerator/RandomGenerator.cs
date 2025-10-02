
namespace BGame.Services.Tools.StringsAndIntegers.Randomgenerator;

public static class RandomGenerator 
{
    private const string AlphanumericChars =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    public static string Alphanumeric(int length)
    {
        var base64 = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        var filtered = new string(base64.Where(c =>
                AlphanumericChars.Contains(c)).ToArray());
        
        while (filtered.Length < length)
        {
            base64 = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            filtered += new string(base64.Where(c =>
                AlphanumericChars.Contains(c)).ToArray());
        }

        return filtered.Substring(0, length);
    }
}