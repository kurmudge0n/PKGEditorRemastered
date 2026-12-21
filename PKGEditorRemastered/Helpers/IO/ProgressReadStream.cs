using System;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a Read-Only File Stream That Reports the Number of Bytes Returned by Each Read Operation
/// </summary>
/// <param name="path">File Path</param>
/// <param name="onRead">Action Invoked with the Number of Bytes Returned by Each Read Operation</param>
public sealed partial class ProgressReadStream(string path, Action<int> onRead)
    : FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
{

    #region Public Methods

    /// <summary>
    /// Reads Data Into a Byte Array and Reports the Actual Number of Bytes Returned
    /// </summary>
    /// <param name="buffer">Source Buffer</param>
    /// <param name="offset">Starting Offset in the Buffer</param>
    /// <param name="count">Byte Count</param>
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
    /// Reads Data Into a Span and Reports the Actual Number of Bytes Returned
    /// </summary>
    /// <param name="buffer">Source Buffer</param>
    /// <returns>The total number of bytes read into the buffer.</returns>
    public override int Read(Span<byte> buffer)
    {
        int retVal = base.Read(buffer);

        onRead(retVal);

        return retVal;
    }

    #endregion Public Methods

}
