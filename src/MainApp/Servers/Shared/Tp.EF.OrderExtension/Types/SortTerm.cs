using System.ComponentModel;
using System.Globalization;

namespace TP.EF.OrderExtension.Types;

[TypeConverter(typeof(SortTermConverter))]
public record SortTerm(string Category, bool Asc = true);

public sealed class SortTermConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
                    Console.WriteLine($"debug sort ");

        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        SortTerm? sortTerm = null;
        if (value is string key)
        {
            key = key.Trim();
            bool asc = !key.StartsWith('-');
            string category = asc ? key : key[1..];
            if (!string.IsNullOrEmpty(category)) sortTerm = new SortTerm(category, asc);
            Console.WriteLine($"debug sort {asc}");
        }
        return sortTerm ??  base.ConvertFrom(context, culture, value);
    }
}