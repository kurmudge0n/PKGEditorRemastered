using System;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Identifies the Source Used to Build a Detached Browser Snapshot
/// </summary>
/// <param name="Path">Canonical Source Path</param>
/// <param name="Length">Source Length In Bytes</param>
/// <param name="LastWriteTimeUtc">Source Last Write Time In UTC</param>
public sealed record PFSSourceModel(string Path, long Length, DateTime LastWriteTimeUtc);
