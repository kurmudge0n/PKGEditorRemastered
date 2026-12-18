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
    /// <param name="mr">Mr</param>
    /// <param name="offset">Offset</param>
    public MemoryAccessor(IMemoryReader mr, long offset = 0)
    {
        // Efficient nesting of MemoryAccessors: eliminating long call chains to the base IMemoryReader
        if (mr is MemoryAccessor ma)
        {
            _offset = offset + ma._offset;
            _reader = ma._reader;
        }
        else
        {
            _offset = offset;
            _reader = mr;
        }
    }

    #endregion Constructors

    #region Public Methods

    /// <inheritdoc/>
    public void Read<T>(long pos, out T value) where T : struct
    {
        _reader.Read(pos + _offset, out value);
    }

    /// <inheritdoc/>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    )
    {
        _reader.Read(pos + _offset, buf, offset, count);
    }

    /// <inheritdoc/>
    public void ReadArray<T>(
        long pos,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        _reader.ReadArray(pos + _offset, value, offset, count);
    }

    #endregion Public Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose() { }

    #endregion Disposable Support

}
