using System;
using System.IO.MemoryMappedFiles;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides an <see cref="IMemoryAccessor"/> Implementation Backed by A <see cref="MemoryMappedViewAccessor"/>
/// </summary>
/// <param name="accessor">Memory Mapped View Accessor</param>
/// <param name="shouldDispose">Disposal Flag</param>
public partial class MemoryMappedViewAccessorExtended(
    MemoryMappedViewAccessor accessor,
    bool shouldDispose = false
) : IMemoryAccessor
{

    #region Public Methods

    /// <inheritdoc/>
    public void Read<T>(long position, out T value) where T : struct
    {
        accessor.Read(position, out value);
    }

    /// <inheritdoc/>
    public void ReadArray<T>(
        long position,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        _ = accessor.ReadArray(position, value, offset, count);
    }

    /// <inheritdoc/>
    public void Read(
        long position,
        byte[] buffer,
        int offset,
        int count
    )
    {
        _ = accessor.ReadArray(position, buffer, offset, count);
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
            accessor.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    #endregion Disposable Support

}
