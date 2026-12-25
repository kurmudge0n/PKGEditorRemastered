using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PlayGo.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PlayGo;

/// <summary>
/// Chunk DAT
/// </summary>
public class ChunkDAT : Entry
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
    public static ChunkDAT FromProject(string contentId)
    {
        byte[] reserved = new byte[32];

        Array.Fill(reserved, (byte)0xff);

        return new() {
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
    /// <param name="stream">Stream</param>
    public override void Write(Stream stream)
    {
        long start = stream.Position;

        stream.WriteUnsignedInt(Magic, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(VersionMajor, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(VersionMinor, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(ImageCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(ChunkCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(MChunkCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(ScenarioCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(FileSize, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(DefaultScenarioID, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Attribute, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(SDKVersion, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(DiscCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(LayerBitmap, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.Write(Reserved, 0, 32);
        stream.Write(Encoding.ASCII.GetBytes(ContentID), 0, 36);

        stream.Position = start + 0xC0;

        stream.WriteUnsignedInt(256u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(32u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(288u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(2u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(304u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(9u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(320u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(16u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(352u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(32u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(384u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(2u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(400u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(12u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(336u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(16u, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        stream.Position = start + Constants.HEX_100;

        foreach (ChunkAttrModel x in ChunkAttrs)
        {
            x.WriteTo(stream);
        }

        stream.Position = start + Constants.HEX_120;

        foreach (ushort x in ChunkMChunks)
        {
            stream.WriteUnsignedInt(x, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        }

        stream.Position = start + 0x130;

        foreach (string x in ChunkLabels)
        {
            stream.Write(Encoding.ASCII.GetBytes(x), 0, x.Length);
        }

        stream.Position = start + Constants.HEX_140;

        foreach (MChunkAttrModel x in MChunkAttrs)
        {
            x.WriteTo(stream);
        }

        stream.Position = start + 0x150;

        foreach (MChunkAttrModel x in InnerMChunkAttrs)
        {
            x.WriteTo(stream);
        }

        stream.Position = start + Constants.HEX_160;

        foreach (ScenarioAttrModel x in ScenarioAttrs)
        {
            x.WriteTo(stream);
        }

        stream.Position = start + 0x180;

        foreach (ushort x in ScenarioChunks)
        {
            stream.WriteUnsignedInt(x, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        }

        stream.Position = start + 0x190;

        foreach (string x in ScenarioLabels)
        {
            stream.Write(Encoding.ASCII.GetBytes(x), 0, x.Length);
        }
    }

    #endregion Public Methods

}
