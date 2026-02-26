using System.Text.RegularExpressions;

namespace BGame.Services.Common.Tools.StringsAndIntegers.StringValidator;

public static class StringValidator
{
    public static bool IsValidIrPhoneNumber(this string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        string cleaned = phone.Trim();

        // حذف فاصله و نشانه‌های غیرعددی (به جز +)
        cleaned = Regex.Replace(cleaned, @"[^\d+]", "");

        // پترن‌های معتبر:
        // 1. 09XXXXXXXXX (11 رقم)
        const string pattern = @"^09[0-9]{9}$";

        return Regex.IsMatch(cleaned, pattern);
    }
    
    public static bool IsValidEmail(this string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        email = email.Trim();

        const string emailPattern =
            @"^[\w.%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

        return Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase);
    }
    
    public static bool IsValidIrNationalId(this string nationalId)
    {
        if (string.IsNullOrWhiteSpace(nationalId))
            return false;

        nationalId = nationalId.Trim();

        // فقط عدد مجاز است
        if (!Regex.IsMatch(nationalId, @"^\d{10}$"))
            return false;

        // الگوهای تکراری نامعتبر
        string[] invalidPatterns =
        {
            "0000000000", "1111111111", "2222222222",
            "3333333333", "4444444444", "5555555555",
            "6666666666", "7777777777", "8888888888",
            "9999999999"
        };

        if (invalidPatterns.Contains(nationalId))
            return false;

        var digits = nationalId.Select(c => c - '0').ToArray();

        int checksum = digits[9];
        int sum =
            digits[0] * 10 +
            digits[1] * 9 +
            digits[2] * 8 +
            digits[3] * 7 +
            digits[4] * 6 +
            digits[5] * 5 +
            digits[6] * 4 +
            digits[7] * 3 +
            digits[8] * 2;

        int remainder = sum % 11;

        return (remainder < 2 && checksum == remainder) ||
               (remainder >= 2 && checksum == 11 - remainder);
    }  
    public static bool IsOnlyDigits(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        input = input.Trim();

        // فقط اعداد ۰ تا ۹
        return Regex.IsMatch(input, @"^\d+$");
    }

    public static bool IsValidLandLinePhoneNumber(this string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        string cleaned = phone.Trim();

        // حذف فاصله و نشانه‌های غیرعددی (به جز +)
        cleaned = Regex.Replace(cleaned, @"[^\d+]", "");

        // پترن‌های معتبر:
        // 1. 0XXXXXXXXXX (11 رقم)
        const string pattern = @"^0[0-9]{10}$";

        return Regex.IsMatch(cleaned, pattern);
    }
}