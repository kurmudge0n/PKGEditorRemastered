namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a read-only file stream that reports the number of bytes returned by each read operation.
/// </summary>
/// <param name="path">The path of the file to open.</param>
/// <param name="onRead">The action invoked with the number of bytes returned by each read operation.</param>
public sealed partial class ProgressReadStream(string path, Action<int> onRead)
    : FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
{

    #region Public Methods

    /// <summary>
    /// Reads data into a byte array and reports the actual number of bytes returned.
    /// </summary>
    /// <param name="buffer">Destination Buffer</param>
    /// <param name="offset">Buffer Offset</param>
    /// <param name="count">Maximum Byte Count</param>
    /// <returns>The total number of bytes read into the buffer.</returns>
    public override int Read(
        byte[] buffer,
        int offset,
        int count
    )
    {
        int retVal = base.Read(buffer, offset, count);

        onRead(retVal);

        return retVal;
    }

    /// <summary>
    /// Reads data into a span and reports the actual number of bytes returned.
    /// </summary>
    /// <param name="buffer">Destination Buffer</param>
    /// <returns>The total number of bytes read into the buffer.</returns>
    public override int Read(Span<byte> buffer)
    {
        int retVal = base.Read(buffer);

        onRead(retVal);

        return retVal;
    }

    #endregion Public Methods

}
