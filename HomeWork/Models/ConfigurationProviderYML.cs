namespace HomeWork.Models;

public class ConfigurationProviderYml(ConfigurationSourseYml source) : FileConfigurationProvider(source)
{
    public override void Load(Stream stream)
    {
        using var reader = new StreamReader(stream);
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? section = null;
        int sectionIndent = 0;
        int lineNumber = 0;

        while (reader.ReadLine() is { } line)
        {
            lineNumber++;
            string text = line.TrimStart(' ');
            int indent = line.Length - text.Length;
            if (text.Length == 0 || text.StartsWith('#'))
                continue;

            int separator = text.IndexOf(':');
            if (separator < 1 || (separator + 1 < text.Length && !char.IsWhiteSpace(text[separator + 1])))
                throw Error(lineNumber, "ожидалась запись «ключ: значение».");

            string key = text[..separator].TrimEnd(' ');
            if (key.Length == 0 || !key.All(character => char.IsLetterOrDigit(character) || character is '_' or '-'))
                throw Error(lineNumber, "недопустимое имя ключа.");

            string valueText = text[(separator + 1)..].Trim();
            if (indent == 0)
            {
                section = null;
                sectionIndent = 0;
                if (valueText.Length == 0 || valueText.StartsWith('#'))
                    section = key;
            }
            else
            {
                if (section is null || (sectionIndent != 0 && indent != sectionIndent))
                    throw Error(lineNumber, "неверный отступ.");

                sectionIndent = indent;
                key = $"{section}:{key}";
            }

            if (!keys.Add(key))
                throw Error(lineNumber, $"ключ «{key}» указан повторно.");

            if (indent > 0 || section is null)
                values[key] = ReadValue(valueText, lineNumber);
        }

        Data = values;
    }

    private static string ReadValue(string value, int lineNumber)
    {
        if (value.StartsWith('#'))
            return string.Empty;

        if (value.StartsWith('"') || value.StartsWith('\''))
        {
            int closingQuote = value.IndexOf(value[0], 1);
            if (closingQuote < 0)
                throw Error(lineNumber, "не закрыта кавычка.");

            string rest = value[(closingQuote + 1)..];
            if (rest.Length > 0 && (!char.IsWhiteSpace(rest[0]) || !rest.TrimStart().StartsWith('#')))
                throw Error(lineNumber, "после закрывающей кавычки допустим только комментарий.");

            return value[1..closingQuote];
        }

        int comment = value.IndexOf(" #", StringComparison.Ordinal);
        if (comment >= 0)
            value = value[..comment].TrimEnd();

        if (value.Length > 0 && ("[{]}|>&*!%@`".Contains(value[0]) ||
            value == "-" || value.StartsWith("- ") || value.Contains(": ") || value.EndsWith(':')))
            throw Error(lineNumber, "ожидалось простое значение.");

        return value;
    }

    private static FormatException Error(int lineNumber, string message) =>
        new($"Ошибка YML в строке {lineNumber}: {message}");
}
