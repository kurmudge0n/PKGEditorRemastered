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
/// PKG Validator
/// </summary>
/// <param name="pkg">PKG</param>
public class PKGValidator(PKG pkg)
{

    #region Private Methods

    /// <summary>
    /// Get General Digests
    /// </summary>
    /// <returns>General Digests Entry</returns>
    private GeneralDigestsEntry GetGeneralDigests()
    {
        return _pkg.GeneralDigests ?? throw new InvalidDataException("The package is missing general digests.");
    }

    /// <summary>
    /// Check Hashes
    /// </summary>
    /// <param name="expected">Expected</param>
    /// <param name="actual">Actual</param>
    /// <returns>Validation Result Result</returns>
    private static VALIDATION_RESULT CheckHashes(byte[] expected, byte[] actual)
    {
        if (expected.SequenceEqual(actual))
        {
            return VALIDATION_RESULT.Ok;
        }
        else
        {
            return VALIDATION_RESULT.Fail;
        }
    }

    #endregion Private Methods

    #region Fields

    /// <summary>
    /// PKG
    /// </summary>
    private readonly PKG _pkg = pkg;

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
        { GENERAL_DIGEST.PlaygoDigest, Tuple.Create("Playgo Digest", "???") },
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
    /// Validations
    /// </summary>
    /// <param name="pkgStream">PKG Stream</param>
    /// <returns>List&lt;Validation&gt; Result</returns>
    public List<Validation> Validations(Stream pkgStream)
    {
        List<Validation> validations = [];

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Limit,
                    "PKG Size",
                    "The PKG should be aligned to 0x8000 and have a minimum size of 1MB",
                    0x418
                )
                {
                    Validate = () => _pkg.Header.MountImageSize % 0x8000 == 0
                        && _pkg.Header.MountImageSize >= 0x100000
                            ? VALIDATION_RESULT.Ok
                            : VALIDATION_RESULT.Fail
                }
            );
        }

        // Create validators for PKG general digests
        foreach (KeyValuePair<GENERAL_DIGEST, byte[]> d in GetGeneralDigests().Digests)
        {
            if (d.Key == GENERAL_DIGEST.DigestMetaData)
            {
                continue;
            }

            if (!GetGeneralDigests().SetDigests.HasFlag(d.Key))
            {
                continue;
            }

            Tuple<string, string> meta = _generalDigests[d.Key];
            uint generalDigestsLoc = GetGeneralDigests().Metadata.DataOffset;

            Validation validation = new(
                VALIDATION_TYPE.Hash,
                meta.Item1,
                meta.Item2,
                generalDigestsLoc + ((int)Math.Log((int)d.Key, 2) * 32)
            );

            switch (d.Key)
            {
                case GENERAL_DIGEST.ContentDigest:
                    validation.Validate = () =>
                        CheckHashes(
                            GetGeneralDigests().Digests[GENERAL_DIGEST.ContentDigest],
                            _pkg.ComputeContentDigest()
                        );

                    break;
                case GENERAL_DIGEST.GameDigest:
                    validation.Validate = () =>
                        CheckHashes(
                            GetGeneralDigests().Digests[GENERAL_DIGEST.GameDigest],
                            _pkg.Header.PFS_image_digest
                        );

                    break;
                case GENERAL_DIGEST.HeaderDigest:
                    validation.Validate = () =>
                        CheckHashes(GetGeneralDigests().Digests[GENERAL_DIGEST.HeaderDigest], _pkg.ComputeHeaderDigest());

                    break;
                case GENERAL_DIGEST.MajorParamDigest:
                    validation.Validate = () =>
                        CheckHashes(
                            GetGeneralDigests().Digests[GENERAL_DIGEST.MajorParamDigest],
                            _pkg.ComputeMajorParamDigest()
                        );

                    break;
                case GENERAL_DIGEST.ParamDigest:
                    validation.Validate = () =>
                        CheckHashes(
                            GetGeneralDigests().Digests[GENERAL_DIGEST.ParamDigest],
                            SHA256.HashData((_pkg.ParamSFO
                                ?? throw new InvalidDataException("The package is missing param.sfo."))
                                .ParamSFO.Serialize())
                        );

                    break;
                default:

                    // Don't know how to compute other hashes, so skip them.
                    continue;
            }

            validations.Add(validation);
        }

        GenericEntry digests = _pkg.Digests
            ?? throw new InvalidDataException("The package is missing its digest table.");

        uint digestsOffset = _pkg.Metas.Metas.First(m => m.ID == ENTRY_ID.Digests).DataOffset;

        for (int i = 1; i < _pkg.Metas.Metas.Count; i++)
        {
            MetaEntryModel meta = _pkg.Metas.Metas[i];
            int j = i;

            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Hash,
                    $"{meta.ID} digest",
                    $"Hash of the {meta.ID} entry",
                    digests.Metadata.DataOffset + (32 * j)
                )
                {
                    ReadBytes = meta.DataSize,
                    Validate = () =>
                        CheckHashes(
                            [.. (digests.FileData ?? throw new InvalidDataException("The PKG digest table has no data."))
                                .Skip(32 * j).Take(32)],
                            Utilities.ComputeSHA256Hash(pkgStream, meta.DataOffset, meta.DataSize)
                        ),
                }
            );
        }

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PFS Signed Digest",
                $"A hash of the first 0x{Constants.HEX_10000:X} bytes of the PFS image",
                0x460
            )
            {
                ReadBytes = Constants.HEX_10000,
                Validate = () =>
                    CheckHashes(
                        _pkg.Header.PFS_signed_digest,
                        Utilities.ComputeSHA256Hash(pkgStream, (long)_pkg.Header.PFS_image_offset, Constants.HEX_10000)
                    )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PFS Image Digest",
                "A hash of the entire PFS image",
                0x440
            )
            {
                ReadBytes = checked((long)_pkg.Header.PFS_image_size),
                Validate = () =>
                    CheckHashes(
                        _pkg.Header.PFS_image_digest,
                        Utilities.ComputeSHA256Hash(pkgStream, (long)_pkg.Header.PFS_image_offset, (long)_pkg.Header.PFS_image_size)
                    )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "Body Digest",
                "Hash of the PKG body (entry filesystem)",
                0x160
            )
            {
                ReadBytes = checked((long)_pkg.Header.BodySize),
                Validate = () =>
                    CheckHashes(
                        _pkg.Header.BodyDigest,
                        Utilities.ComputeSHA256Hash(pkgStream, (long)_pkg.Header.BodyOffset, (long)_pkg.Header.BodySize)
                    )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "Digest Table Hash",
                "Hash of the entry digests table",
                0x140
            )
            {
                Validate = () =>
                    CheckHashes(
                        _pkg.Header.DigestTableHash,
                        SHA256.HashData(_pkg.Digests?.FileData
                            ?? throw new InvalidDataException("The PKG digest table has no data."))
                    )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "SC Entries Hash 1",
                "Hash of 5 entries (ENTRY_KEYS, IMAGE_KEY, GENERAL_DIGESTS, METAS, DIGESTS)",
                0x100
            )
            {
                ReadBytes = _pkg.Metas.Metas
                    .Where(meta => meta.ID is ENTRY_ID.EntryKeys or ENTRY_ID.ImageKey
                        or ENTRY_ID.GeneralDigests or ENTRY_ID.Metas or ENTRY_ID.Digests)
                    .Sum(meta => meta.DataSize),

                Validate = () =>
                {
                    MemoryStream ms = new();

                    foreach (Entry entry in new Entry[]
                    {
                        _pkg.EntryKeys ?? throw new InvalidDataException("The package is missing entry keys."),
                        _pkg.ImageKey ?? throw new InvalidDataException("The package is missing its image key."),
                        GetGeneralDigests(),
                        _pkg.Metas,
                        _pkg.Digests ?? throw new InvalidDataException("The package is missing its digest table.")
                    })
                    {
                        new SubStream(pkgStream, entry.Metadata.DataOffset, entry.Metadata.DataSize).CopyTo(ms);
                    }

                    return CheckHashes(_pkg.Header.SCEntries1Hash, Utilities.ComputeSHA256Hash(ms));
                }
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "SC Entries Hash 2",
                "Hash of 4 entries (ENTRY_KEYS, IMAGE_KEY, GENERAL_DIGESTS, METAS)",
                0x120
            )
            {
                ReadBytes = _pkg.Metas.Metas
                    .Where(meta => meta.ID is ENTRY_ID.EntryKeys or ENTRY_ID.ImageKey or ENTRY_ID.GeneralDigests)
                    .Sum(meta => meta.DataSize) + _pkg.Header.SCEntryCount * 0x20L,

                Validate = () =>
                {
                    MemoryStream ms = new();

                    KeysEntry entryKeys = _pkg.EntryKeys
                        ?? throw new InvalidDataException("The package is missing entry keys.");

                    GenericEntry imageKey = _pkg.ImageKey
                        ?? throw new InvalidDataException("The package is missing its image key.");

                    foreach (Entry entry in new Entry[] { entryKeys, imageKey, GetGeneralDigests(), _pkg.Metas })
                    {
                        long size = entry.Metadata.DataSize;

                        if (entry.ID == ENTRY_ID.Metas)
                        {
                            size = _pkg.Header.SCEntryCount * 0x20;
                        }

                        new SubStream(pkgStream, entry.Metadata.DataOffset, size).CopyTo(ms);
                    }

                    return CheckHashes(_pkg.Header.SCEntries2Hash, Utilities.ComputeSHA256Hash(ms));
                }
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Hash,
                "PKG Header Digest",
                "Hash of the first 0xFE0 bytes of the PKG",
                0xFE0
            )
            {
                ReadBytes = 0xFE0,
                Validate = () =>
                    CheckHashes(
                        _pkg.HeaderDigest,
                        Utilities.ComputeSHA256Hash(pkgStream, 0, 0xFE0)
                    )
            }
        );

        validations.Add(
            new Validation(
                VALIDATION_TYPE.Signature,
                "PKG Header Signature",
                $"Signed hash of the first 0x{Constants.HEX_1000:X} bytes of the PKG",
                Constants.HEX_1000
            )
            {
                ReadBytes = Constants.HEX_1000,
                Validate = () =>
                {
                    byte[] headerSHA256 = Utilities.ComputeSHA256Hash(pkgStream, 0, Constants.HEX_1000);
                    byte[] sig = Utilities.GenerateRSA2048EncryptKey(Keys.PKGSignKey, headerSHA256);

                    return sig.SequenceEqual(_pkg.HeaderSignature)
                        ? VALIDATION_RESULT.Ok
                        : VALIDATION_RESULT.NoKey;
                }
            }
        );

        if (_pkg.LicenseDat is RIF.LicenseDat ld)
        {
            validations.Add(
                new Validation(
                    VALIDATION_TYPE.Signature,
                    "Debug RIF Signature",
                    "Signed hash of the debug RIF secret",
                    ld.Metadata.DataOffset + 0x300
                )
                {
                    Validate = () =>
                    {
                        using MemoryStream ms = new();

                        ld.Write(ms);

                        byte[] hash = Utilities.ComputeSHA256Hash(ms, 0, 0x300);

                        return Utilities.RSA2048VerifySHA256(hash, ld.Signature, RSAKeysetDebugRIF.Parameters)
                            ? VALIDATION_RESULT.Ok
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
    /// <returns>Returns a list of validation steps and their success (true) or failure (false).</returns>
    public IEnumerable<Tuple<Validation, VALIDATION_RESULT>> Validate(Stream pkgStream)
    {
        foreach (Validation validation in Validations(pkgStream))
        {
            Func<VALIDATION_RESULT> validate = validation.Validate
                ?? throw new InvalidOperationException($"Validation '{validation.Name}' has no callback.");

            yield return Tuple.Create(validation, validate());
        }
    }

    #endregion Public Methods

}
