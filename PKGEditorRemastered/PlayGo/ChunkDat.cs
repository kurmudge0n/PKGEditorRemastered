using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PlayGo.Models;
using System.Text;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PlayGo;

/// <summary>
/// Chunk DAT
/// </summary>
public class ChunkDat : Entry
{

    #region Fields

    /// <summary>
    /// Magic
    /// </summary>
    public uint Magic;

    /// <summary>
    /// Version Major
    /// </summary>
    public ushort VersionMajor;

    /// <summary>
    /// Version Minor
    /// </summary>
    public ushort VersionMinor;

    /// <summary>
    /// Image Count
    /// </summary>
    public ushort ImageCount;

    /// <summary>
    /// Chunk Count
    /// </summary>
    public ushort ChunkCount;

    /// <summary>
    /// Mchunk Count
    /// </summary>
    public ushort MChunkCount;

    /// <summary>
    /// Scenario Count
    /// </summary>
    public ushort ScenarioCount;

    /// <summary>
    /// File Size
    /// </summary>
    public uint FileSize;

    /// <summary>
    /// Default Scenario ID
    /// </summary>
    public ushort DefaultScenarioID;

    /// <summary>
    /// Attrib
    /// </summary>
    public ushort Attribute;

    /// <summary>
    /// Sdk Ver
    /// </summary>
    public uint SDKVersion;

    /// <summary>
    /// Disc Count
    /// </summary>
    public ushort DiscCount;

    /// <summary>
    /// Layer Bmp
    /// </summary>
    public ushort LayerBitmap;

    /// <summary>
    /// Reserved
    /// </summary>
    public required byte[] Reserved;

    /// <summary>
    /// Content ID
    /// </summary>
    public required string ContentID;

    /// <summary>
    /// Chunk Atrrs
    /// </summary>
    public required List<ChunkAttrModel> ChunkAttrs;

    /// <summary>
    /// Chunk Mchunks
    /// </summary>
    public required List<ushort> ChunkMChunks;

    /// <summary>
    /// Chunk Labels
    /// </summary>
    public required List<string> ChunkLabels;

    /// <summary>
    /// Mchunk Attrs
    /// </summary>
    public required List<MChunkAttrModel> MChunkAttrs;

    /// <summary>
    /// Inner M Chunk Attrs
    /// </summary>
    public required List<MChunkAttrModel> InnerMChunkAttrs;

    /// <summary>
    /// Scenario Attrs
    /// </summary>
    public required List<ScenarioAttrModel> ScenarioAttrs;

    /// <summary>
    /// Scenario Chunks
    /// </summary>
    public required List<ushort> ScenarioChunks;

    /// <summary>
    /// Scenario Labels
    /// </summary>
    public required List<string> ScenarioLabels;

    #endregion Fields

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public override ENTRY_ID ID => ENTRY_ID.PlayGoChunkDAT;

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Length in bytes</value>
    public override uint Length => FileSize;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Chunk data file name</value>
    public override string Name => ENTRY_ID.PlayGoChunkDAT.GetDescription();

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// From Project
    /// </summary>
    /// <param name="contentId">Content ID</param>
    /// <returns>Chunk DAT Result</returns>
    public static ChunkDat FromProject(string contentId)
    {
        byte[] reserved = new byte[32];

        Array.Fill(reserved, (byte)0xff);

        return new()
        {
            Magic = 0x6f676c70, // 'plgo'
            VersionMajor = 0x0000,
            VersionMinor = 0x0000,
            ImageCount = 1,
            ChunkCount = 1,
            MChunkCount = 1,
            ScenarioCount = 1,
            FileSize = 416,
            DefaultScenarioID = 0,
            Attribute = 1,
            SDKVersion = 0,
            DiscCount = 0,
            LayerBitmap = 0,
            Reserved = reserved,
            ContentID = contentId,

            ChunkAttrs =
            [
                new()
                {
                    Flag = 0x80,
                    ImageDiscLayerNumber = 0,
                    RequiredLocus = 3,
                    MChunkCount = 1,
                    LanguageMask = 0xFFFFFFFFFFFFFFFFUL,
                    MChunksOffset = 0,
                    LabelOffset = 0
                }
            ],
            ChunkMChunks = [0],
            ChunkLabels = ["Chunk #0"],

            MChunkAttrs =
            [
                new()
                {
                    Offset = 0,
                    Size = 0, // must update this to outer pfs image size + pfs offset
                }
            ],

            InnerMChunkAttrs =
            [
                new()
                {
                    Offset = 0,
                    Size = 0, // must update this to inner pfs image size
                }
            ],

            ScenarioAttrs =
            [
                new()
                {
                    Type = 1,
                    InitialChunkCount = 1,
                    ChunkCount = 1,
                    ChunksOffset = 0,
                    LabelOffset = 0,
                },
            ],
            ScenarioChunks = [0],
            ScenarioLabels = ["Scenario #0"],
        };
    }

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(
        Stream s
    )
    {
        long start = s.Position;

        s.WriteUInt32LE(Magic);
        s.WriteUInt16LE(VersionMajor);
        s.WriteUInt16LE(VersionMinor);
        s.WriteUInt16LE(ImageCount);
        s.WriteUInt16LE(ChunkCount);
        s.WriteUInt16LE(MChunkCount);
        s.WriteUInt16LE(ScenarioCount);
        s.WriteUInt32LE(FileSize);
        s.WriteUInt16LE(DefaultScenarioID);
        s.WriteUInt16LE(Attribute);
        s.WriteUInt32LE(SDKVersion);
        s.WriteUInt16LE(DiscCount);
        s.WriteUInt16LE(LayerBitmap);
        s.Write(Reserved, 0, 32);
        s.Write(Encoding.ASCII.GetBytes(ContentID), 0, 36);

        s.Position = start + 0xC0;

        s.WriteUInt32LE(256);
        s.WriteUInt32LE(32);
        s.WriteUInt32LE(288);
        s.WriteUInt32LE(2);
        s.WriteUInt32LE(304);
        s.WriteUInt32LE(9);
        s.WriteUInt32LE(320);
        s.WriteUInt32LE(16);
        s.WriteUInt32LE(352);
        s.WriteUInt32LE(32);
        s.WriteUInt32LE(384);
        s.WriteUInt32LE(2);
        s.WriteUInt32LE(400);
        s.WriteUInt32LE(12);
        s.WriteUInt32LE(336);
        s.WriteUInt32LE(16);

        s.Position = start + 0x100;

        foreach (ChunkAttrModel x in ChunkAttrs)
        {
            x.WriteTo(s);
        }

        s.Position = start + 0x120;

        foreach (ushort x in ChunkMChunks)
        {
            s.WriteUInt16LE(x);
        }

        s.Position = start + 0x130;

        foreach (string x in ChunkLabels)
        {
            s.Write(Encoding.ASCII.GetBytes(x), 0, x.Length);
        }

        s.Position = start + 0x140;

        foreach (MChunkAttrModel x in MChunkAttrs)
        {
            x.WriteTo(s);
        }

        s.Position = start + 0x150;

        foreach (MChunkAttrModel x in InnerMChunkAttrs)
        {
            x.WriteTo(s);
        }

        s.Position = start + 0x160;

        foreach (ScenarioAttrModel x in ScenarioAttrs)
        {
            x.WriteTo(s);
        }

        s.Position = start + 0x180;

        foreach (ushort x in ScenarioChunks)
        {
            s.WriteUInt16LE(x);
        }

        s.Position = start + 0x190;

        foreach (string x in ScenarioLabels)
        {
            s.Write(Encoding.ASCII.GetBytes(x), 0, x.Length);
        }
    }

    #endregion Public Methods

}
