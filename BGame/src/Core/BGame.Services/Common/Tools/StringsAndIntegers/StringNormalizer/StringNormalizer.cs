namespace BGame.Services.Common.Tools.StringsAndIntegers.StringNormalizer;

public static class StringNormalizer
{
    public static string NormalizeForCompare(this string value)
        => value.Trim().ToLowerInvariant();
}