using System.IO.MemoryMappedFiles;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides an <see cref="IMemoryAccessor"/> implementation backed by a <see cref="MemoryMappedViewAccessor"/>.
/// </summary>
/// <param name="v">Memory Mapped View Accessor</param>
/// <param name="shouldDispose">Disposal Flag</param>
public partial class MemoryMappedViewAccessorExtended(
    MemoryMappedViewAccessor v,
    bool shouldDispose = false
) : IMemoryAccessor
{

    #region Public Methods

    /// <inheritdoc/>
    public void Read<T>(long pos, out T value) where T : struct
    {
        v.Read(pos, out value);
    }

    /// <inheritdoc/>
    public void ReadArray<T>(
        long pos,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        _ = v.ReadArray(pos, value, offset, count);
    }

    /// <inheritdoc/>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    )
    {
        _ = v.ReadArray(pos, buf, offset, count);
    }

    #endregion Public Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        if (shouldDispose)
        {
            v.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    #endregion Disposable Support

}
