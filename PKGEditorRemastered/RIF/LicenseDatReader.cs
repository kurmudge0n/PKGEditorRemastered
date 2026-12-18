using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.RIF.Enums;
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
    public LicenseDat Read()
    {
        if (Int != 0x52494600)
        {
            throw new Exception("License did not have expected RIF header");
        }

        short version = Short;
        short unknown = Short;
        ulong psnAccountId = ULong;
        long startTime = Long;
        long endTime = Long;
        string contentId = Encoding.ASCII.GetString(ReadBytes(48))[..36];
        LICENSE_TYPE licenseType = (LICENSE_TYPE)Short;
        DRM_TYPE drmType = (DRM_TYPE)Short;
        CONTENT_TYPE contentType = (CONTENT_TYPE)Short;
        short skuFlag = Short;
        int flags = Int;
        int unknown5C = Int;
        int unknown60 = Int;
        int unknown64 = Int;
        int unknownFlag = Int;

        SourceStream.Position += 468;

        byte[] discKey = ReadBytes(32);
        byte[] secretIV = ReadBytes(16);
        byte[] secret = ReadBytes(144);
        byte[] signature = ReadBytes(256);

        return new LicenseDat
        {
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
