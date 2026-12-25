using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.RIF.Enums;
using System;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.RIF;

/// <summary>
/// License DAT Reader
/// </summary>
/// <param name="stream">Stream</param>
public class LicenseDatReader(Stream stream) : ReaderBase(true, stream)
{

    #region Public Methods

    /// <summary>
    /// Read
    /// </summary>
    /// <returns>License DAT Result</returns>
    public LicenseDAT Read()
    {
        if (NextInt != Constants.HEX_52494600)
        {
            throw new Exception("License did not have expected RIF header");
        }

        short version = NextShort;
        short unknown = NextShort;
        ulong psnAccountId = NextUnsignedLong;
        long startTime = NextLong;
        long endTime = NextLong;
        string contentId = Encoding.ASCII.GetString(ReadBytes(48))[..36];
        LICENSE_TYPE licenseType = (LICENSE_TYPE)NextShort;
        DRM_TYPE drmType = (DRM_TYPE)NextShort;
        CONTENT_TYPE contentType = (CONTENT_TYPE)NextShort;
        short skuFlag = NextShort;
        int flags = NextInt;
        int unknown5C = NextInt;
        int unknown60 = NextInt;
        int unknown64 = NextInt;
        int unknownFlag = NextInt;

        SourceStream.Position += 468;

        byte[] discKey = ReadBytes(32);
        byte[] secretIV = ReadBytes(16);
        byte[] secret = ReadBytes(144);
        byte[] signature = ReadBytes(256);

        return new LicenseDAT {
            Version = version,
            Unknown = unknown,
            PsnAccountId = psnAccountId,
            StartTime = startTime,
            EndTime = endTime,
            ContentId = contentId,
            LicenseType = licenseType,
            DrmType = drmType,
            ContentType = contentType,
            SkuFlag = skuFlag,
            Flags = flags,
            Unk_5C = unknown5C,
            Unk_60 = unknown60,
            Unk_64 = unknown64,
            Unk_Flag = unknownFlag,
            DiscKey = discKey,
            SecretIv = secretIV,
            Secret = secret,
            Signature = signature
        };
    }

    #endregion Public Methods

}
