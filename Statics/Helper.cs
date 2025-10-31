namespace Statics;

public static class Helper
{
    public static bool IsEven(this int number) { return number % 2 == 0; }
    public static bool IsOdd(this int number) { return number % 2 == 1; }

    public static bool HasDigit(this string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        foreach (var item in text)
        {
            if (char.IsDigit(item))
                return true;
        }
        return false;
    }

    public static bool CheckPassword(this string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length <8)
            return false;

        bool hasDigit = text.Any(char.IsDigit);
        bool hasUpper = text.Any(char.IsUpper);
        bool hasLower = text.Any(char.IsLower);
        return hasDigit && hasUpper && hasLower;
    }

    public static string Capitalize(this string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        text = text.ToLower();
        return char.ToUpper(text[0]) + text[1..];
    }

    public static string CustomSubstring(this string text,int startIndex)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        if (text.Length < startIndex) return "";
        return text[startIndex..];
    }

    public static string CustomSubstring(this string text,int startIndex,int length)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        if (text.Length < startIndex) return "";
        return text[startIndex..(startIndex + length)];
    }

    public static bool CustomContains(this string text, char value)
    {
        if (string.IsNullOrEmpty(text)) return false;

        foreach (var item in text)
        {
            if (item == value)
            {
                return true;
            }
        }
        return false;
    }

    public static bool CustomContains(this string text, string value)
    {
        if (string.IsNullOrEmpty(text)) return false;
        int valueLength = value.Length;
        

        for (int i = 0; i < text.Length-valueLength+1; i++)
        {
            if (text[i..(i + valueLength)] == value) return true;
        }
        return false;
    }
}
