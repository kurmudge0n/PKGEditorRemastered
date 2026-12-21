namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Memory Accessor
/// </summary>
internal partial class MemoryAccessor : IMemoryAccessor
{

    #region Fields

    /// <summary>
    /// Reader
    /// </summary>
    private readonly IMemoryReader _reader;

    /// <summary>
    /// Offset
    /// </summary>
    private readonly long _offset;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Memory Accessor
    /// </summary>
    /// <param name="reader">Mr</param>
    /// <param name="offset">Offset</param>
    public MemoryAccessor(IMemoryReader reader, long offset = 0)
    {
        // If the reader is a MemoryAccessor, we need to combine the offsets
        if (reader is MemoryAccessor ma)
        {
            _offset = offset + ma._offset;
            _reader = ma._reader;
        }
        else
        {
            _offset = offset;
            _reader = reader;
        }
    }

    #endregion Constructors

    #region Public Methods

    /// <inheritdoc/>
    public void Read<T>(long position, out T value) where T : struct
    {
        _reader.Read(position + _offset, out value);
    }

    /// <inheritdoc/>
    public void Read(
        long position,
        byte[] buffer,
        int offset,
        int count
    )
    {
        _reader.Read(position + _offset, buffer, offset, count);
    }

    /// <inheritdoc/>
    public void ReadArray<T>(
        long position,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        _reader.ReadArray(position + _offset, value, offset, count);
    }

    #endregion Public Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
    }

    #endregion Disposable Support

}
