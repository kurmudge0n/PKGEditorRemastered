using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Entries;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Validates the Hashes and Signatures of a Package
/// </summary>
/// <remarks>
/// Builds the list of validation checks for the package and performs them against the package stream.
/// </remarks>
/// <param name="package">Package</param>
public class PKGValidator(Package package)
{

    #region Fields

    /// <summary>
    /// The Package to Validate
    /// </summary>
    private readonly Package _package = package;

    /// <summary>
    /// General Digests
    /// </summary>
    private readonly Dictionary<GENERAL_DIGEST, Tuple<string, string>> _generalDigests = new()
    {
        {
            GENERAL_DIGEST.ContentDigest,
            Tuple.Create(
                "Content Digest",
                "A hash of the Content ID, DRM type, Content Type, PFS Image digest, and Major Param digest"
            )
        },

        { GENERAL_DIGEST.GameDigest, Tuple.Create("Game Digest", "The PFS image digest") },

        {
            GENERAL_DIGEST.HeaderDigest,
            Tuple.Create(
                "Header Digest",
                $"A hash of the first 64 bytes and the 128 bytes at 0x{Constants.HEX_400:X} of the PKG"
            )
        },

        { GENERAL_DIGEST.SystemDigest, Tuple.Create("System Digest", "???") },

        {
            GENERAL_DIGEST.MajorParamDigest,
            Tuple.Create(
                "Major Param Digest",
                "A hash of the ATTRIBUTE, CATEGORY, FORMAT, and PUBTOOLVER param.sfo entries"
            )
        },

        { GENERAL_DIGEST.ParamDigest, Tuple.Create("Param Digest", "A hash of the entire param.sfo file (entry)") },
        { GENERAL_DIGEST.PlaygoDigest, Tuple.Create("PlayGo Digest", "???") },
        { GENERAL_DIGEST.TrophyDigest, Tuple.Create("Trophy Digest", "???") },
        { GENERAL_DIGEST.ManualDigest, Tuple.Create("Manual Digest", "???") },
        { GENERAL_DIGEST.KeymapDigest, Tuple.Create("Keymap Digest", "???") },
        { GENERAL_DIGEST.OriginDigest, Tuple.Create("Origin Digest", "???") },
        { GENERAL_DIGEST.TargetDigest, Tuple.Create("Target Digest", "???") },
        { GENERAL_DIGEST.OriginGameDigest, Tuple.Create("Origin Game Digest", "???") },
        { GENERAL_DIGEST.TargetGameDigest, Tuple.Create("Target Game Digest", "???") },
    };

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Builds the List of Validation Checks for the PKG
    /// </summary>
    /// <param name="stream">PKG Stream</param>
    /// <returns>The list of validation checks</returns>
    public List<Validation> Validations(Stream stream)
    {
        List<Validation> validations = [];

        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Limit,
                    "PKG Size",
                    "The PKG should be aligned to 0x8000 and have a minimum size of 1MB",
                    Constants.HEX_418
                ) {
                    Validate = () => _package.Header.MountImageSize % Constants.HEX_8000 == 0
                        && _package.Header.MountImageSize >= Constants.HEX_100000
                            ? VALIDATION_RESULT.OK
                            : VALIDATION_RESULT.Fail
                }
            );
        }

        // Create validators for PKG general digests
        foreach (KeyValuePair<GENERAL_DIGEST, byte[]> digest in GetGeneralDigestsEntry().Digests)
        {
            // Skip the GENERAL_DIGEST.DigestMetaData digest, as it is not a hash of any data.
            if (digest.Key == GENERAL_DIGEST.DigestMetaData)
            {
                continue;
            }

            // Skip any digests that are not set in the GENERAL_DIGESTS entry.
            if (!GetGeneralDigestsEntry().SetDigests.HasFlag(digest.Key))
            {
                continue;
            }

            Tuple<string, string> meta = _generalDigests[digest.Key];
            uint generalDigestsLoc = GetGeneralDigestsEntry().EntryMetadata.DataOffset;

            // Create a validation for the digest
            Validation validation = new(
                VALIDATION_TYPE.Hash,
                meta.Item1,
                meta.Item2,
                generalDigestsLoc + ((int)Math.Log((int)digest.Key, 2) * 32)
            );

            switch (digest.Key)
            {
                case GENERAL_DIGEST.ContentDigest:
                    validation.Validate = () => CheckHashes(
                        GetGeneralDigestsEntry().Digests[GENERAL_DIGEST.ContentDigest],
                        _package.ComputeContentDigest()
                    );

                    break;

                case GENERAL_DIGEST.GameDigest:
                    validation.Validate = () => CheckHashes(
                        GetGeneralDigestsEntry().Digests[GENERAL_DIGEST.GameDigest],
                        _package.Header.PFS_image_digest
                    );

                    break;

                case GENERAL_DIGEST.HeaderDigest:
                    validation.Validate = () => CheckHashes(
                        GetGeneralDigestsEntry().Digests[GENERAL_DIGEST.HeaderDigest],
                        _package.ComputeHeaderDigest()
                    );

                    break;

                case GENERAL_DIGEST.MajorParamDigest:
                    validation.Validate = () => CheckHashes(
                        GetGeneralDigestsEntry().Digests[GENERAL_DIGEST.MajorParamDigest],
                        _package.ComputeMajorParamDigest()
                    );

                    break;

                case GENERAL_DIGEST.ParamDigest:
                    validation.Validate = () => CheckHashes(
                        GetGeneralDigestsEntry().Digests[GENERAL_DIGEST.ParamDigest],

                        SHA256.HashData(
                            (
                                _package.ParamSFO ?? throw new InvalidDataException("The package is missing param.sfo.")
                            ).ParamSFO.Serialize()
                        )
                    );

                    break;

                default:

                    // Don't know how to compute other hashes, so skip them.
                    continue;
            }

            validations.Add(validation);
        }

        GenericEntry digests = _package.Digests
            ?? throw new InvalidDataException("The package is missing its digest table.");

        uint digestsOffset = _package.Metas.Metadata.First(m => m.ID == ENTRY_ID.Digests).DataOffset;

        // Create validators for each entry in the PKG digest table
        for (int i = 1; i < _package.Metas.Metadata.Count; i++)
        {
            MetaEntryModel meta = _package.Metas.Metadata[i];
            int j = i;

            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Hash,
                    $"{meta.ID} digest",
                    $"Hash of the {meta.ID} entry",
                    digests.EntryMetadata.DataOffset + (32 * j)
                ) {
                    ReadBytes = meta.DataSize,

                    Validate = () => CheckHashes(
                        [..
                            (digests.FileData ?? throw new InvalidDataException("The PKG digest table has no data."))
                                .Skip(32 * j)
                                .Take(32)
                        ],

                        Utilities.ComputeSHA256Hash(stream, meta.DataOffset, meta.DataSize)
                    ),
                }
            );
        }

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PFS Signed Digest",
                $"A hash of the first 0x{Constants.HEX_10000:X} bytes of the PFS image",
                Constants.HEX_460
            ) {
                ReadBytes = Constants.HEX_10000,

                Validate = () => CheckHashes(
                    _package.Header.PFS_signed_digest,

                    Utilities.ComputeSHA256Hash(
                        stream,
                        (long)_package.Header.PFS_image_offset,
                        Constants.HEX_10000
                    )
                )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PFS Image Digest",
                "A hash of the entire PFS image",
                Constants.HEX_440
            ) {
                ReadBytes = checked((long)_package.Header.PFS_image_size),

                Validate = () => CheckHashes(
                    _package.Header.PFS_image_digest,
                    Utilities.ComputeSHA256Hash(
                        stream,
                        (long)_package.Header.PFS_image_offset,
                        (long)_package.Header.PFS_image_size
                    )
                )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "Body Digest",
                "Hash of the PKG body (entry filesystem)",
                Constants.HEX_160
            ) {
                ReadBytes = checked((long)_package.Header.BodySize),

                Validate = () => CheckHashes(
                    _package.Header.BodyDigest,

                    Utilities.ComputeSHA256Hash(
                        stream,
                        (long)_package.Header.BodyOffset,
                        (long)_package.Header.BodySize
                    )
                )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "Digest Table Hash",
                "Hash of the entry digests table",
                Constants.HEX_140
            ) {
                Validate = () => CheckHashes(
                    _package.Header.DigestTableHash,

                    SHA256.HashData(
                        _package.Digests?.FileData
                            ?? throw new InvalidDataException("The PKG digest table has no data.")
                    )
                )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "SC Entries Hash 1",
                "Hash of 5 entries (ENTRY_KEYS, IMAGE_KEY, GENERAL_DIGESTS, METAS, DIGESTS)",
                Constants.HEX_100
            ) {
                ReadBytes = _package.Metas.Metadata
                    .Where(meta => meta.ID is ENTRY_ID.EntryKeys
                        or ENTRY_ID.ImageKey
                        or ENTRY_ID.GeneralDigests
                        or ENTRY_ID.Metas
                        or ENTRY_ID.Digests
                    )
                    .Sum(meta => meta.DataSize),

                Validate = () => {
                    MemoryStream memStream = new();

                    foreach (
                        Entry entry in new Entry[]
                        {
                            _package.EntryKeys
                                ?? throw new InvalidDataException("The package is missing entry keys."),

                            _package.ImageKey
                                ?? throw new InvalidDataException("The package is missing its image key."),

                            GetGeneralDigestsEntry(),
                            _package.Metas,

                            _package.Digests
                                ?? throw new InvalidDataException("The package is missing its digest table.")
                        }
                    )
                    {
                        new SubStream(
                            stream,
                            entry.EntryMetadata.DataOffset,
                            entry.EntryMetadata.DataSize
                        ).CopyTo(memStream);
                    }

                    return CheckHashes(_package.Header.SCEntries1Hash, Utilities.ComputeSHA256Hash(memStream));
                }
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "SC Entries Hash 2",
                "Hash of 4 entries (ENTRY_KEYS, IMAGE_KEY, GENERAL_DIGESTS, METAS)",
                Constants.HEX_120
            ) {
                ReadBytes = _package.Metas.Metadata
                    .Where(meta => meta.ID is ENTRY_ID.EntryKeys or ENTRY_ID.ImageKey or ENTRY_ID.GeneralDigests)
                    .Sum(meta => meta.DataSize) + _package.Header.SCEntryCount * 0x20L,

                Validate = () => {
                    MemoryStream memStream = new();

                    KeysEntry entryKeys = _package.EntryKeys
                        ?? throw new InvalidDataException("The package is missing entry keys.");

                    GenericEntry imageKey = _package.ImageKey
                        ?? throw new InvalidDataException("The package is missing its image key.");

                    // Copy the data for the 4 entries to a memory stream and compute the hash.
                    foreach (
                        Entry entry in new Entry[]
                        {
                            entryKeys,
                            imageKey,
                            GetGeneralDigestsEntry(),
                            _package.Metas
                        }
                    )
                    {
                        long size = entry.EntryMetadata.DataSize;

                        if (entry.ID == ENTRY_ID.Metas)
                        {
                            size = _package.Header.SCEntryCount * Constants.HEX_20;
                        }

                        new SubStream(stream, entry.EntryMetadata.DataOffset, size).CopyTo(memStream);
                    }

                    return CheckHashes(_package.Header.SCEntries2Hash, Utilities.ComputeSHA256Hash(memStream));
                }
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PKG Header Digest",
                $"Hash of the first 0x{Constants.HEX_FE0:X} bytes of the PKG",
                Constants.HEX_FE0
            ) {
                ReadBytes = Constants.HEX_FE0,

                Validate = () => CheckHashes(
                    _package.HeaderDigest,
                    Utilities.ComputeSHA256Hash(stream, 0, Constants.HEX_FE0)
                )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Signature,
                "PKG Header Signature",
                $"Signed hash of the first 0x{Constants.HEX_1000:X} bytes of the PKG",
                Constants.HEX_1000
            ) {
                ReadBytes = Constants.HEX_1000,

                Validate = () => {
                    byte[] headerSHA256 = Utilities.ComputeSHA256Hash(stream, 0, Constants.HEX_1000);
                    byte[] sig = Utilities.GenerateRSA2048EncryptKey(Keys.PKGSignKey, headerSHA256);

                    return sig.SequenceEqual(_package.HeaderSignature)
                        ? VALIDATION_RESULT.OK
                        : VALIDATION_RESULT.NoKey;
                }
            }
        );

        if (_package.LicenseDAT is RIF.LicenseDAT licenseDAT)
        {
            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Signature,
                    "Debug RIF Signature",
                    "Signed hash of the debug RIF secret",
                    licenseDAT.EntryMetadata.DataOffset + 0x300
                ) {
                    Validate = () => {
                        using MemoryStream memStream = new();

                        licenseDAT.Write(memStream);

                        byte[] hash = Utilities.ComputeSHA256Hash(memStream, 0, 0x300);

                        return Utilities.RSA2048VerifySHA256(hash, licenseDAT.Signature, RSAKeysetDebugRIF.Parameters)
                            ? VALIDATION_RESULT.OK
                            : VALIDATION_RESULT.Fail;
                    }
                }
            );
        }

        return validations;
    }

    /// <summary>
    /// Checks the Hashes and Signatures for This PKG
    /// </summary>
    /// <param name="stream">PKG Stream</param>
    /// <returns>The validation steps and their results</returns>
    public IEnumerable<Tuple<Validation, VALIDATION_RESULT>> Validate(Stream stream)
    {
        // Perform each validation and return the result.
        foreach (Validation validation in Validations(stream))
        {
            Func<VALIDATION_RESULT> validate = validation.Validate
                ?? throw new InvalidOperationException($"Validation '{validation.Name}' has no callback.");

            yield return Tuple.Create(validation, validate());
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gets the General Digests Entry
    /// </summary>
    /// <returns>The General Digests entry</returns>
    private GeneralDigestsEntry GetGeneralDigestsEntry()
    {
        return _package.GeneralDigests ?? throw new InvalidDataException("The package is missing general digests.");
    }

    /// <summary>
    /// Compares the Expected and Actual Hashes
    /// </summary>
    /// <param name="expected">Expected Hash</param>
    /// <param name="actual">Actual Hash</param>
    /// <returns>The validation result</returns>
    private static VALIDATION_RESULT CheckHashes(byte[] expected, byte[] actual)
    {
        return expected.SequenceEqual(actual)
            ? VALIDATION_RESULT.OK
            : VALIDATION_RESULT.Fail;
    }

    #endregion Private Methods

}
