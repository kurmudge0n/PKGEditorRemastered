namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// I Memory Reader
/// </summary>
public interface IMemoryReader : IDisposable
{

    #region Public Methods

    /// <summary>
    /// Reads a sequence of bytes from the specified position into a buffer.
    /// </summary>
    /// <param name="pos">Starting Position</param>
    /// <param name="buf">Buffer</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Maximum Number of Bytes to Read</param>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    );

    #endregion Public Methods

}
