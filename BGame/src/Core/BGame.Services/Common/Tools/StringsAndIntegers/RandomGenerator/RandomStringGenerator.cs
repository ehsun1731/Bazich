
namespace BGame.Services.Common.Tools.StringsAndIntegers.RandomGenerator;

public static class RandomStringGenerator 
{
    private const string AlphanumericChars =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    public static string Alphanumeric(int length)
    {
        var base64 = Convert.ToBase64String(inArray: Guid.NewGuid().ToByteArray());
        var filtered = new string(value: base64.Where(predicate: c =>
                AlphanumericChars.Contains(value: c)).ToArray());
        
        while (filtered.Length < length)
        {
            base64 = Convert.ToBase64String(inArray: Guid.NewGuid().ToByteArray());
            filtered += new string(value: base64.Where(predicate: c =>
                AlphanumericChars.Contains(value: c)).ToArray());
        }

        return filtered.Substring(startIndex: 0, length: length);
    }

    public static string InviteCode(this string text)
        => "@" + Alphanumeric(10) + "/" + text;

}