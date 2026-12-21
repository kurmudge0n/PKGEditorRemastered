using Microsoft.Maui.Storage;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Stores Plaintext Passcodes and Hexadecimal Encryption Keys in the Legacy JSON Dictionary Format
/// </summary>
/// <remarks>
/// Use <see cref="Shared"/> for concurrent documents, or <see cref="Load"/> for an isolated snapshot.
/// Lookups return null when absent; updates affect memory only until <see cref="Save"/> succeeds.
/// Save merges only this instance's pending updates into the latest file, preserving unrelated entries.
/// Calls and saves to the same path are serialized within this process; conflicting updates use the
/// last successful save. An existing database in the previous default location is copied once when the
/// new default file does not exist. Missing files load as empty; malformed JSON, invalid schema and I/O
/// errors propagate to the caller. Keys are not logged or encrypted; callers must not log secret values.
/// </remarks>
public sealed class KeyDatabaseService
{

    #region Fields

    /// <summary>
    /// Locks Shared by Database Paths Within This Process
    /// </summary>
    private static readonly ConcurrentDictionary<string, object> s_pathLocks = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Lazily Loaded Default Service
    /// </summary>
    private static readonly Lazy<KeyDatabaseService> s_sharedInstance = new(() => Load());

    /// <summary>
    /// Synchronizes Default Database Path Initialization
    /// </summary>
    private static readonly Lock s_defaultPathLock = new();

    /// <summary>
    /// Legacy JSON Serialization Options
    /// </summary>
    private static readonly JsonSerializerOptions s_serializerOptions = new() { WriteIndented = true };

    /// <summary>
    /// Synchronization Lock for This Database Path
    /// </summary>
    private readonly object _sync;

    /// <summary>
    /// Current Database Snapshot
    /// </summary>
    private KeyDatabaseModel _database;

    /// <summary>
    /// Updates Awaiting Successful Persistence
    /// </summary>
    private readonly KeyDatabaseModel _pending = new();

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the Default Location Beside the MAUI Preferences File
    /// </summary>
    public static string DefaultPath { get; } = ResolveDefaultPath();

    /// <summary>
    /// Gets the Lazily Loaded, Thread-Safe Default Service Shared by All Documents
    /// </summary>
    /// <remarks>
    /// The first access can throw the same errors as <see cref="Load"/>.
    /// </remarks>
    public static KeyDatabaseService Shared => s_sharedInstance.Value;

    /// <summary>
    /// Gets the Absolute File Path Used by This Instance
    /// </summary>
    public string FilePath { get; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes an Isolated Snapshot Sharing Its Path's Synchronization Lock
    /// </summary>
    /// <param name="path">Database Path</param>
    /// <param name="pathLock">Shared Path Lock</param>
    /// <param name="initial">Initial Snapshot</param>
    private KeyDatabaseService(
        string path,
        object pathLock,
        KeyDatabaseModel initial
    )
    {
        FilePath = path;

        _sync = pathLock;

        _database = initial;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Loads a New Service Snapshot From Path, or <see cref="DefaultPath"/> When Path Is Null.
    /// A Missing File Returns an Empty Service Without Creating Directories or Files
    /// </summary>
    /// <param name="path">Optional JSON database path; relative paths are resolved at load time.</param>
    /// <returns>A new service containing all valid entries from the file.</returns>
    /// <exception cref="JsonException">The file contains malformed JSON.</exception>
    /// <exception cref="InvalidDataException">The JSON does not match the dictionary schema.</exception>
    /// <exception cref="IOException">The file cannot be read.</exception>
    /// <exception cref="UnauthorizedAccessException">Access to the file is denied.</exception>
    public static KeyDatabaseService Load(string? path = null)
    {
        string fullPath = Path.GetFullPath(path ?? DefaultPath);
        object pathLock = s_pathLocks.GetOrAdd(fullPath, _ => new object());

        lock (pathLock)
        {
            return new KeyDatabaseService(fullPath, pathLock, ReadDatabase(fullPath));
        }
    }

    /// <summary>
    /// Returns the Plaintext Passcode for contentId, or Null If Absent
    /// </summary>
    public string? GetPasscode(string contentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);

        lock (_sync)
        {
            return _database.Passcodes.GetValueOrDefault(contentId);
        }
    }

    /// <summary>
    /// Returns the Stored Hexadecimal EKPFS Key for contentId, or Null If Absent
    /// </summary>
    public string? GetEKPFS(string contentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);

        lock (_sync)
        {
            return _database.EKPFS.GetValueOrDefault(contentId);
        }
    }

    /// <summary>
    /// Returns the Digest-Specific XTS Pair, Falling Back to the Legacy Content-ID Entry, or Null When Neither Exists
    /// </summary>
    /// <remarks>
    /// The returned pair is immutable.
    /// </remarks>
    /// <param name="contentId">Package content ID, matched ordinally and case-sensitively.</param>
    /// <param name="pfsImageDigest">PFS image digest containing at least four bytes.</param>
    /// <returns>The Data/Tweak hexadecimal strings, or null.</returns>
    public XTSKeyModel? GetXTS(string contentId, ReadOnlySpan<byte> pfsImageDigest)
    {
        string key = GetXTSEntryId(contentId, pfsImageDigest);

        lock (_sync)
        {
            return _database.XTS.GetValueOrDefault(key) ?? _database.XTS.GetValueOrDefault(contentId);
        }
    }

    /// <summary>
    /// Sets a Plaintext Passcode in Memory
    /// </summary>
    /// <remarks>
    /// Call Save to persist it.
    /// </remarks>
    public void SetPasscode(string contentId, string passcode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);
        ArgumentNullException.ThrowIfNull(passcode);

        lock (_sync)
        {
            _database.Passcodes[contentId] = passcode;

            _pending.Passcodes[contentId] = passcode;
        }
    }

    /// <summary>
    /// Sets a Hexadecimal EKPFS String in Memory. Call Save to Persist It
    /// </summary>
    /// <remarks>Strings are stored verbatim, without imposing new restrictions on legacy values.</remarks>
    public void SetEKPFS(string contentId, string ekpfs)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);
        ArgumentNullException.ThrowIfNull(ekpfs);

        lock (_sync)
        {
            _database.EKPFS[contentId] = ekpfs;

            _pending.EKPFS[contentId] = ekpfs;
        }
    }

    /// <summary>
    /// Sets a Digest-Specific Hexadecimal XTS Pair in Memory, Leaving Any Legacy Fallback Intact
    /// </summary>
    /// <remarks>
    /// Call Save to persist it. Strings are stored verbatim.
    /// </remarks>
    public void SetXTS(
        string contentId,
        ReadOnlySpan<byte> pfsImageDigest,
        string data,
        string tweak
    )
    {
        string key = GetXTSEntryId(contentId, pfsImageDigest);

        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(tweak);

        XTSKeyModel value = new(data, tweak);

        lock (_sync)
        {
            _database.XTS[key] = value;

            _pending.XTS[key] = value;
        }
    }

    /// <summary>
    /// Returns contentId + '-' + the First Four Digest Bytes as Uppercase Hexadecimal
    /// </summary>
    /// <exception cref="ArgumentException">The content ID is blank or the digest is shorter than four bytes.</exception>
    public static string GetXTSEntryId(string contentId, ReadOnlySpan<byte> pfsImageDigest)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentId);

        if (pfsImageDigest.Length < 4)
        {
            throw new ArgumentException(
                "The PFS image digest must contain at least four bytes.",
                nameof(pfsImageDigest)
            );
        }

        return contentId + "-" + Convert.ToHexString(pfsImageDigest[..4]);
    }

    /// <summary>
    /// Merges Pending Updates with the Latest on-Disk Entries and Atomically Replaces the JSON File.
    /// Creates the Destination Directory If Needed. A Successful Save Refreshes This Instance's Snapshot
    /// </summary>
    /// <remarks>
    /// Malformed existing files are never overwritten. A failed save retains pending updates for retry.
    /// Writes use a unique sibling file, flush it to disk, and then replace or move it into place.
    /// JSON uses Passcodes, EKPFS and XTS objects; XTS values contain Data and Tweak strings.
    /// Unknown JSON members are retained. There is no automatic save on update or disposal.
    /// </remarks>
    /// <exception cref="JsonException">The current file contains malformed JSON.</exception>
    /// <exception cref="InvalidDataException">The current file has an invalid schema.</exception>
    /// <exception cref="IOException">Reading, writing, flushing or replacing the file fails.</exception>
    /// <exception cref="UnauthorizedAccessException">Access to the destination is denied.</exception>
    /// <exception cref="AggregateException">Both the write and staging-file cleanup fail; both errors are retained.</exception>
    public void Save()
    {
        lock (_sync)
        {
            KeyDatabaseModel latest = ReadDatabase(FilePath);

            Merge(latest.Passcodes, _pending.Passcodes);
            Merge(latest.EKPFS, _pending.EKPFS);
            Merge(latest.XTS, _pending.XTS);

            string directory = Path.GetDirectoryName(FilePath)
                ?? throw new InvalidOperationException("The key database directory could not be determined.");

            _ = Directory.CreateDirectory(directory);

            string stagingPath = Path.Combine(directory, ".keydb-" + Guid.NewGuid().ToString("N") + ".json");

            try
            {
                using (FileStream stream = new(stagingPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, latest, s_serializerOptions);
                    stream.Flush(flushToDisk: true);
                }

                if (File.Exists(FilePath))
                {
                    File.Replace(stagingPath, FilePath, null);
                }
                else
                {
                    File.Move(stagingPath, FilePath);
                }
            }
            catch (Exception writeError)
            {
                try
                {
                    File.Delete(stagingPath);
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(
                        "Key database write and staging-file cleanup failed.",
                        writeError,
                        cleanupError
                    );
                }

                throw;
            }

            _database = latest;

            _pending.Passcodes.Clear();
            _pending.EKPFS.Clear();
            _pending.XTS.Clear();
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Resolves the Database Path Beside MAUI's Preferences File and Preserves Existing Key Databases
    /// </summary>
    /// <returns>Default Key Database Path</returns>
    private static string ResolveDefaultPath()
    {
        string appDataDirectory = FileSystem.AppDataDirectory;
        string settingsDirectory = Path.GetFullPath(Path.Combine(appDataDirectory, "..", "Settings"));
        string destination = Path.Combine(settingsDirectory, "keydb.json");
        string legacyPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PKG Editor Remastered",
            "keydb.json"
        );

        lock (s_defaultPathLock)
        {
            if (File.Exists(destination) || !File.Exists(legacyPath))
            {
                return destination;
            }

            _ = Directory.CreateDirectory(settingsDirectory);

            string stagingPath = Path.Combine(settingsDirectory, $".keydb-{Guid.NewGuid():N}.json");

            try
            {
                File.Copy(legacyPath, stagingPath);
                File.Move(stagingPath, destination);
            }
            catch (Exception migrationError)
            {
                try
                {
                    File.Delete(stagingPath);
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(
                        "Key database migration and staging-file cleanup failed.",
                        migrationError,
                        cleanupError
                    );
                }

                throw;
            }
        }

        return destination;
    }

    /// <summary>
    /// Reads and Validates a Legacy JSON Key Database
    /// </summary>
    /// <param name="path">Database Path</param>
    /// <returns>Validated Snapshot Or An Empty Snapshot When The File Does Not Exist</returns>
    private static KeyDatabaseModel ReadDatabase(string path)
    {
        FileStream stream;

        try
        {
            stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        catch (FileNotFoundException)
        {
            return new KeyDatabaseModel();
        }
        catch (DirectoryNotFoundException)
        {
            return new KeyDatabaseModel();
        }

        using (stream)
        using (JsonDocument document = JsonDocument.Parse(stream))
        {
            KeyDatabaseModel result = new();

            foreach (JsonProperty property in GetMembers(document.RootElement))
            {
                switch (property.Name)
                {
                    case "Passcodes":
                        ReadStrings(property.Value, result.Passcodes);
                        break;
                    case "EKPFS":
                        ReadStrings(property.Value, result.EKPFS);
                        break;
                    case "XTS":
                        foreach (JsonProperty entry in GetMembers(property.Value))
                        {
                            Dictionary<string, JsonElement> members = new(StringComparer.Ordinal);

                            foreach (JsonProperty member in GetMembers(entry.Value))
                            {
                                members.Add(member.Name, member.Value.Clone());
                            }

                            if (
                                !members.Remove("Data", out JsonElement data)
                                || !members.Remove("Tweak", out JsonElement tweak)
                            )
                            {
                                throw InvalidSchema();
                            }

                            result.XTS.Add(
                                entry.Name,
                                new XTSKeyModel(ReadString(data), ReadString(tweak))
                                {
                                    AdditionalMembers = members
                                }
                            );
                        }

                        break;
                    default:
                        result.AdditionalMembers.Add(property.Name, property.Value.Clone());
                        break;
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Enumerates an Object's Unique, Nonblank JSON Members
    /// </summary>
    /// <param name="element">JSON Object</param>
    /// <returns>Validated JSON Members</returns>
    private static IEnumerable<JsonProperty> GetMembers(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw InvalidSchema();
        }

        HashSet<string> names = new(StringComparer.Ordinal);

        foreach (JsonProperty property in element.EnumerateObject())
        {
            if (string.IsNullOrWhiteSpace(property.Name) || !names.Add(property.Name))
            {
                throw InvalidSchema();
            }

            yield return property;
        }
    }

    /// <summary>
    /// Reads a Validated JSON Object Into a String Dictionary
    /// </summary>
    /// <param name="element">JSON Object</param>
    /// <param name="destination">Destination Dictionary</param>
    private static void ReadStrings(JsonElement element, Dictionary<string, string> destination)
    {
        foreach (JsonProperty property in GetMembers(element))
        {
            destination.Add(property.Name, ReadString(property.Value));
        }
    }

    /// <summary>
    /// Reads a Required JSON String Without Accepting Null or Other Value Types
    /// </summary>
    /// <param name="element">JSON Value</param>
    /// <returns>Validated String</returns>
    private static string ReadString(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.String)
        {
            throw InvalidSchema();
        }

        return element.GetString() ?? throw InvalidSchema();
    }

    /// <summary>
    /// Creates a Key Database Schema Validation Error
    /// </summary>
    /// <returns>Schema Validation Error</returns>
    private static InvalidDataException InvalidSchema()
    {
        return new("The key database has an invalid JSON dictionary schema.");
    }

    /// <summary>
    /// Merges Only Pending Entries Into the Latest Database Snapshot
    /// </summary>
    /// <typeparam name="T">Stored Value Type</typeparam>
    /// <param name="destination">Latest Stored Entries</param>
    /// <param name="updates">Pending Entries</param>
    private static void Merge<T>(Dictionary<string, T> destination, Dictionary<string, T> updates)
    {
        foreach (KeyValuePair<string, T> entry in updates)
        {
            destination[entry.Key] = entry.Value;
        }
    }

    #endregion Private Methods

}
