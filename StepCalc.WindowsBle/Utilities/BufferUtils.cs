using Windows.Storage.Streams;

namespace StepCalc.WindowsBle.Utilities;

internal static class BufferUtils
{
    public static byte[] ToByteArray(IBuffer buffer)
    {
        var bytes = new byte[buffer.Length];

        using var reader = DataReader.FromBuffer(buffer);
        reader.ReadBytes(bytes);

        return bytes;
    }
    
    public static IBuffer ToBuffer(byte[] bytes)
    {
        var writer = new DataWriter();
        writer.WriteBytes(bytes);
        return writer.DetachBuffer();
    }
    
    public static string FormatBluetoothAddress(ulong bluetoothAddress)
    {
        return string.Join(":",
            Enumerable.Range(0, 6)
                .Reverse()
                .Select(i => ((bluetoothAddress >> (i * 8)) & 0xff).ToString("X2")));
    }
}