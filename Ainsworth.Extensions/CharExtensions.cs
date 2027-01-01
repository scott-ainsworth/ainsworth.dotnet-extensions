using System.Globalization;

namespace Ainsworth.Extensions;

/// <summary>Extension methods for character classification, conversion and parsing.</summary>
public static class CharExtensions {

    #region UTF-32 conversion

    /// <inheritdoc cref="char.ConvertFromUtf32(int)"/>
    public static string ConvertFromUtf32(this int utf32) => char.ConvertFromUtf32(utf32);

    /// <inheritdoc cref="char.ConvertToUtf32(char, char)"/>
    public static int ConvertToUtf32(this char highSurrogate, char lowSurrogate) =>
        char.ConvertToUtf32(highSurrogate, lowSurrogate);

    /// <inheritdoc cref="char.ConvertToUtf32(string, int)"/>
    public static int ConvertToUtf32(this string s, int index) => char.ConvertToUtf32(s, index);

    #endregion
    #region Unicode classification

    /// <inheritdoc cref="char.GetNumericValue(char)"/>
    public static double GetNumericValue(this char c) => char.GetNumericValue(c);

    /// <inheritdoc cref="char.GetNumericValue(string, int)"/>
    public static double GetNumericValue(this string s, int index) => char.GetNumericValue(s, index);

    /// <inheritdoc cref="char.GetUnicodeCategory(char)"/>
    public static UnicodeCategory GetUnicodeCategory(this char c) => char.GetUnicodeCategory(c);

    /// <inheritdoc cref="char.GetUnicodeCategory(string, int)"/>
    public static UnicodeCategory GetUnicodeCategory(this string s, int index) =>
        char.GetUnicodeCategory(s, index);

    /// <inheritdoc cref="char.IsControl(char)"/>
    public static bool IsControl(this char c) => char.IsControl(c);

    /// <inheritdoc cref="char.IsControl(string, int)"/>
    public static bool IsControl(this string s, int index) => char.IsControl(s, index);

    /// <inheritdoc cref="char.IsDigit(char)"/>
    public static bool IsDigit(this char c) => char.IsDigit(c);

    /// <inheritdoc cref="char.IsDigit(string, int)"/>
    public static bool IsDigit(this string s, int index) => char.IsDigit(s, index);

    /// <inheritdoc cref="char.IsHighSurrogate(char)"/>
    public static bool IsHighSurrogate(this char c) => char.IsHighSurrogate(c);

    /// <inheritdoc cref="char.IsHighSurrogate(string, int)"/>
    public static bool IsHighSurrogate(this string s, int index) => char.IsHighSurrogate(s, index);

    /// <inheritdoc cref="char.IsLetter(char)"/>
    public static bool IsLetter(this char c) => char.IsLetter(c);

    /// <inheritdoc cref="char.IsLetter(string, int)"/>
    public static bool IsLetter(this string s, int index) => char.IsLetter(s, index);

    /// <inheritdoc cref="char.IsLetterOrDigit(char)"/>
    public static bool IsLetterOrDigit(this char c) => char.IsLetterOrDigit(c);

    /// <inheritdoc cref="char.IsLetterOrDigit(string, int)"/>
    public static bool IsLetterOrDigit(this string s, int index) => char.IsLetterOrDigit(s, index);

    /// <inheritdoc cref="char.IsLower(char)"/>
    public static bool IsLower(this char c) => char.IsLower(c);

    /// <inheritdoc cref="char.IsLower(string, int)"/>
    public static bool IsLower(this string s, int index) => char.IsLower(s, index);

    /// <inheritdoc cref="char.IsLowSurrogate(char)"/>
    public static bool IsLowSurrogate(this char c) => char.IsLowSurrogate(c);

    /// <inheritdoc cref="char.IsLowSurrogate(string, int)"/>
    public static bool IsLowSurrogate(this string s, int index) => char.IsLowSurrogate(s, index);

    /// <inheritdoc cref="char.IsNumber(char)"/>
    public static bool IsNumber(this char c) => char.IsNumber(c);

    /// <inheritdoc cref="char.IsNumber(string, int)"/>
    public static bool IsNumber(this string s, int index) => char.IsNumber(s, index);

    /// <inheritdoc cref="char.IsPunctuation(char)"/>
    public static bool IsPunctuation(this char c) => char.IsPunctuation(c);

    /// <inheritdoc cref="char.IsPunctuation(string, int)"/>
    public static bool IsPunctuation(this string s, int index) => char.IsPunctuation(s, index);

    /// <inheritdoc cref="char.IsSeparator(char)"/>
    public static bool IsSeparator(this char c) => char.IsSeparator(c);

    /// <inheritdoc cref="char.IsSeparator(string, int)"/>
    public static bool IsSeparator(this string s, int index) => char.IsSeparator(s, index);

    /// <inheritdoc cref="char.IsSurrogate(char)"/>
    public static bool IsSurrogate(this char c) => char.IsSurrogate(c);

    /// <inheritdoc cref="char.IsSurrogate(string, int)"/>
    public static bool IsSurrogate(this string s, int index) => char.IsSurrogate(s, index);

    /// <inheritdoc cref="char.IsSurrogatePair(char, char)"/>
    public static bool IsSurrogatePair(this char highSurrogate, char lowSurrogate) =>
        char.IsSurrogatePair(highSurrogate, lowSurrogate);

    /// <inheritdoc cref="char.IsSurrogatePair(string, int)"/>
    public static bool IsSurrogatePair(this string s, int index) => char.IsSurrogatePair(s, index);

    /// <inheritdoc cref="char.IsSymbol(char)"/>
    public static bool IsSymbol(this char c) => char.IsSymbol(c);

    /// <inheritdoc cref="char.IsSymbol(string, int)"/>
    public static bool IsSymbol(this string s, int index) => char.IsSymbol(s, index);

    /// <inheritdoc cref="char.IsUpper(char)"/>
    public static bool IsUpper(this char c) => char.IsUpper(c);

    /// <inheritdoc cref="char.IsUpper(string, int)"/>
    public static bool IsUpper(this string s, int index) => char.IsUpper(s, index);

    /// <inheritdoc cref="char.IsWhiteSpace(char)"/>
    public static bool IsWhiteSpace(this char c) => char.IsWhiteSpace(c);

    /// <inheritdoc cref="char.IsWhiteSpace(string, int)"/>
    public static bool IsWhiteSpace(this string s, int index) => char.IsWhiteSpace(s, index);

    #endregion

#if NET8_0_OR_GREATER
    /// <inheritdoc cref="char.IsAscii(char)"/>
    public static bool IsAscii(this char c) => char.IsAscii(c);

    /// <inheritdoc cref="char.IsAsciiDigit(char)"/>
    public static bool IsAsciiDigit(this char c) => char.IsAsciiDigit(c);

    /// <inheritdoc cref="char.IsAsciiHexDigit(char)"/>
    public static bool IsAsciiHexDigit(this char c) => char.IsAsciiHexDigit(c);

    /// <inheritdoc cref="char.IsAsciiHexDigitLower(char)"/>
    public static bool IsAsciiHexDigitLower(this char c) => char.IsAsciiHexDigitLower(c);

    /// <inheritdoc cref="char.IsAsciiHexDigitUpper(char)"/>
    public static bool IsAsciiHexDigitUpper(this char c) => char.IsAsciiHexDigitUpper(c);

    /// <inheritdoc cref="char.IsAsciiLetter(char)"/>
    public static bool IsAsciiLetter(this char c) => char.IsAsciiLetter(c);

    /// <inheritdoc cref="char.IsAsciiLetterLower(char)"/>
    public static bool IsAsciiLetterLower(this char c) => char.IsAsciiLetterLower(c);

    /// <inheritdoc cref="char.IsAsciiLetterOrDigit(char)"/>
    public static bool IsAsciiLetterOrDigit(this char c) => char.IsAsciiLetterOrDigit(c);

    /// <inheritdoc cref="char.IsAsciiLetterUpper(char)"/>
    public static bool IsAsciiLetterUpper(this char c) => char.IsAsciiLetterUpper(c);

    /// <inheritdoc cref="char.IsBetween(char, char, char)"/>
    public static bool IsBetween(this char c, char minInclusive, char maxInclusive) =>
        char.IsBetween(c, minInclusive, maxInclusive);
#endif

    #region Parsing

    /// <inheritdoc cref="char.Parse(string)"/>
    public static char ParseChar(this string s) => char.Parse(s);

    /// <inheritdoc cref="char.TryParse(string, out char)"/>
    public static bool TryParseChar(this string? s, out char result) => char.TryParse(s, out result);

    #endregion
    #region Case conversion

    /// <inheritdoc cref="char.ToLower(char)"/>
    public static char ToLower(this char c) => char.ToLower(c, CultureInfo.CurrentCulture);

    /// <inheritdoc cref="char.ToLower(char, CultureInfo)"/>
    public static char ToLower(this char c, CultureInfo culture) => char.ToLower(c, culture);

    /// <inheritdoc cref="char.ToLowerInvariant(char)"/>
    public static char ToLowerInvariant(this char c) => char.ToLowerInvariant(c);

    /// <inheritdoc cref="char.ToUpper(char)"/>
    public static char ToUpper(this char c) => char.ToUpper(c, CultureInfo.CurrentCulture);

    /// <inheritdoc cref="char.ToUpper(char, CultureInfo)"/>
    public static char ToUpper(this char c, CultureInfo culture) => char.ToUpper(c, culture);

    /// <inheritdoc cref="char.ToUpperInvariant(char)"/>
    public static char ToUpperInvariant(this char c) => char.ToUpperInvariant(c);

    #endregion
}
