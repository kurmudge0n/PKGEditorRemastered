using System.Text;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides extension methods for reading and writing numeric values, strings, and binary data in streams.
/// </summary>
internal static class StreamExtensions
{

    #region Numeric Stream Operations

    #region Read Operations

    /// <summary>
    /// Reads a signed 8-bit integer from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The signed 8-bit integer read from the stream.</returns>
    public static sbyte ReadInt8(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes and converting them to a signed type.
        return unchecked((sbyte)s.ReadUInt8());
    }

    /// <summary>
    /// Reads one byte from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The byte read from the stream.</returns>
    /// <exception cref="EndOfStreamException">
    /// Thrown if the stream ends before a byte can be read.
    /// </exception>
    public static byte ReadUInt8(this Stream s)
    {
        byte ret;
        byte[] tmp = new byte[1];

        s.ReadExactly(tmp);

        ret = tmp[0];

        return ret;
    }

    /// <summary>
    /// Reads a 16-bit unsigned integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 16-bit unsigned integer read from the stream.</returns>
    public static ushort ReadUInt16LE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes and converting them to an unsigned type.
        return unchecked((ushort)s.ReadInt16LE());
    }

    /// <summary>
    /// Reads a 16-bit signed integer in little-endian byte order.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 16-bit signed integer read from the stream.</returns>
    public static short ReadInt16LE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[2];

        s.ReadExactly(tmp);

        // The first and second bytes are masked with 0x00FF and shifted left by 8 bits to 0xFF00 respectively to
        // ensure that only the relevant bits are used, preventing any potential sign extension issues when
        // converting to a signed short.
        ret = tmp[0] & 0x00FF;
        ret |= (tmp[1] << 8) & 0xFF00;

        return (short)ret;
    }

    /// <summary>
    /// Reads a 16-bit unsigned integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 16-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static ushort ReadUInt16BE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes and converting them to an unsigned type.
        return unchecked((ushort)s.ReadInt16BE());
    }

    /// <summary>
    /// Reads a 16-bit signed integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 16-bit signed integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static short ReadInt16BE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[2];

        s.ReadExactly(tmp);

        // The first and second bytes are masked with 0xFF00 and shifted left by 8 bits to 0x00FF respectively to
        // ensure that only the relevant bits are used, preventing any potential sign extension issues when
        // converting to a signed short.
        ret = (tmp[0] << 8) & 0xFF00;
        ret |= tmp[1] & 0x00FF;

        return (short)ret;
    }

    /// <summary>
    /// Reads a 24-bit unsigned integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 24-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static int ReadUInt24LE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[3];

        s.ReadExactly(tmp);

        // The first, second, and third bytes are masked with 0x0000FF, shifted left by 8 bits to 0x00FF00, and
        // shifted left by 16 bits to 0xFF0000 respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[0] & 0x0000FF;
        ret |= (tmp[1] << 8) & 0x00FF00;
        ret |= (tmp[2] << 16) & 0xFF0000;

        return ret;
    }

    /// <summary>
    /// Reads a 24-bit signed integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The sign-extended 24-bit integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static int ReadInt24LE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[3];

        s.ReadExactly(tmp);

        // The first, second, and third bytes are masked with 0x0000FF, shifted left by 8 bits to 0x00FF00, and
        // shifted left by 16 bits to 0xFF0000 respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[0] & 0x0000FF;
        ret |= (tmp[1] << 8) & 0x00FF00;
        ret |= (tmp[2] << 16) & 0xFF0000;

        // If the most significant bit of the third byte is set, sign-extend the value to 32 bits, shift the result
        // left by 8 bits, and then shift it back right by 8 bits to ensure proper sign extension.
        if ((tmp[2] & 0x80) == 0x80)
        {
            ret |= 0xFF << 24;
        }

        return ret;
    }

    /// <summary>
    /// Reads a 24-bit unsigned integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 24-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static uint ReadUInt24BE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[3];

        s.ReadExactly(tmp);

        // The first, second, and third bytes are masked with 0x0000FF, shifted left by 8 bits to 0x00FF00, and
        // shifted left by 16 bits to 0xFF0000 respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[2] & 0x0000FF;
        ret |= (tmp[1] << 8) & 0x00FF00;
        ret |= (tmp[0] << 16) & 0xFF0000;

        return (uint)ret;
    }

    /// <summary>
    /// Reads a 24-bit signed integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The sign-extended 24-bit integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static int ReadInt24BE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[3];

        s.ReadExactly(tmp);

        // The first, second, and third bytes are masked with 0xFF0000, shifted left by 8 bits to 0x00FF00, and
        // shifted left by 16 bits to 0x0000FF respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[2] & 0x0000FF;
        ret |= (tmp[1] << 8) & 0x00FF00;
        ret |= (tmp[0] << 16) & 0xFF0000;

        // If the most significant bit of the first byte is set, sign-extend the value to 32 bits, shift the result
        // left by 8 bits, and then shift it back right by 8 bits to ensure proper sign extension.
        if ((tmp[0] & 0x80) == 0x80)
        {
            ret |= 0xFF << 24;
        }

        return ret;
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 32-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static uint ReadUInt32LE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes.
        return unchecked((uint)s.ReadInt32LE());
    }

    /// <summary>
    /// Reads a 32-bit signed integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 32-bit signed integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static int ReadInt32LE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[4];

        s.ReadExactly(tmp);

        // The first, second and third bytes are masked with 0x000000FF, shifted left by 8 bits to 0x0000FF00, and
        // shifted left by 16 bits to 0x00FF0000 respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[0] & 0x000000FF;
        ret |= (tmp[1] << 8) & 0x0000FF00;
        ret |= (tmp[2] << 16) & 0x00FF0000;

        // The fourth byte is simply shifted left by 24 bits and combined with the previous result to form the
        // final 32-bit integer.
        ret |= tmp[3] << 24;

        return ret;
    }

    /// <summary>
    /// Reads a 32-bit unsigned integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 32-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static uint ReadUInt32BE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes.
        return unchecked((uint)s.ReadInt32BE());
    }

    /// <summary>
    /// Reads a 32-bit signed integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 32-bit signed integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static int ReadInt32BE(this Stream s)
    {
        int ret;
        byte[] tmp = new byte[4];

        s.ReadExactly(tmp);

        // The first, second and third bytes are masked with 0xFF000000, shifted left by 8 bits to 0x00FF0000, and
        // shifted left by 16 bits to 0x0000FF00 respectively to ensure that only the relevant bits are used,
        // preventing any potential sign extension issues when converting to a signed integer.
        ret = tmp[0] << 24;
        ret |= (tmp[1] << 16) & 0x00FF0000;
        ret |= (tmp[2] << 8) & 0x0000FF00;

        // The fourth byte is simply masked with 0x000000FF and combined with the previous result to form the final
        // 32-bit integer.
        ret |= tmp[3] & 0x000000FF;

        return ret;
    }

    /// <summary>
    /// Reads a 64-bit unsigned integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 64-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static ulong ReadUInt64LE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes.
        return unchecked((ulong)s.ReadInt64LE());
    }

    /// <summary>
    /// Reads a 64-bit signed integer in little-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 64-bit signed integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static long ReadInt64LE(this Stream s)
    {
        long ret;
        byte[] tmp = new byte[8];

        s.ReadExactly(tmp);

        // The first four bytes are masked with 0x000000FF, shifted left by 8 bits to 0x0000FF00, shifted left by 16 bits
        // to 0x00FF0000, and shifted left by 24 bits to 0xFF000000 respectively to ensure that only the relevant
        // bits are used, preventing any potential sign extension issues when converting to a signed long.
        ret = tmp[4] & 0x000000FFL;
        ret |= (tmp[5] << 8) & 0x0000FF00L;
        ret |= (tmp[6] << 16) & 0x00FF0000L;
        ret |= (tmp[7] << 24) & 0xFF000000L;

        // The next four bytes are masked and shifted in the same manner, but the result is shifted left by 32 bits to
        // occupy the upper half of the 64-bit long.
        ret <<= 32;

        // The last four bytes are masked and shifted in the same manner, but the result is combined with the previous
        // result to form the final 64-bit long.
        ret |= tmp[0] & 0x000000FFL;
        ret |= (tmp[1] << 8) & 0x0000FF00L;
        ret |= (tmp[2] << 16) & 0x00FF0000L;
        ret |= (tmp[3] << 24) & 0xFF000000L;

        return ret;
    }

    /// <summary>
    /// Reads a 64-bit unsigned integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 64-bit unsigned integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static ulong ReadUInt64BE(this Stream s)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're reading raw bytes.
        return unchecked((ulong)s.ReadInt64BE());
    }

    /// <summary>
    /// Reads a 64-bit signed integer in big-endian byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The 64-bit signed integer read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static long ReadInt64BE(this Stream s)
    {
        long ret;
        byte[] tmp = new byte[8];

        s.ReadExactly(tmp);

        // The first four bytes are masked with 0xFF000000, shifted left by 8 bits to 0x00FF0000, shifted left
        // by 16 bits to 0x0000FF00, and shifted left by 24 bits to 0x000000FF respectively to ensure that only the
        // relevant bits are used, preventing any potential sign extension issues when converting to a signed long.
        ret = tmp[3] & 0x000000FFL;
        ret |= (tmp[2] << 8) & 0x0000FF00L;
        ret |= (tmp[1] << 16) & 0x00FF0000L;
        ret |= (tmp[0] << 24) & 0xFF000000L;

        // The next four bytes are masked and shifted in the same manner, but the result is shifted left by 32 bits to
        // occupy the upper half of the 64-bit long.
        ret <<= 32;

        // The last four bytes are masked and shifted in the same manner, but the result is combined with the previous
        // result to form the final 64-bit long.
        ret |= tmp[7] & 0x000000FFL;
        ret |= (tmp[6] << 8) & 0x0000FF00L;
        ret |= (tmp[5] << 16) & 0x00FF0000L;
        ret |= (tmp[4] << 24) & 0xFF000000L;

        return ret;
    }

    #endregion Read Operations

    #region Write Operations

    /// <summary>
    /// Writes a 16-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt16LE(this Stream s, short i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt16LE(unchecked((ushort)i));
    }

    /// <summary>
    /// Writes a 16-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt16LE(this Stream s, ushort i)
    {
        // The first byte is the least significant byte of the integer, and the second byte is the most
        // significant byte.
        byte[] tmp = [(byte)(i & 0xFF), (byte)((i >> 8) & 0xFF)];

        // Write the two bytes to the stream.
        s.Write(tmp, 0, 2);
    }

    /// <summary>
    /// Writes a 16-bit signed integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt16BE(this Stream s, short i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt16BE(unchecked((ushort)i));
    }

    /// <summary>
    /// Writes a 16-bit unsigned integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt16BE(this Stream s, ushort i)
    {
        // The first byte is the most significant byte of the integer, and the second byte is the least
        // significant byte.
        byte[] tmp = [(byte)((i >> 8) & 0xFF), (byte)(i & 0xFF)];

        // Write the two bytes to the stream.
        s.Write(tmp, 0, 2);
    }

    /// <summary>
    /// Writes a 32-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt32LE(this Stream s, int i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt32LE(unchecked((uint)i));
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt32LE(this Stream s, uint i)
    {
        // Build a temporary byte array to hold the four bytes of the integer in little-endian order.
        // The first byte is the least significant byte of the integer, and the fourth byte is the most
        // significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        byte[] tmp =
        [
            (byte)(i & 0xFF),
            (byte)((i >> 8) & 0xFF),
            (byte)((i >> 16) & 0xFF),
            (byte)((i >> 24) & 0xFF),
        ];

        // Write the four bytes to the stream.
        s.Write(tmp, 0, 4);
    }

    /// <summary>
    /// Writes a 32-bit signed integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt32BE(this Stream s, int i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt32BE(unchecked((uint)i));
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt32BE(this Stream s, uint i)
    {
        byte[] tmp = new byte[4];

        // Build a temporary byte array to hold the four bytes of the integer in big-endian order.
        // The first byte is the most significant byte of the integer, and the fourth byte is the least
        // significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        tmp[3] = (byte)(i & 0xFF);
        tmp[2] = (byte)((i >> 8) & 0xFF);
        tmp[1] = (byte)((i >> 16) & 0xFF);
        tmp[0] = (byte)((i >> 24) & 0xFF);

        // Write the four bytes to the stream.
        s.Write(tmp, 0, 4);
    }

    /// <summary>
    /// Writes a 64-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt64LE(this Stream s, long i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt64LE(unchecked((ulong)i));
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt64LE(this Stream s, ulong i)
    {
        byte[] tmp = new byte[8];

        // Build a temporary byte array to hold the eight bytes of the integer in little-endian order.
        // The first byte is the least significant byte of the integer, and the eighth byte is the most
        // significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        tmp[0] = (byte)(i & 0xFF);
        tmp[1] = (byte)((i >> 8) & 0xFF);
        tmp[2] = (byte)((i >> 16) & 0xFF);
        tmp[3] = (byte)((i >> 24) & 0xFF);

        // Shift the integer right by 32 bits to prepare for writing the upper four bytes.
        i >>= 32;

        // Build the next four bytes of the integer in little-endian order.
        // The first byte is the least significant byte of the upper half of the integer, and the fourth byte is the
        // most significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        tmp[4] = (byte)(i & 0xFF);
        tmp[5] = (byte)((i >> 8) & 0xFF);
        tmp[6] = (byte)((i >> 16) & 0xFF);
        tmp[7] = (byte)((i >> 24) & 0xFF);

        // Write the eight bytes to the stream.
        s.Write(tmp, 0, 8);
    }

    /// <summary>
    /// Writes a 64-bit signed integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteInt64BE(this Stream s, long i)
    {
        // The unchecked context allows for overflow without throwing an exception, which is appropriate here since
        // we're writing raw bytes and converting them to an unsigned type.
        s.WriteUInt64BE(unchecked((ulong)i));
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer in big-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteUInt64BE(this Stream s, ulong i)
    {
        byte[] tmp = new byte[8];

        // Build a temporary byte array to hold the eight bytes of the integer in big-endian order.
        // The first byte is the most significant byte of the integer, and the eighth byte is the least
        // significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        tmp[7] = (byte)(i & 0xFF);
        tmp[6] = (byte)((i >> 8) & 0xFF);
        tmp[5] = (byte)((i >> 16) & 0xFF);
        tmp[4] = (byte)((i >> 24) & 0xFF);

        // Shift the integer right by 32 bits to prepare for writing the upper four bytes.
        i >>= 32;

        // Build the next four bytes of the integer in big-endian order.
        // The first byte is the most significant byte of the upper half of the integer, and the fourth byte is the
        // least significant byte. The bitwise AND operation with 0xFF ensures that only the least significant byte is
        // taken, and the right shift operations move the next byte into the least significant position for extraction.
        tmp[3] = (byte)(i & 0xFF);
        tmp[2] = (byte)((i >> 8) & 0xFF);
        tmp[1] = (byte)((i >> 16) & 0xFF);
        tmp[0] = (byte)((i >> 24) & 0xFF);

        // Write the eight bytes to the stream.
        s.Write(tmp, 0, 8);
    }

    #endregion Write Operations

    #endregion Numeric Stream Operations

    #region Specialized Read Operations

    /// <summary>
    /// Reads up to eight bytes as a big-endian integer from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="bytes">Numer of Bytes To Read</param>
    /// <returns>The resulting value, or zero without reading if the byte count exceeds eight.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static long ReadMultibyteBE(this Stream s, byte bytes)
    {
        // If the requested byte count exceeds eight, return zero without reading any bytes from the stream
        // because a 64-bit integer cannot represent values larger than eight bytes.
        if (bytes > 8)
        {
            return 0;
        }

        long ret = 0;
        byte[] b = new byte[bytes];

        s.ReadExactly(b);

        // Iterate through the byte array, shifting the accumulated result left by eight bits for each byte and
        // combining it with the current byte using a bitwise OR operation. This effectively constructs the integer
        // in big-endian order, where the most significant byte is processed first.
        for (uint i = 0; i < b.Length; i++)
        {
            ret <<= 8;

            ret |= b[i];
        }

        return ret;
    }

    /// <summary>
    /// Reads a single-precision floating-point value in the system's byte order from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The floating-point value read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static float ReadFloat(this Stream s)
    {
        byte[] tmp = new byte[4];

        s.ReadExactly(tmp);

        return BitConverter.ToSingle(tmp, 0);
    }

    /// <summary>
    /// Reads an ASCII string until a null byte, the end of the stream, or the character limit.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="limit">Maximum Character Count, Or -1 For No Limit</param>
    /// <returns>The decoded string.</returns>
    public static string ReadASCIINullTerminated(this Stream s, int limit = -1)
    {
        StringBuilder sb = new(255);
        int cur;

        // Read bytes from the stream one at a time, appending them to the StringBuilder until a null byte (0) is
        // encountered, the end of the stream is reached, or the character limit is reached (if specified).
        while ((limit == -1 || sb.Length < limit) && (cur = s.ReadByte()) > 0)
        {
            _ = sb.Append((char)cur);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Reads a string prefixed by a 32-bit little-endian byte count from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="e">String Encoding</param>
    /// <returns>The decoded string.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the prefix or string is complete.</exception>
    public static string ReadLengthPrefixedString(this Stream s, Encoding e)
    {
        int length = s.ReadInt32LE();
        byte[] chars = new byte[length];

        s.ReadExactly(chars);

        return e.GetString(chars);
    }

    /// <summary>
    /// Reads a UTF-8 string prefixed by a 32-bit little-endian byte count from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The decoded string.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the prefix or string is complete.</exception>
    public static string ReadLengthUTF8(this Stream s)
    {
        return s.ReadLengthPrefixedString(Encoding.UTF8);
    }

    /// <summary>
    /// Reads up to the requested number of bytes from the stream into a new array.
    /// </summary>
    /// <param name="s">Seekable Stream</param>
    /// <param name="count">Maximum Numer of Bytes To Read</param>
    /// <returns>An array containing the bytes actually read.</returns>
    public static byte[] ReadBytes(this Stream s, int count)
    {
        // Calculate the actual number of bytes to read, ensuring that we do not exceed the stream's length.
        int realCount = (int)(
            s.Position + count > s.Length
                ? s.Length - s.Position
                : count
        );

        byte[] ret = new byte[realCount];
        int bytesRead = 0;

        // Read bytes from the stream into the array until we have read the requested number of bytes or reached
        // the end of the stream.
        while (bytesRead < realCount)
        {
            int read = s.Read(ret, bytesRead, realCount - bytesRead);

            if (read == 0)
            {
                break;
            }

            bytesRead += read;
        }

        // If we read fewer bytes than requested, resize the array to match the actual number of bytes read.
        if (bytesRead < realCount)
        {
            Array.Resize(ref ret, bytesRead);
        }

        return ret;
    }

    /// <summary>
    /// Reads a MIDI variable-length integer of up to four bytes from the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>The decoded integer.</returns>
    /// <exception cref="InvalidDataException">The value continues beyond four bytes.</exception>
    public static int ReadMIDIMultiByte(this Stream s)
    {
        int ret = 0;
        byte b = (byte)s.ReadByte();

        // The first byte is masked with 0x7F to extract the lower seven bits, which are part of the MIDI
        // variable-length integer. The upper bit (0x80) indicates whether there are more bytes to read.
        ret += b & 0x7f;

        // If the upper bit of the first byte is set, it indicates that there are more bytes to read for the MIDI
        // variable-length integer. The process is repeated for up to four bytes, with each subsequent byte
        // contributing to the final value. If the upper bit of the fourth byte is set, an exception is thrown, as
        // MIDI variable-length integers cannot exceed four bytes in length.
        if (0x80 == (b & 0x80))
        {
            // Shift the accumulated result left by seven bits to make room for the next seven bits from the
            // second byte.
            ret <<= 7;

            b = (byte)s.ReadByte();

            // The second byte is masked with 0x7F to extract the lower seven bits, which are combined with the
            // accumulated result to form the final value.
            ret += b & 0x7f;

            // If the upper bit of the second byte is set, it indicates that there are more bytes to read for the MIDI
            // variable-length integer. The process is repeated for the third byte.
            if (0x80 == (b & 0x80))
            {
                ret <<= 7;

                b = (byte)s.ReadByte();

                ret += b & 0x7f;

                if (0x80 == (b & 0x80))
                {
                    ret <<= 7;

                    b = (byte)s.ReadByte();

                    ret += b & 0x7f;

                    // If the upper bit of the fourth byte is set, it indicates that the MIDI variable-length integer
                    // exceeds the maximum allowed length of four bytes, and an exception is thrown to indicate
                    // this error.
                    if (0x80 == (b & 0x80))
                    {
                        throw new InvalidDataException("Variable-length MIDI number > 4 bytes");
                    }
                }
            }
        }

        return ret;
    }

    #endregion Specialized Read Operations

    #region Write Helpers

    /// <summary>
    /// Writes a 16-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, ushort i)
    {
        s.WriteUInt16LE(i);
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, uint i)
    {
        s.WriteUInt32LE(i);
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, ulong i)
    {
        s.WriteUInt64LE(i);
    }

    /// <summary>
    /// Writes a 16-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, short i)
    {
        s.WriteInt16LE(i);
    }

    /// <summary>
    /// Writes a 32-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, int i)
    {
        s.WriteInt32LE(i);
    }

    /// <summary>
    /// Writes a 64-bit signed integer in little-endian byte order to the stream.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <param name="i">Integer To Write</param>
    public static void WriteLE(this Stream s, long i)
    {
        s.WriteInt64LE(i);
    }

    #endregion Write Helpers

}
