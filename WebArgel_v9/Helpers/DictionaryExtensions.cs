using System.Globalization;
using System.Text;

namespace WebArgel_v9.Helpers
{
    public static class DictionaryExtensions
    {
        public static string GetString(this IDictionary<string, object> row, string key)
        {
            return row.TryGetValue(key, out var value) && value != null
                ? value.ToString()
                : string.Empty;
        }
        public static string FixedLenght(string value, int length)
        {
            return (value ?? string.Empty)
                    .PadRight(length)   // complète avec espaces
                    .Substring(0, length); // coupe si dépasse
        }
        public static void stringsAccents<T>(this IEnumerable<T> data, params string[] propertiesToClean)
        {
            var props = typeof(T).GetProperties()
                                 .Where(p => p.PropertyType == typeof(string)
                                          && propertiesToClean.Contains(p.Name));

            foreach (var item in data)
            {
                foreach (var prop in props)
                {
                    var value = prop.GetValue(item) as string;
                    if (!string.IsNullOrEmpty(value))
                    {
                        prop.SetValue(item, ReplaceAccentsStrict(value));
                    }
                }
            }
        }
        public static string ReplaceAccentsStrict(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var result = new StringBuilder(input.Length);

            foreach (char c in input)
            {
                var normalized = c.ToString().Normalize(NormalizationForm.FormD);

                bool isAccented = normalized.Any(ch =>
                    Char.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark);

                if (isAccented)
                    result.Append(' ');
                else
                    result.Append(c);
            }

            return result.ToString();
        }
    }
}
