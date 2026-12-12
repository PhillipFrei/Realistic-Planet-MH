// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/Utilities/Serialization/BinaryDataExposeUtility.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract _z gzip+Base64 envelope and legacy uncompressed fallback,
// remove Verse.Scribe dependency, bound input/output to prevent decompression bombs,
// report invalid data rather than silently converting it to absent climate.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace RealisticPlanetMH.Rp2Port.Climate;

/// <summary>
/// RP2's original Scribe XML convention: `label_z` stores Base64(GZip(rawBytes));
/// legacy `label` stores Base64(rawBytes). No Scribe calls are made here.
/// </summary>
public static class ClimatePackEnvelope
{
    // One array of one million tiles with 3 vector components * 2 bytes each.
    public const int MaximumDecompressedBytes = ClimatePackCodec.MaximumArrayElements * 6;
    public const int MaximumCompressedBytes = MaximumDecompressedBytes + 1_000_000;

    public static void Write(IDictionary<string, string> store, string label, byte[]? raw)
    {
        ArgumentNullException.ThrowIfNull(store);
        ValidateLabel(label);
        if (raw is null)
        {
            // Mirrors original Scribe_Values.Look(ref string, label+"_z") on null.
            store.Remove(label + "_z");
            store.Remove(label);
            return;
        }
        if (raw.Length > MaximumDecompressedBytes)
            throw new InvalidDataException("Climate pack too large.");
        if (raw.Length == 0)
        {
            // Some .NET gzip implementations emit no member for an empty Write.
            // Emit the standard 20-byte RFC 1952 empty gzip member explicitly.
            store[label + "_z"] = Convert.ToBase64String(new byte[]
            {
                0x1f, 0x8b, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x03,
                0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
            });
            store.Remove(label);
            return;
        }
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionLevel.Optimal, leaveOpen: true))
            gzip.Write(raw);
        if (output.Length > MaximumCompressedBytes)
            throw new InvalidDataException("Compressed climate pack too large.");
        store[label + "_z"] = Convert.ToBase64String(output.ToArray());
        store.Remove(label); // No stale, uncompressed shadow of the current data.
    }

    /// <summary>
    /// Null means an absent optional field. Present but corrupt fields throw, so a
    /// caller cannot interpret damaged RP2 save data as a valid empty climate.
    /// </summary>
    public static byte[]? Read(IReadOnlyDictionary<string, string> store, string label)
    {
        ArgumentNullException.ThrowIfNull(store);
        ValidateLabel(label);
        if (store.TryGetValue(label + "_z", out var encoded) && !string.IsNullOrEmpty(encoded))
        {
            byte[] compressed = DecodeBase64(encoded, MaximumCompressedBytes, label + "_z");
            try
            {
                using var input = new MemoryStream(compressed);
                using var gzip = new GZipStream(input, CompressionMode.Decompress);
                using var output = new MemoryStream();
                byte[] buffer = new byte[8192];
                int n;
                while ((n = gzip.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (output.Length > MaximumDecompressedBytes - n)
                        throw new InvalidDataException($"Climate pack '{label}' exceeds size limit.");
                    output.Write(buffer, 0, n);
                }
                return output.ToArray();
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException)
            {
                throw new InvalidDataException($"Invalid compressed climate pack '{label}'.", ex);
            }
        }
        if (!store.TryGetValue(label, out encoded) || string.IsNullOrEmpty(encoded))
            return null;
        return DecodeBase64(encoded, MaximumDecompressedBytes, label);
    }

    private static byte[] DecodeBase64(string encoded, int maxLength, string label)
    {
        // Base64 length is bounded before decoding; exact check after decoding.
        if (encoded.Length > ((long)maxLength + 2L) / 3L * 4L + 8L)
            throw new InvalidDataException($"Climate pack '{label}' is too large.");
        try
        {
            byte[] bytes = Convert.FromBase64String(encoded);
            if (bytes.Length > maxLength)
                throw new InvalidDataException($"Climate pack '{label}' exceeds size limit.");
            return bytes;
        }
        catch (FormatException ex)
        {
            throw new InvalidDataException($"Invalid Base64 climate pack '{label}'.", ex);
        }
    }

    private static void ValidateLabel(string label)
    {
        if (string.IsNullOrWhiteSpace(label) || label.Length > 120 || label.EndsWith("_z", StringComparison.Ordinal))
            throw new ArgumentException("Invalid RP2 save field label.", nameof(label));
    }
}
