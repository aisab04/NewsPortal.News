using System.Text;
using System.Text.RegularExpressions;

namespace NewsPortal.News.Domain.Common;

public sealed record Slug
{
    public const int MaxLength = 220;

    private static readonly Regex ValidPattern = new("^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.Compiled);
    private static readonly Regex MultipleDashes = new("-{2,}", RegexOptions.Compiled);

    public string Value { get; }

    private Slug(string value) => Value = value;

    public static Slug Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Slug ne smije biti prazan.");

        if (value.Length > MaxLength)
            throw new DomainException($"Slug može imati najviše {MaxLength} znakova.");

        if (!ValidPattern.IsMatch(value))
            throw new DomainException("Slug smije sadržavati samo mala slova, brojeve i crtice.");

        return new Slug(value);
    }

    public static Slug FromTitle(string title)
    {
        var text = title.Trim().ToLowerInvariant()
            .Replace("č", "c").Replace("ć", "c")
            .Replace("š", "s").Replace("ž", "z").Replace("đ", "dj");

        var builder = new StringBuilder();
        foreach (var ch in text)
            builder.Append(char.IsAsciiLetterOrDigit(ch) ? ch : '-');

        var slug = MultipleDashes.Replace(builder.ToString(), "-").Trim('-');

        if (slug.Length > MaxLength)
            slug = slug[..MaxLength].Trim('-');

        return Create(slug);
    }

    public override string ToString() => Value;
}
