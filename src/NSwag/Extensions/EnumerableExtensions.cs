using System;
using System.Collections.Generic;
using NSwag.Constants;

namespace NSwag.Extensions
{
    public static class EnumerableExtensions
    {
        public static bool IsTypeScriptBaseType(this string typeToCheck)
        {
            if (string.IsNullOrWhiteSpace(typeToCheck))
                return false;

            // Remove all whitespace for easier comparison
            var normalizedType = typeToCheck.Replace(" ", "");

            // Check direct match
            if (Constant.TsBaseType.Contains(normalizedType))
                return true;

            // Check for nullable or undefined variants (e.g., "type|null" or "type|undefined")
            var typeParts = normalizedType.Split(['|'], StringSplitOptions.RemoveEmptyEntries);

            if (typeParts.Length == 2)
            {
                var mainType = typeParts[0];
                var modifier = typeParts[1];

                return Constant.TsBaseType.Contains(mainType) &&
                       modifier is "null" or "undefined";
            }

            return false;
        }

        public static void ForEach<T>(this IEnumerable<T> enumerable, Action<T> action)
        {
            foreach (var item in enumerable)
            {
                action(item);
            }
        }

        public static void AddIfNot<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, value);
            }
        }

        public static void AddOrReplace<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
            {
                dictionary[key] = value;
            }
        }
    }
}