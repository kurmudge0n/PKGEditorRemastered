namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Memory Accessor Interface
/// </summary>
public interface IMemoryAccessor : IMemoryReader
{

    #region Public Methods

    /// <summary>
    /// Reads a value of type <typeparamref name="T"/> from the specified position.
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="pos">Starting Position</param>
    /// <param name="value">Resulting Value</param>
    public void Read<T>(long pos, out T value) where T : struct;

    /// <summary>
    /// Reads a sequence of values from the specified position into an array.
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="pos">Starting Position</param>
    /// <param name="values">Values Array</param>
    /// <param name="offset">Zero-Based Index Offset</param>
    /// <param name="count">Number of Values to Read</param>
    public void ReadArray<T>(
        long pos,
        T[] values,
        int offset,
        int count
    ) where T : struct;

    #endregion Public Methods

}
