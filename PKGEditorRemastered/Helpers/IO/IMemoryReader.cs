using System;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// I Memory Reader
/// </summary>
public interface IMemoryReader : IDisposable
{

    #region Public Methods

    /// <summary>
    /// Reads a Sequence of Bytes From the Specified Position Into a Buffer
    /// </summary>
    /// <param name="position">Starting Position</param>
    /// <param name="buffer">Buffer</param>
    /// <param name="offset">Start Offset in the Buffer</param>
    /// <param name="count">Byte Count</param>
    public void Read(
        long position,
        byte[] buffer,
        int offset,
        int count
    );

    #endregion Public Methods

}
