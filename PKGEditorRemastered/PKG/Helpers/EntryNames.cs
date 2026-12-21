using PKGEditorRemastered.PKG.Enums;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Entry Names
/// </summary>
public static class EntryNames
{

    #region Constructors

    /// <summary>
    /// Entry Names
    /// </summary>
    static EntryNames()
    {
        NameToID = [];

        IDToName = new()
        {
            { ENTRY_ID.Digests, ENTRY_ID.Digests.GetDescription() },
            { ENTRY_ID.EntryKeys, ENTRY_ID.EntryKeys.GetDescription() },
            { ENTRY_ID.ImageKey, ENTRY_ID.ImageKey.GetDescription() },
            { ENTRY_ID.GeneralDigests, ENTRY_ID.GeneralDigests.GetDescription() },
            { ENTRY_ID.Metas, ENTRY_ID.Metas.GetDescription() },
            { ENTRY_ID.EntryNames, ENTRY_ID.EntryNames.GetDescription() },
            { ENTRY_ID.LicenseDAT, ENTRY_ID.LicenseDAT.GetDescription() },
            { ENTRY_ID.LicenseInfo, ENTRY_ID.LicenseInfo.GetDescription() },
            { ENTRY_ID.NPTitleDAT, ENTRY_ID.NPTitleDAT.GetDescription() },
            { ENTRY_ID.NPBindDAT, ENTRY_ID.NPBindDAT.GetDescription() },
            { ENTRY_ID.SelfInfoDAT, ENTRY_ID.SelfInfoDAT.GetDescription() },
            { ENTRY_ID.ImageInfoDAT, ENTRY_ID.ImageInfoDAT.GetDescription() },
            { ENTRY_ID.TargetDeltaInfoDAT, ENTRY_ID.TargetDeltaInfoDAT.GetDescription() },
            { ENTRY_ID.OriginDeltaInfoDAT, ENTRY_ID.OriginDeltaInfoDAT.GetDescription() },
            { ENTRY_ID.PSReservedDAT, ENTRY_ID.PSReservedDAT.GetDescription() },
            { ENTRY_ID.ParamSFO, ENTRY_ID.ParamSFO.GetDescription() },
            { ENTRY_ID.PlayGoChunkDAT, ENTRY_ID.PlayGoChunkDAT.GetDescription() },
            { ENTRY_ID.PlayGoChunkSHA, ENTRY_ID.PlayGoChunkSHA.GetDescription() },
            { ENTRY_ID.PlayGoManifestXML, ENTRY_ID.PlayGoManifestXML.GetDescription() },
            { ENTRY_ID.PronunciationSignature, ENTRY_ID.PronunciationSignature.GetDescription() },
            { ENTRY_ID.PronunciationXML, ENTRY_ID.PronunciationXML.GetDescription() },
            { ENTRY_ID.Pic1PNG, ENTRY_ID.Pic1PNG.GetDescription() },
            { ENTRY_ID.PubToolInfoDAT, ENTRY_ID.PubToolInfoDAT.GetDescription() },
            { ENTRY_ID.AppPlayGoChunkDAT, ENTRY_ID.AppPlayGoChunkDAT.GetDescription() },
            { ENTRY_ID.AppPlayGoChunkSHA, ENTRY_ID.AppPlayGoChunkSHA.GetDescription() },
            { ENTRY_ID.AppPlayGoManifestXML, ENTRY_ID.AppPlayGoManifestXML.GetDescription() },
            { ENTRY_ID.ShareParamJSON, ENTRY_ID.ShareParamJSON.GetDescription() },
            { ENTRY_ID.ShareOverlayImagePNG, ENTRY_ID.ShareOverlayImagePNG.GetDescription() },
            { ENTRY_ID.SaveDataPNG, ENTRY_ID.SaveDataPNG.GetDescription() },
            { ENTRY_ID.SharePrivacyGuardImagePNG, ENTRY_ID.SharePrivacyGuardImagePNG.GetDescription() },
            { ENTRY_ID.Icon0PNG, ENTRY_ID.Icon0PNG.GetDescription() },
            { ENTRY_ID.Pic0PNG, ENTRY_ID.Pic0PNG.GetDescription() },
            { ENTRY_ID.Sound0ATRAC9, ENTRY_ID.Sound0ATRAC9.GetDescription() },
            { ENTRY_ID.ChangeInfoChangeInfoXML, ENTRY_ID.ChangeInfoChangeInfoXML.GetDescription() },
            { ENTRY_ID.Icon0DDS, ENTRY_ID.Icon0DDS.GetDescription() },
            { ENTRY_ID.Pic0DDS, ENTRY_ID.Pic0DDS.GetDescription() },
            { ENTRY_ID.Pic1DDS, ENTRY_ID.Pic1DDS.GetDescription() }
        };

        for (int i = 0; i < 31; i++)
        {
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.Icon000PNG + i), $"icon0_{i:d2}.png");
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.Icon000DDS + i), $"icon0_{i:d2}.dds");
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.Pic100PNG + i), $"pic1_{i:d2}.png");
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.Pic100DDS + i), $"pic1_{i:d2}.dds");
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.ChangeinfoChangeinfo00XML + i), $"changeinfo/changeinfo_{i:d2}.xml");

            if (i < 10)
            {
                IDToName.Add((ENTRY_ID)((int)ENTRY_ID.KeymapRp001PNG + i), $"keymap_rp/0{i + 1:d2}.png");
            }

            for (int j = 0; j < 10; j++)
            {
                IDToName.Add(
                    (ENTRY_ID)((int)ENTRY_ID.KeymapRp00001PNG + (16 * i) + j),
                    $"keymap_rp/{i:d2}/0{j + 1:d2}.png"
                );
            }
        }

        for (int i = 0; i < 100; i++)
        {
            IDToName.Add((ENTRY_ID)((int)ENTRY_ID.TrophyTrophy00TRP + i), $"trophy/trophy{i:d2}.trp");
        }

        foreach (KeyValuePair<ENTRY_ID, string> kv in IDToName)
        {
            NameToID.Add(kv.Value, kv.Key);
        }
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Name to ID
    /// </summary>
    /// <value>Entry IDs indexed by name</value>
    public static Dictionary<string, ENTRY_ID> NameToID { get; set; }

    /// <summary>
    /// ID to Name
    /// </summary>
    /// <value>Entry names indexed by ID</value>
    public static Dictionary<ENTRY_ID, string> IDToName { get; set; }

    #endregion Properties

}
