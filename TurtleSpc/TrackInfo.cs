using System.Buffers;

namespace TurtleSpc;

public record TrackInfo(string Header, string Title, string Artist, string Comment, TimeSpan Length, TimeSpan FadeoutLength)
{
    private static Exception InvalidSpcFile() => new InvalidDataException("Invalid SPC file");
    public static TrackInfo FromSpcFileStream(Stream stream, string defaultTitle)
    {
        var buffer = ArrayPool<char>.Shared.Rent(40);
        try
        {
            using var reader = new BinaryReader(stream);
            stream.Seek(0, SeekOrigin.Begin);
            var headerAmt = reader.Read(buffer, 0, 33);
            if (headerAmt != 33)
                throw InvalidSpcFile();

            stream.Seek(0x21, SeekOrigin.Begin);
            if (reader.ReadUInt16() != 0x1a1a)
                throw InvalidSpcFile();

            var header = new string(buffer, 0, headerAmt);

            return new TrackInfo(header, "", "", "", TimeSpan.Zero, TimeSpan.Zero);
        }
        catch (EndOfStreamException)
        {
            throw new InvalidDataException("Invalid SPC File");
        }
        finally
        {
            ArrayPool<char>.Shared.Return(buffer);
        }
    }
}