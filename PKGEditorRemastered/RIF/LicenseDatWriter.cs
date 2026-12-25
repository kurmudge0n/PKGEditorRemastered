using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.RIF;

/// <summary>
/// License DAT Writer
/// </summary>
/// <param name="stream">Stream</param>
public class LicenseDatWriter(Stream stream) : WriterBase(true, stream)
{

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="dat">DAT</param>
    public void Write(LicenseDAT dat)
    {
        Write(Constants.HEX_52494600); // "RIF\0";
        Write(dat.Version);
        Write(dat.Unknown);
        Write(dat.PsnAccountId);
        Write(dat.StartTime);
        Write(dat.EndTime);
        Write(Encoding.ASCII.GetBytes(dat.ContentId));
        Write(new byte[12]);
        Write((short)dat.LicenseType);
        Write((short)dat.DrmType);
        Write((short)dat.ContentType);
        Write(dat.SkuFlag);
        Write(dat.Flags);
        Write(dat.Unk_5C);
        Write(dat.Unk_60);
        Write(dat.Unk_64);
        Write(dat.Unk_Flag);

        SourceStream.Position += 468;

        Write(dat.DiscKey);
        Write(dat.SecretIv);
        Write(dat.Secret);
        Write(dat.Signature);
    }

    #endregion Public Methods

}
