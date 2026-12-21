namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Memory Accessor Interface
/// </summary>
public interface IMemoryAccessor : IMemoryReader
{

    #region Public Methods

    /// <summary>
    /// Reads a Value of Type <typeparamref name="T"/> From the Specified Position
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="position">Starting Position</param>
    /// <param name="value">Resulting Value</param>
    public void Read<T>(long position, out T value) where T : struct;

    /// <summary>
    /// Reads a Sequence of Values From the Specified Position Into an Array
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="position">Starting Position</param>
    /// <param name="values">Values Array</param>
    /// <param name="offset">Start Offset in the Values Array</param>
    /// <param name="count">Byte Count</param>
    public void ReadArray<T>(
        long position,
        T[] values,
        int offset,
        int count
    ) where T : struct;

    #endregion Public Methods

}
