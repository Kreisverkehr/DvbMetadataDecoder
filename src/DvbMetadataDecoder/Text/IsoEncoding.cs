using System.Text;

namespace Kreisverkehr.DvbMetadataDecoder.Text;

public sealed class IsoEncodingProvider : EncodingProvider
{
    public static IsoEncodingProvider Instance { get; } = new();

    private IsoEncodingProvider()
    {
    }

    public override Encoding? GetEncoding(int codepage)
    {
        return codepage switch
        {
            Iso885910Encoding.CODE_PAGE_ID => Iso885910Encoding.Instance,
            Iso885911Encoding.CODE_PAGE_ID => Iso885911Encoding.Instance,
            Iso885914Encoding.CODE_PAGE_ID => Iso885914Encoding.Instance,
            _ => null
        };
    }

    public override Encoding? GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
    {
        return codepage switch
        {
            Iso885910Encoding.CODE_PAGE_ID => new Iso885910Encoding(encoderFallback, decoderFallback),
            Iso885911Encoding.CODE_PAGE_ID => new Iso885911Encoding(encoderFallback, decoderFallback),
            Iso885914Encoding.CODE_PAGE_ID => new Iso885914Encoding(encoderFallback, decoderFallback),
            _ => null
        };
    }

    public override Encoding? GetEncoding(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return GetEncoding(GetCodePage(name));
    }

    public override Encoding? GetEncoding(string name, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
    {
        ArgumentNullException.ThrowIfNull(name);

        return GetCodePage(name) switch
        {
            Iso885910Encoding.CODE_PAGE_ID => new Iso885910Encoding(encoderFallback, decoderFallback),
            Iso885911Encoding.CODE_PAGE_ID => new Iso885911Encoding(encoderFallback, decoderFallback),
            Iso885914Encoding.CODE_PAGE_ID => new Iso885914Encoding(encoderFallback, decoderFallback),
            _ => null
        };
    }

    public override IEnumerable<EncodingInfo> GetEncodings()
        =>
        [
            new(this, Iso885910Encoding.CODE_PAGE_ID, Iso885910Encoding.Instance.WebName, Iso885910Encoding.Instance.EncodingName),
            new(this, Iso885911Encoding.CODE_PAGE_ID, Iso885911Encoding.Instance.WebName, Iso885911Encoding.Instance.EncodingName),
            new(this, Iso885914Encoding.CODE_PAGE_ID, Iso885914Encoding.Instance.WebName, Iso885914Encoding.Instance.EncodingName)
        ];

    private static int GetCodePage(string name)
    {
        return name.ToLowerInvariant() switch
        {
            "iso-8859-10" or "iso8859-10" or "iso_ir_157" or "latin-6" or "latin6" or "l6" or "csisolatin6"
                => Iso885910Encoding.CODE_PAGE_ID,
            "iso-8859-11" or "iso8859-11" or "iso_ir_166" or "iso_8859-11:2001" or "tis-620" or "tis620" or "thai" or "csiso11thai"
                => Iso885911Encoding.CODE_PAGE_ID,
            "iso-8859-14" or "iso8859-14" or "iso_ir_199" or "latin-8" or "latin8" or "l8"
                => Iso885914Encoding.CODE_PAGE_ID,
            _ => 0
        };
    }
}

public class Iso885910Encoding(EncoderFallback? encoderFallback = null, DecoderFallback? decoderFallback = null)
    : IsoEncoding(CODE_PAGE_ID, encoderFallback, decoderFallback)
{
    public const int CODE_PAGE_ID = 28600;

    public static Iso885910Encoding Instance { get; } = new();

    public override string WebName => "iso-8859-10";

    public override string EncodingName => "Latin 6 (ISO)";

    protected override string HighCharacters =>
        "\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087" +
        "\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F" +
        "\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097" +
        "\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +
        "\u00A0\u0104\u0112\u0122\u012A\u0128\u0136\u00A7" +
        "\u013B\u0110\u0160\u0166\u017D\u00AD\u016A\u014A" +
        "\u00B0\u0105\u0113\u0123\u012B\u0129\u0137\u00B7" +
        "\u013C\u0111\u0161\u0167\u017E\u2015\u016B\u014B" +
        "\u0100\u00C1\u00C2\u00C3\u00C4\u00C5\u00C6\u012E" +
        "\u010C\u00C9\u0118\u00CB\u0116\u00CD\u00CE\u00CF" +
        "\u00D0\u0145\u014C\u00D3\u00D4\u00D5\u00D6\u0168" +
        "\u00D8\u0172\u00DA\u00DB\u00DC\u00DD\u00DE\u00DF" +
        "\u0101\u00E1\u00E2\u00E3\u00E4\u00E5\u00E6\u012F" +
        "\u010D\u00E9\u0119\u00EB\u0117\u00ED\u00EE\u00EF" +
        "\u00F0\u0146\u014D\u00F3\u00F4\u00F5\u00F6\u0169" +
        "\u00F8\u0173\u00FA\u00FB\u00FC\u00FD\u00FE\u0138";
}

public class Iso885911Encoding(EncoderFallback? encoderFallback = null, DecoderFallback? decoderFallback = null)
    : IsoEncoding(CODE_PAGE_ID, encoderFallback, decoderFallback)
{
    public const int CODE_PAGE_ID = 28601;

    public static Iso885911Encoding Instance { get; } = new();

    public override string WebName => "iso-8859-11";

    public override string EncodingName => "Thai (ISO)";

    protected override string HighCharacters =>
        "\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087" +
        "\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F" +
        "\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097" +
        "\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +
        "\u00A0\u0E01\u0E02\u0E03\u0E04\u0E05\u0E06\u0E07" +
        "\u0E08\u0E09\u0E0A\u0E0B\u0E0C\u0E0D\u0E0E\u0E0F" +
        "\u0E10\u0E11\u0E12\u0E13\u0E14\u0E15\u0E16\u0E17" +
        "\u0E18\u0E19\u0E1A\u0E1B\u0E1C\u0E1D\u0E1E\u0E1F" +
        "\u0E20\u0E21\u0E22\u0E23\u0E24\u0E25\u0E26\u0E27" +
        "\u0E28\u0E29\u0E2A\u0E2B\u0E2C\u0E2D\u0E2E\u0E2F" +
        "\u0E30\u0E31\u0E32\u0E33\u0E34\u0E35\u0E36\u0E37" +
        "\u0E38\u0E39\u0E3A\uFFFD\uFFFD\uFFFD\uFFFD\u0E3F" +
        "\u0E40\u0E41\u0E42\u0E43\u0E44\u0E45\u0E46\u0E47" +
        "\u0E48\u0E49\u0E4A\u0E4B\u0E4C\u0E4D\u0E4E\u0E4F" +
        "\u0E50\u0E51\u0E52\u0E53\u0E54\u0E55\u0E56\u0E57" +
        "\u0E58\u0E59\u0E5A\u0E5B\uFFFD\uFFFD\uFFFD\uFFFD";
}

public class Iso885914Encoding(EncoderFallback? encoderFallback = null, DecoderFallback? decoderFallback = null) 
    : IsoEncoding(CODE_PAGE_ID, encoderFallback, decoderFallback)
{
    public const int CODE_PAGE_ID = 28604;

    public static Iso885914Encoding Instance { get; } = new();

    public override string WebName => "iso-8859-14";

    public override string EncodingName => "Latin 8 (ISO)";

    protected override string HighCharacters =>
        "\u0080\u0081\u0082\u0083\u0084\u0085\u0086\u0087" +
        "\u0088\u0089\u008A\u008B\u008C\u008D\u008E\u008F" +
        "\u0090\u0091\u0092\u0093\u0094\u0095\u0096\u0097" +
        "\u0098\u0099\u009A\u009B\u009C\u009D\u009E\u009F" +
        "\u00A0\u1E02\u1E03\u00A3\u010A\u010B\u1E0A\u00A7" +
        "\u1E80\u00A9\u1E82\u1E0B\u1EF2\u00AD\u00AE\u0178" +
        "\u1E1E\u1E1F\u0120\u0121\u1E40\u1E41\u00B6\u1E56" +
        "\u1E81\u1E57\u1E83\u1E60\u1EF3\u1E84\u1E85\u1E61" +
        "\u00C0\u00C1\u00C2\u00C3\u00C4\u00C5\u00C6\u00C7" +
        "\u00C8\u00C9\u00CA\u00CB\u00CC\u00CD\u00CE\u00CF" +
        "\u0174\u00D1\u00D2\u00D3\u00D4\u00D5\u00D6\u1E6A" +
        "\u00D8\u00D9\u00DA\u00DB\u00DC\u00DD\u0176\u00DF" +
        "\u00E0\u00E1\u00E2\u00E3\u00E4\u00E5\u00E6\u00E7" +
        "\u00E8\u00E9\u00EA\u00EB\u00EC\u00ED\u00EE\u00EF" +
        "\u0175\u00F1\u00F2\u00F3\u00F4\u00F5\u00F6\u1E6B" +
        "\u00F8\u00F9\u00FA\u00FB\u00FC\u00FD\u0177\u00FF";
}

public abstract class IsoEncoding : Encoding
{
    // Marks byte positions that must be handled through the decoder fallback.
    private const char UNMAPPED_CHARACTER = '\uFFFD';

    // Mapping for chars 0x80 bis 0xFF.
    protected abstract string HighCharacters { get; }

    private readonly Lazy<Dictionary<char, byte>> _reverseMapping;

    public IsoEncoding(int codePage, EncoderFallback? encoderFallback = null, DecoderFallback? decoderFallback = null)
        : base(codePage, encoderFallback ?? EncoderFallback.ReplacementFallback, decoderFallback ?? DecoderFallback.ReplacementFallback)
    {
        _reverseMapping = new(CreateReverseMapping, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public override bool IsSingleByte => true;

    public override Encoder GetEncoder() => new IsoEncoder(this);

    public override Decoder GetDecoder() => new IsoDecoder(this);

    private Dictionary<char, byte> CreateReverseMapping()
    {
        var mapping = new Dictionary<char, byte>(256);

        for (var i = 0; i < 128; i++)
            mapping.Add((char)i, (byte)i);

        for (var i = 0; i < HighCharacters.Length; i++)
        {
            if (HighCharacters[i] != UNMAPPED_CHARACTER)
                mapping.Add(HighCharacters[i], (byte)(i + 128));
        }

        return mapping;
    }

    private bool TryDecode(byte value, out char result)
    {
        result = value < 128 ? (char)value : HighCharacters[value - 128];
        return result != UNMAPPED_CHARACTER;
    }

    private bool TryEncode(char value, out byte result)
    {
        return _reverseMapping.Value.TryGetValue(value, out result);
    }

    public override int GetByteCount(
        char[] chars,
        int index,
        int count)
    {
        ArgumentNullException.ThrowIfNull(chars);
        ValidateRange(chars.Length, index, count);

        return GetEncoder().GetByteCount(chars, index, count, true);
    }

    public override int GetBytes(
        char[] chars,
        int charIndex,
        int charCount,
        byte[] bytes,
        int byteIndex)
    {
        ArgumentNullException.ThrowIfNull(chars);
        ArgumentNullException.ThrowIfNull(bytes);

        ValidateRange(chars.Length, charIndex, charCount);

        return GetEncoder().GetBytes(
            chars, charIndex, charCount,
            bytes, byteIndex, true);
    }

    public override int GetCharCount(
        byte[] bytes,
        int index,
        int count)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        ValidateRange(bytes.Length, index, count);

        return CountCharacters(bytes, index, count, DecoderFallback);
    }

    public override int GetChars(
        byte[] bytes,
        int byteIndex,
        int byteCount,
        char[] chars,
        int charIndex)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        ArgumentNullException.ThrowIfNull(chars);

        ValidateRange(bytes.Length, byteIndex, byteCount);

        return DecodeBytes(bytes, byteIndex, byteCount, chars, charIndex, DecoderFallback);
    }

    public override int GetMaxByteCount(int charCount)
    {
        if (charCount < 0)
            throw new ArgumentOutOfRangeException(nameof(charCount));

        return checked(charCount * Math.Max(1, EncoderFallback.MaxCharCount));
    }

    public override int GetMaxCharCount(int byteCount)
    {
        if (byteCount < 0)
            throw new ArgumentOutOfRangeException(nameof(byteCount));

        return checked(byteCount * Math.Max(1, DecoderFallback.MaxCharCount));
    }

    private static void ValidateRange(int length, int index, int count)
    {
        if (index < 0 || count < 0 || index > length - count)
            throw new ArgumentOutOfRangeException();
    }

    private int CountCharacters(byte[] bytes, int index, int count, DecoderFallback fallback)
    {
        var fallbackBuffer = fallback.CreateFallbackBuffer();
        var characterCount = 0;

        for (var i = 0; i < count; i++)
        {
            if (TryDecode(bytes[index + i], out _))
            {
                characterCount++;
                continue;
            }

            if (!fallbackBuffer.Fallback(bytes, index + i))
                throw new DecoderFallbackException(
                    $"Byte 0x{bytes[index + i]:X2} is not valid in {WebName}.");

            while (fallbackBuffer.Remaining > 0)
            {
                fallbackBuffer.GetNextChar();
                characterCount++;
            }
        }

        return characterCount;
    }

    private int DecodeBytes(
        byte[] bytes,
        int byteIndex,
        int byteCount,
        char[] chars,
        int charIndex,
        DecoderFallback fallback)
    {
        if (charIndex < 0 || charIndex > chars.Length)
            throw new ArgumentOutOfRangeException(nameof(charIndex));

        var required = CountCharacters(bytes, byteIndex, byteCount, fallback);
        if (required > chars.Length - charIndex)
            throw new ArgumentException("The output buffer is too small.", nameof(chars));

        var fallbackBuffer = fallback.CreateFallbackBuffer();
        var charsWritten = 0;

        for (var i = 0; i < byteCount; i++)
        {
            if (TryDecode(bytes[byteIndex + i], out var decoded))
            {
                chars[charIndex + charsWritten++] = decoded;
                continue;
            }

            if (!fallbackBuffer.Fallback(bytes, byteIndex + i))
                throw new DecoderFallbackException(
                    $"Byte 0x{bytes[byteIndex + i]:X2} is not valid in {WebName}.");

            while (fallbackBuffer.Remaining > 0)
                chars[charIndex + charsWritten++] = fallbackBuffer.GetNextChar();
        }

        return charsWritten;
    }

    private sealed class IsoEncoder : Encoder
    {
        private readonly IsoEncoding _encoding;
        private char? _pendingHighSurrogate;

        public IsoEncoder(IsoEncoding encoding)
        {
            _encoding = encoding;
            Fallback = encoding.EncoderFallback;
        }

        public override int GetByteCount(
            char[] chars,
            int index,
            int count,
            bool flush)
        {
            ArgumentNullException.ThrowIfNull(chars);
            ValidateRange(chars.Length, index, count);

            return Encode(chars, index, count, flush, out _).Count;
        }

        public override int GetBytes(
            char[] chars,
            int charIndex,
            int charCount,
            byte[] bytes,
            int byteIndex,
            bool flush)
        {
            ArgumentNullException.ThrowIfNull(chars);
            ArgumentNullException.ThrowIfNull(bytes);

            ValidateRange(chars.Length, charIndex, charCount);

            var result = Encode(
                chars,
                charIndex,
                charCount,
                flush,
                out var pendingHighSurrogate);

            if (byteIndex < 0 || byteIndex > bytes.Length)
                throw new ArgumentOutOfRangeException(nameof(byteIndex));

            if (result.Count > bytes.Length - byteIndex)
                throw new ArgumentException(
                    "The output buffer is too small.",
                    nameof(bytes));

            result.CopyTo(bytes, byteIndex);

            _pendingHighSurrogate = pendingHighSurrogate;

            return result.Count;
        }

        private List<byte> Encode(
            char[] chars,
            int index,
            int count,
            bool flush,
            out char? pendingHighSurrogate)
        {
            var result = new List<byte>(count);
            var fallback = Fallback
                ?? throw new InvalidOperationException("Encoder fallback is not set.");
            var fallbackBuffer = fallback.CreateFallbackBuffer();

            var pending = _pendingHighSurrogate;
            var end = index + count;
            pendingHighSurrogate = null;

            void AddFallback(char value, int charIndex)
            {
                if (!fallbackBuffer.Fallback(value, charIndex))
                    throw new EncoderFallbackException(
                        "Recursive encoder fallback detected.");

                while (fallbackBuffer.Remaining > 0)
                {
                    var fallbackChar = fallbackBuffer.GetNextChar();

                    if (!_encoding.TryEncode(fallbackChar, out var encoded))
                        throw new EncoderFallbackException(
                            $"Fallback character U+{(int)fallbackChar:X4} " +
                            $"cannot be encoded in {_encoding.WebName}.");

                    result.Add(encoded);
                }
            }

            void AddFallbackPair(char high, char low, int charIndex)
            {
                if (!fallbackBuffer.Fallback(high, low, charIndex))
                    throw new EncoderFallbackException(
                        "Recursive encoder fallback detected.");

                while (fallbackBuffer.Remaining > 0)
                {
                    var fallbackChar = fallbackBuffer.GetNextChar();

                    if (!_encoding.TryEncode(fallbackChar, out var encoded))
                        throw new EncoderFallbackException(
                            $"Fallback character U+{(int)fallbackChar:X4} " +
                            $"cannot be encoded in {_encoding.WebName}.");

                    result.Add(encoded);
                }
            }

            void ProcessCharacter(char value, int charIndex)
            {
                if (_encoding.TryEncode(value, out var encoded))
                {
                    result.Add(encoded);
                    return;
                }

                AddFallback(value, charIndex);
            }

            var i = index;

            if (pending.HasValue)
            {
                if (i < end && char.IsLowSurrogate(chars[i]))
                {
                    AddFallbackPair(pending.Value, chars[i], i);
                    i++;
                }
                else if (i < end || flush)
                {
                    AddFallback(pending.Value, 0);
                }
                else
                {
                    pendingHighSurrogate = pending;
                }
            }

            while (i < end)
            {
                var current = chars[i];

                if (char.IsHighSurrogate(current))
                {
                    if (i + 1 < end)
                    {
                        if (char.IsLowSurrogate(chars[i + 1]))
                        {
                            AddFallbackPair(current, chars[i + 1], i);
                            i += 2;
                            continue;
                        }

                        AddFallback(current, i);
                        i++;
                        continue;
                    }

                    if (flush)
                        AddFallback(current, i);
                    else
                        pendingHighSurrogate = current;

                    i++;
                    continue;
                }

                ProcessCharacter(current, i);
                i++;
            }

            return result;
        }

        public override void Reset()
        {
            _pendingHighSurrogate = null;
            base.Reset();
        }

        public override void Convert(
            char[] chars,
            int charIndex,
            int charCount,
            byte[] bytes,
            int byteIndex,
            int byteCount,
            bool flush,
            out int charsUsed,
            out int bytesUsed,
            out bool completed)
        {
            ArgumentNullException.ThrowIfNull(chars);
            ArgumentNullException.ThrowIfNull(bytes);

            ValidateRange(chars.Length, charIndex, charCount);
            ValidateRange(bytes.Length, byteIndex, byteCount);

            charsUsed = 0;
            bytesUsed = 0;
            completed = false;

            for (var length = charCount; length >= 0; length--)
            {
                var shouldFlush = flush && length == charCount;

                var required = GetByteCount(
                    chars, charIndex, length, shouldFlush);

                if (required > byteCount)
                    continue;

                bytesUsed = GetBytes(
                    chars,
                    charIndex,
                    length,
                    bytes,
                    byteIndex,
                    shouldFlush);

                charsUsed = length;
                completed = charsUsed == charCount;

                return;
            }
        }
    }

    private sealed class IsoDecoder : Decoder
    {
        private readonly IsoEncoding _encoding;

        public IsoDecoder(IsoEncoding encoding)
        {
            _encoding = encoding;
            Fallback = encoding.DecoderFallback;
        }

        public override int GetCharCount(
            byte[] bytes,
            int index,
            int count)
        {
            ArgumentNullException.ThrowIfNull(bytes);
            ValidateRange(bytes.Length, index, count);

            return _encoding.CountCharacters(bytes, index, count, Fallback
                ?? throw new InvalidOperationException("Decoder fallback is not set."));
        }

        public override int GetChars(
            byte[] bytes,
            int byteIndex,
            int byteCount,
            char[] chars,
            int charIndex)
        {
            ArgumentNullException.ThrowIfNull(bytes);
            ArgumentNullException.ThrowIfNull(chars);

            ValidateRange(bytes.Length, byteIndex, byteCount);

            return _encoding.DecodeBytes(
                bytes,
                byteIndex,
                byteCount,
                chars,
                charIndex,
                Fallback ?? throw new InvalidOperationException("Decoder fallback is not set."));
        }

        public override void Reset()
        {
            base.Reset();
        }
    }
}