using System.Globalization;

namespace Ainsworth.Extensions.Tests;

[TestClass]
[ExcludeFromCodeCoverage]
public class CharExtensionsTests {

    private const string Samples = "\0\t Aaz7-\u00BD\u0301\u0665\u2028\u20AC\u2163\U00010400\U0001D7D9\uFFFF";

    [TestMethod]
    public void ClassifiesIndividualCodeUnits() {
        foreach (var c in Samples) {
            Assert.AreEqual(char.GetNumericValue(c), c.GetNumericValue());
            Assert.AreEqual(char.GetUnicodeCategory(c), c.GetUnicodeCategory());
            Assert.AreEqual(char.IsControl(c), c.IsControl());
            Assert.AreEqual(char.IsDigit(c), c.IsDigit());
            Assert.AreEqual(char.IsHighSurrogate(c), c.IsHighSurrogate());
            Assert.AreEqual(char.IsLetter(c), c.IsLetter());
            Assert.AreEqual(char.IsLetterOrDigit(c), c.IsLetterOrDigit());
            Assert.AreEqual(char.IsLower(c), c.IsLower());
            Assert.AreEqual(char.IsLowSurrogate(c), c.IsLowSurrogate());
            Assert.AreEqual(char.IsNumber(c), c.IsNumber());
            Assert.AreEqual(char.IsPunctuation(c), c.IsPunctuation());
            Assert.AreEqual(char.IsSeparator(c), c.IsSeparator());
            Assert.AreEqual(char.IsSurrogate(c), c.IsSurrogate());
            Assert.AreEqual(char.IsSymbol(c), c.IsSymbol());
            Assert.AreEqual(char.IsUpper(c), c.IsUpper());
            Assert.AreEqual(char.IsWhiteSpace(c), c.IsWhiteSpace());
        }
    }

    [TestMethod]
    public void ClassifiesAtStringIndexIncludingSurrogatePairs() {
        for (var i = 0; i < Samples.Length; i++) {
            Assert.AreEqual(char.GetNumericValue(Samples, i), Samples.GetNumericValue(i));
            Assert.AreEqual(char.GetUnicodeCategory(Samples, i), Samples.GetUnicodeCategory(i));
            Assert.AreEqual(char.IsControl(Samples, i), Samples.IsControl(i));
            Assert.AreEqual(char.IsDigit(Samples, i), Samples.IsDigit(i));
            Assert.AreEqual(char.IsHighSurrogate(Samples, i), Samples.IsHighSurrogate(i));
            Assert.AreEqual(char.IsLetter(Samples, i), Samples.IsLetter(i));
            Assert.AreEqual(char.IsLetterOrDigit(Samples, i), Samples.IsLetterOrDigit(i));
            Assert.AreEqual(char.IsLower(Samples, i), Samples.IsLower(i));
            Assert.AreEqual(char.IsLowSurrogate(Samples, i), Samples.IsLowSurrogate(i));
            Assert.AreEqual(char.IsNumber(Samples, i), Samples.IsNumber(i));
            Assert.AreEqual(char.IsPunctuation(Samples, i), Samples.IsPunctuation(i));
            Assert.AreEqual(char.IsSeparator(Samples, i), Samples.IsSeparator(i));
            Assert.AreEqual(char.IsSurrogate(Samples, i), Samples.IsSurrogate(i));
            Assert.AreEqual(char.IsSymbol(Samples, i), Samples.IsSymbol(i));
            Assert.AreEqual(char.IsUpper(Samples, i), Samples.IsUpper(i));
            Assert.AreEqual(char.IsWhiteSpace(Samples, i), Samples.IsWhiteSpace(i));
            Assert.AreEqual(char.IsSurrogatePair(Samples, i), Samples.IsSurrogatePair(i));
        }
    }

    // The net8.0 test run exercises the netstandard2.0 assembly.
#if NET10_0_OR_GREATER
    [TestMethod]
    public void ClassifiesAsciiBoundariesAndNonAsciiDigits() {
        foreach (var c in "\0 /09:@AFGZ[\u0060afgz{\u007F\u0080\u0665\uFF10") {
            Assert.AreEqual(char.IsAscii(c), c.IsAscii());
            Assert.AreEqual(char.IsAsciiDigit(c), c.IsAsciiDigit());
            Assert.AreEqual(char.IsAsciiHexDigit(c), c.IsAsciiHexDigit());
            Assert.AreEqual(char.IsAsciiHexDigitLower(c), c.IsAsciiHexDigitLower());
            Assert.AreEqual(char.IsAsciiHexDigitUpper(c), c.IsAsciiHexDigitUpper());
            Assert.AreEqual(char.IsAsciiLetter(c), c.IsAsciiLetter());
            Assert.AreEqual(char.IsAsciiLetterLower(c), c.IsAsciiLetterLower());
            Assert.AreEqual(char.IsAsciiLetterOrDigit(c), c.IsAsciiLetterOrDigit());
            Assert.AreEqual(char.IsAsciiLetterUpper(c), c.IsAsciiLetterUpper());
            Assert.AreEqual(char.IsBetween(c, 'A', 'F'), c.IsBetween('A', 'F'));
        }
    }
#endif

    [TestMethod]
    public void ConvertsUtf32AtBmpAndSupplementaryBoundaries() {
        foreach (var codePoint in new[] { 0, 0xD7FF, 0xE000, 0xFFFF, 0x10000, 0x10FFFF }) {
            var text = codePoint.ConvertFromUtf32();
            Assert.AreEqual(char.ConvertFromUtf32(codePoint), text);
            Assert.AreEqual(codePoint, ("x" + text).ConvertToUtf32(1));
            if (text.Length == 2) {
                Assert.IsTrue(text[0].IsSurrogatePair(text[1]));
                Assert.IsFalse(text[1].IsSurrogatePair(text[0]));
                Assert.AreEqual(codePoint, text[0].ConvertToUtf32(text[1]));
            }
        }
    }

    [TestMethod]
    public void PreservesInvalidCodePointAndIndexErrors() {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => 0xD800.ConvertFromUtf32());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => 'a'.ConvertToUtf32('b'));
        Assert.ThrowsExactly<ArgumentException>(() => "\uD800".ConvertToUtf32(0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => "x".IsLetter(1));
        Assert.ThrowsExactly<ArgumentNullException>(() => ((string)null!).IsDigit(0));
    }

    [TestMethod]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo",
        Justification = "The parameterless overloads must follow the current culture.")]
    public void UsesRequestedCasingCulture() {
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        foreach (var c in "iI\u0130\u0131") {
            Assert.AreEqual(char.ToLower(c, CultureInfo.CurrentCulture), c.ToLower());
            Assert.AreEqual(char.ToUpper(c, CultureInfo.CurrentCulture), c.ToUpper());
            Assert.AreEqual(char.ToLower(c, turkish), c.ToLower(turkish));
            Assert.AreEqual(char.ToUpper(c, turkish), c.ToUpper(turkish));
            Assert.AreEqual(char.ToLowerInvariant(c), c.ToLowerInvariant());
            Assert.AreEqual(char.ToUpperInvariant(c), c.ToUpperInvariant());
        }
    }

    [TestMethod]
    public void ParsesExactlyOneCodeUnit() {
        Assert.AreEqual('x', "x".ParseChar());
        Assert.ThrowsExactly<FormatException>(() => "ab".ParseChar());

        foreach (var text in new[] { null, "", "x", "\0", "ab", "\U00010400" }) {
            var success = char.TryParse(text, out var expected);
            Assert.AreEqual(success, text.TryParseChar(out var actual));
            Assert.AreEqual(expected, actual);
        }
    }
}
