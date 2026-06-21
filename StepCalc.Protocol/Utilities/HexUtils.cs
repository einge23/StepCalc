namespace StepCalc.Protocol.Utilities;

public static class HexUtils
{
    public static string ToHex(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length == 0)
        {
            return string.Empty;
        }

        return BitConverter
            .ToString(bytes.ToArray())
            .Replace("-", " ", StringComparison.Ordinal);
    }

    public static byte[] FromHex(string hex)
    {
        var clean = hex
            .Replace(" ", "", StringComparison.Ordinal)
            .Replace("-", "", StringComparison.Ordinal)
            .Replace("0x", "", StringComparison.OrdinalIgnoreCase);

        if (clean.Length % 2 != 0)
        {
            throw new ArgumentException("Hex string must have an even number of characters.", nameof(hex));
        }

        return Convert.FromHexString(clean);
    }
}