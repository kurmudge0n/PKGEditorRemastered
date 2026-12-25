using PKGEditorRemastered.Helpers.Enums;
using System;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides Extension Methods for Reading and Writing Numeric Values, Strings, and Binary Data in Streams
/// </summary>
internal static class StreamExtensions
{

    #region Numeric Stream Operations

    #region Generic Read Operations

    /// <summary>
    /// Reads a Unsigned Integer of the Bit Depth Requested From the Stream of Type <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T">Requested Type</typeparam>
    /// <param name="stream">Stream</param>
    /// <param name="bitDepth">Bit Depth of the Integer</param>
    /// <param name="endian">Endianness to Use When Reading the Integer</param>
    /// <returns>The unsigned integer read from the stream.</returns>
    /// <remarks>A 24-bit little-endian value can also be returned as an <see cref="int"/>.</remarks>
    public static T ReadUnsignedInt<T>(
        this Stream stream,
        BIT_DEPTH bitDepth = BIT_DEPTH.EIGHT_BIT,
        ENDIAN_TYPE endian = ENDIAN_TYPE.NONE
    )
    {
        if (typeof(T) == typeof(byte) && bitDepth == BIT_DEPTH.EIGHT_BIT)
        {
            byte[] buffer = new byte[1];

            stream.ReadExactly(buffer);

            return (T)(object)buffer[0];
        }
        else if (typeof(T) == typeof(ushort) && bitDepth == BIT_DEPTH.SIXTEEN_BIT)
        {
            return (T)(object)unchecked((ushort)stream.ReadSignedInt<short>(bitDepth, endian));
        }
        else if (typeof(T) == typeof(int) && bitDepth == BIT_DEPTH.TWENTY_FOUR_BIT)
        {
            if (endian == ENDIAN_TYPE.LITTLE)
            {
                return (T)(object)(int)stream.ReadUnsignedInt<uint>(bitDepth, endian);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }
        }
        else if (typeof(T) == typeof(uint) && bitDepth == BIT_DEPTH.TWENTY_FOUR_BIT)
        {
            int retVal;
            byte[] buffer = new byte[3];

            stream.ReadExactly(buffer);

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // The first, second, and third bytes are masked with 0x0000FF, shifted left by 8 bits to 0x00FF00,
                    // and shifted left by 16 bits to 0xFF0000 respectively to ensure that only the relevant bits are
                    // used, preventing any potential sign extension issues when converting to a signed integer.
                    retVal = buffer[0] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;
                    retVal |= (buffer[2] << 16) & Constants.HEX_FF0000;

                    break;

                case ENDIAN_TYPE.BIG:

                    // The first, second, and third bytes are masked with 0xFF0000, shifted left by 8 bits to 0x00FF00,
                    // and shifted left by 16 bits to 0x0000FF respectively to ensure that only the relevant bits are
                    // used, preventing any potential sign extension issues when converting to a signed integer.
                    retVal = buffer[2] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;
                    retVal |= (buffer[0] << 16) & Constants.HEX_FF0000;

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            return (T)(object)(uint)retVal;
        }
        else if (typeof(T) == typeof(uint) && bitDepth == BIT_DEPTH.THIRTY_TWO_BIT)
        {
            return (T)(object)unchecked((uint)stream.ReadSignedInt<int>(bitDepth, endian));
        }
        else if (typeof(T) == typeof(ulong) && bitDepth == BIT_DEPTH.SIXTY_FOUR_BIT)
        {
            return (T)(object)unchecked((ulong)stream.ReadSignedInt<long>(bitDepth, endian));
        }
        else
        {
            throw new NotSupportedException(
                $"Type {typeof(T)}, with bit depth {bitDepth} and endianness {endian} is not supported for"
                    + " reading unsigned integers."
            );
        }
    }

    /// <summary>
    /// Reads a Signed Integer of the Bit Depth Requested From the Stream of Type <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T">Requested Type</typeparam>
    /// <param name="stream">Stream</param>
    /// <param name="bitDepth">Bit Depth of the Integer</param>
    /// <param name="endian">Endianness to Use When Reading the Integer</param>
    /// <returns>The signed integer read from the stream.</returns>
    public static T ReadSignedInt<T>(
        this Stream stream,
        BIT_DEPTH bitDepth = BIT_DEPTH.EIGHT_BIT,
        ENDIAN_TYPE endian = ENDIAN_TYPE.NONE
    )
    {
        if (typeof(T) == typeof(sbyte) && bitDepth == BIT_DEPTH.EIGHT_BIT)
        {
            return (T)(object)unchecked((sbyte)stream.ReadUnsignedInt<byte>(bitDepth, endian));
        }
        else if (typeof(T) == typeof(short) && bitDepth == BIT_DEPTH.SIXTEEN_BIT)
        {
            int retVal;
            byte[] buffer = new byte[2];

            stream.ReadExactly(buffer);

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // The first and second bytes are masked with 0x00FF and shifted left by 8 bits to 0xFF00
                    // respectively to ensure that only the relevant bits are used, preventing any potential sign
                    // extension issues when converting to a signed short.
                    retVal = buffer[0] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;

                    break;

                case ENDIAN_TYPE.BIG:

                    // The first and second bytes are masked with 0xFF00 and shifted left by 8 bits to 0x00FF
                    // respectively to ensure that only the relevant bits are used, preventing any potential sign
                    // extension issues when converting to a signed short.
                    retVal = (buffer[0] << 8) & Constants.HEX_FF00;
                    retVal |= buffer[1] & Constants.HEX_FF;

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            return (T)(object)unchecked((short)retVal);
        }
        else if (typeof(T) == typeof(int) && bitDepth == BIT_DEPTH.TWENTY_FOUR_BIT)
        {
            int retVal;
            byte[] buffer = new byte[3];

            stream.ReadExactly(buffer);

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // The first, second, and third bytes are masked with 0x0000FF, shifted left by 8 bits to 0x00FF00,
                    // and shifted left by 16 bits to 0xFF0000 respectively to ensure that only the relevant bits are
                    // used, preventing any potential sign extension issues when converting to a signed integer.
                    retVal = buffer[0] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;
                    retVal |= (buffer[2] << 16) & Constants.HEX_FF0000;

                    // If the most significant bit of the third byte is set, sign-extend the value to 32 bits, shift
                    // the result left by 8 bits, and then shift it back right by 8 bits to ensure proper sign extension.
                    if ((buffer[2] & Constants.HEX_80) == Constants.HEX_80)
                    {
                        retVal |= Constants.HEX_FF << 24;
                    }

                    break;

                case ENDIAN_TYPE.BIG:

                    // The first, second, and third bytes are masked with 0xFF0000, shifted left by 8 bits to 0x00FF00,
                    // and shifted left by 16 bits to 0x0000FF respectively to ensure that only the relevant bits are
                    // used, preventing any potential sign extension issues when converting to a signed integer.
                    retVal = buffer[2] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;
                    retVal |= (buffer[0] << 16) & Constants.HEX_FF0000;

                    // If the most significant bit of the first byte is set, sign-extend the value to 32 bits, shift
                    // the result left by 8 bits, and then shift it back right by 8 bits to ensure proper sign extension.
                    if ((buffer[0] & Constants.HEX_80) == Constants.HEX_80)
                    {
                        retVal |= Constants.HEX_FF << 24;
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            return (T)(object)retVal;
        }
        else if (typeof(T) == typeof(int) && bitDepth == BIT_DEPTH.THIRTY_TWO_BIT)
        {
            int retVal;
            byte[] buffer = new byte[4];

            stream.ReadExactly(buffer);

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // The first, second and third bytes are masked with 0x000000FF, shifted left by 8 bits to
                    // 0x0000FF00, and shifted left by 16 bits to 0x00FF0000 respectively to ensure that only the
                    // relevant bits are used, preventing any potential sign extension issues when converting to
                    // a signed integer.
                    retVal = buffer[0] & Constants.HEX_FF;
                    retVal |= (buffer[1] << 8) & Constants.HEX_FF00;
                    retVal |= (buffer[2] << 16) & Constants.HEX_FF0000;

                    // The fourth byte is simply shifted left by 24 bits and combined with the previous result to
                    // form the final 32-bit integer.
                    retVal |= buffer[3] << 24;

                    break;

                case ENDIAN_TYPE.BIG:

                    // The first, second and third bytes are masked with 0xFF000000, shifted left by 8 bits to
                    // 0x00FF0000, and shifted left by 16 bits to 0x0000FF00 respectively to ensure that only the
                    // relevant bits are used, preventing any potential sign extension issues when converting to
                    // a signed integer.
                    retVal = buffer[0] << 24;
                    retVal |= (buffer[1] << 16) & Constants.HEX_FF0000;
                    retVal |= (buffer[2] << 8) & Constants.HEX_FF00;

                    // The fourth byte is simply masked with 0x000000FF and combined with the previous result to
                    // form the final 32-bit integer.
                    retVal |= buffer[3] & Constants.HEX_FF;

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            return (T)(object)retVal;
        }
        else if (typeof(T) == typeof(long) && bitDepth == BIT_DEPTH.SIXTY_FOUR_BIT)
        {
            long retVal;
            byte[] buffer = new byte[8];

            stream.ReadExactly(buffer);

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // The first four bytes are masked with 0x000000FF, shifted left by 8 bits to 0x0000FF00, shifted
                    // left by 16 bits to 0x00FF0000, and shifted left by 24 bits to 0xFF000000 respectively to ensure
                    // that only the relevant bits are used, preventing any potential sign extension issues when
                    // converting to a signed long.
                    retVal = buffer[4] & 0x000000FFL;
                    retVal |= (buffer[5] << 8) & 0x0000FF00L;
                    retVal |= (buffer[6] << 16) & 0x00FF0000L;
                    retVal |= (buffer[7] << 24) & 0xFF000000L;

                    // The next four bytes are masked and shifted in the same manner, but the result is shifted left
                    // by 32 bits to occupy the upper half of the 64-bit long.
                    retVal <<= 32;

                    // The last four bytes are masked and shifted in the same manner, but the result is combined
                    // with the previous result to form the final 64-bit long.
                    retVal |= buffer[0] & 0x000000FFL;
                    retVal |= (buffer[1] << 8) & 0x0000FF00L;
                    retVal |= (buffer[2] << 16) & 0x00FF0000L;
                    retVal |= (buffer[3] << 24) & 0xFF000000L;

                    break;

                case ENDIAN_TYPE.BIG:

                    // The first four bytes are masked with 0xFF000000, shifted left by 8 bits to 0x00FF0000, shifted
                    // left by 16 bits to 0x0000FF00, and shifted left by 24 bits to 0x000000FF respectively to ensure
                    // that only the relevant bits are used, preventing any potential sign extension issues when
                    // converting to a signed long.
                    retVal = buffer[3] & 0x000000FFL;
                    retVal |= (buffer[2] << 8) & 0x0000FF00L;
                    retVal |= (buffer[1] << 16) & 0x00FF0000L;
                    retVal |= (buffer[0] << 24) & 0xFF000000L;

                    // The next four bytes are masked and shifted in the same manner, but the result is shifted left
                    // by 32 bits to occupy the upper half of the 64-bit long.
                    retVal <<= 32;

                    // The last four bytes are masked and shifted in the same manner, but the result is combined with
                    // the previous result to form the final 64-bit long.
                    retVal |= buffer[7] & 0x000000FFL;
                    retVal |= (buffer[6] << 8) & 0x0000FF00L;
                    retVal |= (buffer[5] << 16) & 0x00FF0000L;
                    retVal |= (buffer[4] << 24) & 0xFF000000L;

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            return (T)(object)retVal;
        }
        else
        {
            throw new NotSupportedException(
                $"Type {typeof(T)} with bit depth {bitDepth} and endianness {endian} is not"
                    + " supported for reading signed integers."
            );
        }
    }

    #endregion Generic Read Operations

    #region Generic Write Operations

    /// <summary>
    /// Writes an Unsigned Integer of the Bit Depth Requested to the Stream of Type <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="stream"></param>
    /// <param name="intValue"></param>
    /// <param name="bitDepth"></param>
    /// <param name="endian"></param>
    public static void WriteUnsignedInt<T>(
        this Stream stream,
        T intValue,
        BIT_DEPTH bitDepth = BIT_DEPTH.EIGHT_BIT,
        ENDIAN_TYPE endian = ENDIAN_TYPE.NONE
    )
    {
        if (intValue is ushort shortValue && bitDepth == BIT_DEPTH.SIXTEEN_BIT)
        {
            ushort i = shortValue;

            // The byte array will hold the two bytes of the integer in the specified endianness.
            byte[] buffer = endian switch {

                // Build a temporary byte array to hold the two bytes of the integer in little-endian order.
                // Populate with the least significant byte first, followed by the most significant byte.
                // This ensures that the integer is represented in little-endian format.
                ENDIAN_TYPE.LITTLE => [
                    (byte)(i & Constants.HEX_FF),
                    (byte)((i >> 8) & Constants.HEX_FF)
                ],

                // Build a temporary byte array to hold the two bytes of the integer in big-endian order.
                // Populate with the most significant byte first, followed by the least significant byte.
                // This ensures that the integer is represented in big-endian format.
                ENDIAN_TYPE.BIG => [
                    (byte)((i >> 8) & Constants.HEX_FF),
                    (byte)(i & Constants.HEX_FF)
                ],

                _ => throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.")
            };

            // Write the two bytes to the stream.
            stream.Write(buffer, 0, 2);
        }
        else if (intValue is uint uintValue && bitDepth == BIT_DEPTH.THIRTY_TWO_BIT)
        {
            uint i = uintValue;

            // The byte array will hold the four bytes of the integer in the specified endianness.
            byte[] buffer = endian switch {

                // Build a temporary byte array to hold the four bytes of the integer in little-endian order.
                // Populate the array with the least significant byte first, followed by the next three bytes in
                // order of increasing significance.
                // This ensures that the integer is represented in little-endian format.
                ENDIAN_TYPE.LITTLE => [
                    (byte)(i & Constants.HEX_FF),
                    (byte)((i >> 8) & Constants.HEX_FF),
                    (byte)((i >> 16) & Constants.HEX_FF),
                    (byte)((i >> 24) & Constants.HEX_FF)
                ],

                // Build a temporary byte array to hold the four bytes of the integer in big-endian order.
                // Populate the array with the most significant byte first, followed by the next three bytes in
                // order of decreasing significance.
                // This ensures that the integer is represented in big-endian format.
                ENDIAN_TYPE.BIG => [
                    (byte)((i >> 24) & Constants.HEX_FF),
                    (byte)((i >> 16) & Constants.HEX_FF),
                    (byte)((i >> 8) & Constants.HEX_FF),
                    (byte)(i & Constants.HEX_FF)
                ],

                _ => throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.")
            };

            // Write the four bytes to the stream.
            stream.Write(buffer, 0, 4);
        }
        else if (intValue is ulong ulongValue && bitDepth == BIT_DEPTH.SIXTY_FOUR_BIT)
        {
            ulong i = ulongValue;

            // The byte array will hold the eight bytes of the integer in the specified endianness.
            byte[] tmp = new byte[8];

            switch (endian)
            {
                case ENDIAN_TYPE.LITTLE:

                    // Populate the temporary byte array with the least significant byte first, followed by the next
                    // three bytes in order of increasing significance. This ensures that the integer is represented
                    // in little-endian format.
                    tmp[0] = (byte)(i & Constants.HEX_FF);
                    tmp[1] = (byte)((i >> 8) & Constants.HEX_FF);
                    tmp[2] = (byte)((i >> 16) & Constants.HEX_FF);
                    tmp[3] = (byte)((i >> 24) & Constants.HEX_FF);

                    // Shift the integer right by 32 bits to prepare for writing the upper four bytes.
                    i >>= 32;

                    // Populate the temporary byte array with the next four bytes in order of increasing significance.
                    // This ensures that the integer is represented in little-endian format.
                    tmp[4] = (byte)(i & Constants.HEX_FF);
                    tmp[5] = (byte)((i >> 8) & Constants.HEX_FF);
                    tmp[6] = (byte)((i >> 16) & Constants.HEX_FF);
                    tmp[7] = (byte)((i >> 24) & Constants.HEX_FF);

                    break;

                case ENDIAN_TYPE.BIG:

                    // Populate the temporary byte array with the most significant byte first, followed by the next
                    // three bytes in order of decreasing significance. This ensures that the integer is represented
                    // in big-endian format.
                    tmp[7] = (byte)(i & Constants.HEX_FF);
                    tmp[6] = (byte)((i >> 8) & Constants.HEX_FF);
                    tmp[5] = (byte)((i >> 16) & Constants.HEX_FF);
                    tmp[4] = (byte)((i >> 24) & Constants.HEX_FF);

                    // Shift the integer right by 32 bits to prepare for writing the upper four bytes.
                    i >>= 32;

                    // Populate the temporary byte array with the next four bytes in order of decreasing significance.
                    // This ensures that the integer is represented in big-endian format.
                    tmp[3] = (byte)(i & Constants.HEX_FF);
                    tmp[2] = (byte)((i >> 8) & Constants.HEX_FF);
                    tmp[1] = (byte)((i >> 16) & Constants.HEX_FF);
                    tmp[0] = (byte)((i >> 24) & Constants.HEX_FF);

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.");
            }

            // Write the eight bytes of the long integer to the stream.
            stream.Write(tmp, 0, 8);
        }
        else
        {
            throw new NotSupportedException(
                $"Type {typeof(T)} with bit depth {bitDepth} and endianness {endian} is not"
                    + " supported for writing signed integers."
            );
        }
    }

    /// <summary>
    /// Writes a Signed Integer of the Bit Depth Requested to the Stream of Type <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="stream"></param>
    /// <param name="intValue"></param>
    /// <param name="bitDepth"></param>
    /// <param name="endian"></param>
    public static void WriteSignedInt<T>(
        this Stream stream,
        T intValue,
        BIT_DEPTH bitDepth = BIT_DEPTH.EIGHT_BIT,
        ENDIAN_TYPE endian = ENDIAN_TYPE.NONE
    )
    {
        if (intValue is sbyte signedByte && bitDepth == BIT_DEPTH.EIGHT_BIT)
        {
            stream.WriteByte(unchecked((byte)signedByte));
        }
        else if (intValue is short signedShort && bitDepth == BIT_DEPTH.SIXTEEN_BIT)
        {
            stream.WriteUnsignedInt(unchecked((ushort)signedShort), bitDepth, endian);
        }
        else if (intValue is int signedInt && bitDepth == BIT_DEPTH.TWENTY_FOUR_BIT)
        {
            uint value = unchecked((uint)signedInt) & 0xFFFFFF;

            byte[] buffer = endian switch {
                ENDIAN_TYPE.LITTLE => [(byte)value, (byte)(value >> 8), (byte)(value >> 16)],
                ENDIAN_TYPE.BIG => [(byte)(value >> 16), (byte)(value >> 8), (byte)value],
                _ => throw new ArgumentOutOfRangeException(nameof(endian), endian, "Invalid endianness specified.")
            };

            stream.Write(buffer);
        }
        else if (intValue is int signedInt32 && bitDepth == BIT_DEPTH.THIRTY_TWO_BIT)
        {
            stream.WriteUnsignedInt(unchecked((uint)signedInt32), bitDepth, endian);
        }
        else if (intValue is long signedLong && bitDepth == BIT_DEPTH.SIXTY_FOUR_BIT)
        {
            stream.WriteUnsignedInt(unchecked((ulong)signedLong), bitDepth, endian);
        }
        else
        {
            throw new NotSupportedException(
                $"Type {typeof(T)} with bit depth {bitDepth} and endianness {endian} is not"
                    + " supported for writing unsigned integers."
            );
        }
    }

    #endregion Generic Write Operations

    #endregion Numeric Stream Operations

    #region Specialized Read Operations

    /// <summary>
    /// Reads a Variable-Length Big-Endian Integer of Up to Eight Bytes From the Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <param name="count">Byte Count</param>
    /// <returns>The resulting value, or zero without reading if the byte count exceeds eight.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static long ReadVarLengthBigEndianInt64(this Stream stream, byte count)
    {
        // If the requested byte count exceeds eight, return zero without reading any bytes from the stream
        // because a 64-bit integer cannot represent values larger than eight bytes.
        if (count > 8)
        {
            return 0;
        }

        long ret = 0;
        byte[] buffer = new byte[count];

        stream.ReadExactly(buffer);

        // Iterate through the byte array, shifting the accumulated result left by eight bits for each byte and
        // combining it with the current byte using a bitwise OR operation. This effectively constructs the integer
        // in big-endian order, where the most significant byte is processed first.
        for (uint i = 0; i < buffer.Length; i++)
        {
            ret <<= 8;

            ret |= buffer[i];
        }

        return ret;
    }

    /// <summary>
    /// Reads a Single-Precision Floating-Point Value in the System's Byte Order From the Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>The floating-point value read from the stream.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the value is complete.</exception>
    public static float ReadFloat(this Stream stream)
    {
        byte[] tmp = new byte[4];

        stream.ReadExactly(tmp);

        return BitConverter.ToSingle(tmp, 0);
    }

    /// <summary>
    /// Reads an ASCII String Until a Null Byte, the End of the Stream, or the Character Limit
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <param name="limit">Maximum Character Count, Or -1 For No Limit</param>
    /// <returns>The decoded string.</returns>
    public static string ReadASCIINullTerminated(this Stream stream, int limit = -1)
    {
        StringBuilder sb = new(255);
        int cur;

        // Read bytes from the stream one at a time, appending them to the StringBuilder until a null byte (0) is
        // encountered, the end of the stream is reached, or the character limit is reached (if specified).
        while ((limit == -1 || sb.Length < limit) && (cur = stream.ReadByte()) > 0)
        {
            _ = sb.Append((char)cur);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Reads a String Prefixed by a 32-Bit Little-Endian Byte Count From the Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <param name="e">String Encoding</param>
    /// <returns>The decoded string.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the prefix or string is complete.</exception>
    public static string ReadFixedLengthLittleEndianString(this Stream stream, Encoding e)
    {
        int length = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        byte[] chars = new byte[length];

        stream.ReadExactly(chars);

        return e.GetString(chars);
    }

    /// <summary>
    /// Reads a UTF-8 Encoded String Prefixed by a 32-Bit Little-Endian Byte Count From the Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>The decoded string.</returns>
    /// <exception cref="EndOfStreamException">The stream ends before the prefix or string is complete.</exception>
    public static string ReadFixedLengthLittleEndianUTF8String(this Stream stream)
    {
        return stream.ReadFixedLengthLittleEndianString(Encoding.UTF8);
    }

    /// <summary>
    /// Reads up to the Requested Number of Bytes From the Stream Into a New Byte Array
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <param name="count">Byte Count</param>
    /// <returns>An array containing the bytes actually read.</returns>
    public static byte[] ReadBytes(this Stream stream, int count)
    {
        // Calculate the actual number of bytes to read, ensuring that we do not exceed the stream's length.
        int realCount = (int)(
            stream.Position + count > stream.Length
                ? stream.Length - stream.Position
                : count
        );

        byte[] ret = new byte[realCount];
        int bytesRead = 0;

        // Read bytes from the stream into the array until we have read the requested number of bytes or reached
        // the end of the stream.
        while (bytesRead < realCount)
        {
            int read = stream.Read(ret, bytesRead, realCount - bytesRead);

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
    /// Reads a MIDI Variable-Length Integer of up to Four Bytes From the Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>The decoded integer.</returns>
    /// <exception cref="InvalidDataException">The value is truncated or continues beyond four bytes.</exception>
    public static int ReadMIDIMultiByte(this Stream stream)
    {
        int ret = 0;
        byte b = ReadMIDIByte(stream);

        // The first byte is masked with 0x7F to extract the lower seven bits, which are part of the MIDI
        // variable-length integer. The upper bit (0x80) indicates whether there are more bytes to read.
        ret += b & Constants.HEX_7F;

        // If the upper bit of the first byte is set, it indicates that there are more bytes to read for the MIDI
        // variable-length integer. The process is repeated for up to four bytes, with each subsequent byte
        // contributing to the final value. If the upper bit of the fourth byte is set, an exception is thrown, as
        // MIDI variable-length integers cannot exceed four bytes in length.
        if (Constants.HEX_80 == (b & Constants.HEX_80))
        {
            // Shift the accumulated result left by seven bits to make room for the next seven bits from the
            // second byte.
            ret <<= 7;

            b = ReadMIDIByte(stream);

            // The second byte is masked with 0x7F to extract the lower seven bits, which are combined with the
            // accumulated result to form the final value.
            ret += b & Constants.HEX_7F;

            // If the upper bit of the second byte is set, it indicates that there are more bytes to read for the MIDI
            // variable-length integer. The process is repeated for the third byte.
            if (Constants.HEX_80 == (b & Constants.HEX_80))
            {
                ret <<= 7;

                b = ReadMIDIByte(stream);

                ret += b & Constants.HEX_7F;

                if (Constants.HEX_80 == (b & Constants.HEX_80))
                {
                    ret <<= 7;

                    b = ReadMIDIByte(stream);

                    ret += b & Constants.HEX_7F;

                    // If the upper bit of the fourth byte is set, it indicates that the MIDI variable-length integer
                    // exceeds the maximum allowed length of four bytes, and an exception is thrown to indicate
                    // this error.
                    if (Constants.HEX_80 == (b & Constants.HEX_80))
                    {
                        throw new InvalidDataException("Variable-length MIDI number > 4 bytes");
                    }
                }
            }
        }

        return ret;
    }

    /// <summary>
    /// Reads a MIDI Byte and Preserves the Truncated-Value Exception
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>The byte read from the stream.</returns>
    /// <exception cref="InvalidDataException">The stream ends before the value is complete.</exception>
    private static byte ReadMIDIByte(Stream stream)
    {
        try
        {
            return stream.ReadUnsignedInt<byte>();
        }
        catch (EndOfStreamException exception)
        {
            throw new InvalidDataException("Variable-length MIDI number > 4 bytes", exception);
        }
    }

    #endregion Specialized Read Operations

}
