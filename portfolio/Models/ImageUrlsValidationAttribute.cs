
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace portfolio.Models;

public class ImageUrlsValidationAttribute : ValidationAttribute
{
    private static readonly Regex UrlPattern = new(
        @"^https?://\S+$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not string urls)
        {
            return false;
        }

        var lines = urls
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line));

        foreach (var url in lines)
        {
            if (!Regex.IsMatch(url, UrlPattern.ToString()))
            {
                return false;
            }
        }

        return true;
    }

    public override string FormatErrorMessage(string name)
    {
        return "Every image URL must be a valid HTTP or HTTPS URL, with one URL per line.";
    }
}
