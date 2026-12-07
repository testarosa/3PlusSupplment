namespace PlusWebApi.Services;

public static class ApEdiFormatting
{
    public const int DescriptionLength = 30;

    public static string Description(string? value)
    {
        var text = value?.Trim() ?? string.Empty;
        if (text.Length <= DescriptionLength) return text;
        var length = DescriptionLength;
        if (char.IsHighSurrogate(text[length - 1]) && char.IsLowSurrogate(text[length])) length--;
        return text[..length];
    }
}
