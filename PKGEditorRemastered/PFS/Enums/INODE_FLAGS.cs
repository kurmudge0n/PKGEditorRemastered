using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Inode Flags
/// </summary>
public enum INODE_FLAGS : uint
{

    /// <summary>
    /// Compressed
    /// </summary>
    Compressed = 0x1,

    /// <summary>
    /// Unk1
    /// </summary>
    Unk1 = 0x2,

    /// <summary>
    /// Unk2
    /// </summary>
    Unk2 = Constants.HEX_4,

    /// <summary>
    /// Unk3
    /// </summary>
    Unk3 = 0x8,

    /// <summary>
    /// Readonly
    /// </summary>
    Readonly = Constants.HEX_10,

    /// <summary>
    /// Unk4
    /// </summary>
    Unk4 = 0x20,

    /// <summary>
    /// Unk5
    /// </summary>
    Unk5 = 0x40,

    /// <summary>
    /// Unk6
    /// </summary>
    Unk6 = 0x80,

    /// <summary>
    /// Unk7
    /// </summary>
    Unk7 = 0x100,

    /// <summary>
    /// Unk8
    /// </summary>
    Unk8 = 0x200,

    /// <summary>
    /// Unk9
    /// </summary>
    Unk9 = 0x400,

    /// <summary>
    /// Unk10
    /// </summary>
    Unk10 = 0x800,

    /// <summary>
    /// Unk11
    /// </summary>
    Unk11 = Constants.HEX_1000,

    /// <summary>
    /// Unk12
    /// </summary>
    Unk12 = 0x2000,

    /// <summary>
    /// Unk13
    /// </summary>
    Unk13 = 0x4000,

    /// <summary>
    /// Unk14
    /// </summary>
    Unk14 = 0x8000,

    /// <summary>
    /// Unk15
    /// </summary>
    Unk15 = 0x10000,

    /// <summary>
    /// Internal
    /// </summary>
    Internal = 0x20000
}
