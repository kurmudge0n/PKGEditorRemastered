using System.Linq;

namespace PKGEditorRemastered.PlayGo.Models;

/// <summary>
/// Manifest Model
/// </summary>
internal static class ManifestModel
{

    #region Fields

    /// <summary>
    /// Default
    /// </summary>
    public static byte[] Default =
        [.. ("ï»¿<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"yes\"?>\r\n"
        + "<psproject fmt=\"playgo-manifest\" version=\"0990\">\r\n"
        + "  <volume>\r\n"
        + "    <chunk_info chunk_count=\"1\" scenario_count=\"1\">\r\n"
        + "      <scenarios default_id=\"0\">\r\n"
        + "        <scenario id=\"0\" type=\"sp\" initial_chunk_count=\"1\" label=\"Scenario #0\">0</scenario>\r\n"
        + "      </scenarios>\r\n"
        + "    </chunk_info>\r\n"
        + "  </volume>\r\n"
        + "</psproject>\r\n").Select(x => (byte)x)];

    #endregion Fields

}
