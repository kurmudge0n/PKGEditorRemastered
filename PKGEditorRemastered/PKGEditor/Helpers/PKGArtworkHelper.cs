using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using PKGData = PKGEditorRemastered.PKG.Package;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// PKG Artwork Helper
/// </summary>
internal static class PKGArtworkHelper
{

    #region Constants

    /// <summary>
    /// Maximum PNG Size in Bytes
    /// </summary>
    private const int MAX_ICON_BYTES = 4 * 1024 * 1024;

    /// <summary>
    /// Maximum Icon Dimension
    /// </summary>
    private const uint MAX_ICON_DIMENSION = 4096;

    /// <summary>
    /// Maximum Icon Pixel Count
    /// </summary>
    private const ulong MAX_ICON_PIXELS = 16_777_216;

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Read the Package Icon
    /// </summary>
    /// <param name="pkg">Package Metadata</param>
    /// <param name="stream">Package Stream</param>
    /// <returns>PNG Data, Or <see langword="null"/> When No Icon Exists</returns>
    public static byte[]? LoadIcon0(PKGData pkg, Stream stream)
    {
        MetaEntryModel? icon = pkg.Metas.Metadata.FirstOrDefault(entry => entry.ID == ENTRY_ID.Icon0PNG);

        if (icon is null)
        {
            return null;
        }

        if (icon.Encrypted)
        {
            throw new InvalidDataException("The package icon is encrypted.");
        }

        long offset = icon.DataOffset;
        long length = icon.DataSize;

        if (
            length is < 24 or > MAX_ICON_BYTES
            || offset > stream.Length
            || length > stream.Length - offset
        )
        {
            throw new InvalidDataException("The package icon has an invalid or unsupported size.");
        }

        byte[] image = new byte[(int)length];

        stream.Position = offset;

        stream.ReadExactly(image);

        if (!IsSafePng(image))
        {
            throw new InvalidDataException("The package icon is not a supported PNG image.");
        }

        return image;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Validate PNG Signature and Dimensions
    /// </summary>
    /// <param name="image">PNG Data</param>
    /// <returns>Whether The Image Meets The Limits</returns>
    private static bool IsSafePng(ReadOnlySpan<byte> image)
    {
        ReadOnlySpan<byte> signature = [137, 80, 78, 71, 13, 10, 26, 10];

        if (
            image.Length < 24
            || !image[..signature.Length].SequenceEqual(signature)
            || BinaryPrimitives.ReadUInt32BigEndian(image.Slice(8, 4)) != 13
            || !image.Slice(12, 4).SequenceEqual("IHDR"u8)
        )
        {
            return false;
        }

        uint width = BinaryPrimitives.ReadUInt32BigEndian(image.Slice(16, 4));
        uint height = BinaryPrimitives.ReadUInt32BigEndian(image.Slice(20, 4));

        return width > 0 && height > 0
            && width <= MAX_ICON_DIMENSION && height <= MAX_ICON_DIMENSION
            && (ulong)width * height <= MAX_ICON_PIXELS;
    }

    #endregion Private Methods

}
