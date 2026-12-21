using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.RIF.Models;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.RIF;

/// <summary>
/// License Info Writer
/// </summary>
/// <param name="stream">Stream</param>
internal class LicenseInfoWriter(Stream stream) : WriterBase(true, stream)
{

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="dat">DAT</param>
    public void Write(LicenseInfoModel dat)
    {
        Write(Encoding.ASCII.GetBytes(dat.ContentId));
        Write(new byte[12]);
        Write(dat.EntitlementKey ?? new byte[16]);
        Write(dat.Unknown_40);
        Write((int)dat.ContentType);
        Write(dat.Unknown_48);
        Write(dat.Unknown_4C);
    }

    #endregion Public Methods

}
