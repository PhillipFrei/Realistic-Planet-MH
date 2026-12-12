// Adapted from Kothliim's Realistic Planets 2 (2026), CC BY-NC-SA 4.0.
// Original: Source/WorldGen/Climate/ClimatePack.cs
// Commit: 4c070862e59fb4fef1393c183a2d808ea08f1def
// Changes: extract exact data quantizers, drop Verse/Unity/Scribe calls;
// use explicit little-endian wire bytes instead of platform-endian BlockCopy;
// reject non-finite or malformed data rather than silently destroying world saves.
using System;
using System.Buffers.Binary;
using System.IO;
using System.Numerics;

namespace RealisticPlanetMH.Rp2Port.Climate;

/// <summary>
/// Binary parts of RP2's original v2 ClimatePack storage. The original XML label
/// names and gzip/Base64 envelope are handled by ClimateGameplayPack.
/// This is NOT a WorldComponent or a savegame migration implementation.
/// </summary>
public static class ClimatePackCodec
{
    // Bounded allocation: size-8 MH worlds are 65,612 tiles, but RP2 supports larger.
    // Upper limit is an explicit defensive runtime cap, not an RP2 original constant.
    public const int MaximumArrayElements = 1_000_000;

    public static byte[] EncodeHundredths(float[] values) => EncodeSigned(values, 100f);
    public static float[] DecodeHundredths(byte[] bytes) => DecodeSigned(bytes, 100f);
    public static byte[] EncodeThousandths(float[] values) => EncodeUnsigned(values, 1000f);
    public static float[] DecodeThousandths(byte[] bytes) => DecodeUnsigned(bytes, 1000f);
    public static byte[] EncodeMillimeters(float[] values) => EncodeUnsigned(values, 1f);
    public static float[] DecodeMillimeters(byte[] bytes) => DecodeUnsigned(bytes, 1f);

    public static byte[] EncodeUnitByte(float[] values)
    {
        ValidateValues(values);
        byte[] bytes = new byte[values.Length];
        for (int i = 0; i < values.Length; i++)
            bytes[i] = (byte)Math.Clamp(RoundToInt(values[i] * 255f), 0, byte.MaxValue);
        return bytes;
    }

    public static float[] DecodeUnitByte(byte[] bytes)
    {
        ValidateLength(bytes, 1);
        var values = new float[bytes.Length];
        for (int i = 0; i < values.Length; i++)
            values[i] = bytes[i] / 255f;
        return values;
    }

    public static byte[] EncodeFlow(float[] values)
    {
        ValidateValues(values);
        byte[] bytes = new byte[checked(values.Length * 2)];
        for (int i = 0; i < values.Length; i++)
        {
            // RP2: round(log2(1+max(flow,0))*2048), clamp to UInt16.
            double encoded = Math.Log(1.0 + Math.Max(0.0, values[i]), 2.0) * 2048.0;
            ushort packed = (ushort)Math.Clamp(Math.Round(encoded, MidpointRounding.ToEven), 0d, ushort.MaxValue);
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(i * 2, 2), packed);
        }
        return bytes;
    }

    public static float[] DecodeFlow(byte[] bytes)
    {
        ValidateLength(bytes, 2);
        var values = new float[bytes.Length / 2];
        for (int i = 0; i < values.Length; i++)
        {
            ushort raw = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(i * 2, 2));
            values[i] = (float)(Math.Pow(2.0, raw / 2048.0) - 1.0);
        }
        return values;
    }

    public static byte[] EncodeVector3Hundredths(Vector3[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateCount(values.Length);
        byte[] bytes = new byte[checked(values.Length * 6)];
        for (int i = 0; i < values.Length; i++)
        {
            int o = i * 6;
            BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(o, 2), PackHundredths(values[i].X));
            BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(o + 2, 2), PackHundredths(values[i].Y));
            BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(o + 4, 2), PackHundredths(values[i].Z));
        }
        return bytes;
    }

    public static Vector3[] DecodeVector3Hundredths(byte[] bytes)
    {
        ValidateLength(bytes, 6);
        var vectors = new Vector3[bytes.Length / 6];
        for (int i = 0; i < vectors.Length; i++)
        {
            int o = i * 6;
            vectors[i] = new Vector3(
                BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(o, 2)) / 100f,
                BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(o + 2, 2)) / 100f,
                BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(o + 4, 2)) / 100f);
        }
        return vectors;
    }

    /// <summary>Exact pre-rounded elevations use RP2's 4-byte per float binary layout.</summary>
    public static byte[] EncodeExactFloat32(float[] values)
    {
        ValidateValues(values);
        byte[] bytes = new byte[checked(values.Length * 4)];
        for (int i = 0; i < values.Length; i++)
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i * 4, 4), BitConverter.SingleToInt32Bits(values[i]));
        return bytes;
    }

    public static float[] DecodeExactFloat32(byte[] bytes)
    {
        ValidateLength(bytes, 4);
        var values = new float[bytes.Length / 4];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(i * 4, 4)));
            if (!float.IsFinite(values[i]))
                throw new InvalidDataException($"Exact-elevation contains nonfinite float at {i}.");
        }
        return values;
    }

    private static byte[] EncodeSigned(float[] values, float scale)
    {
        ValidateValues(values);
        var bytes = new byte[checked(values.Length * 2)];
        for (int i = 0; i < values.Length; i++)
        {
            int rounded = RoundToInt(values[i] * scale);
            short packed = (short)Math.Clamp(rounded, short.MinValue, short.MaxValue);
            BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(i * 2, 2), packed);
        }
        return bytes;
    }

    private static float[] DecodeSigned(byte[] bytes, float scale)
    {
        ValidateLength(bytes, 2);
        var values = new float[bytes.Length / 2];
        for (int i = 0; i < values.Length; i++)
            values[i] = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(i * 2, 2)) / scale;
        return values;
    }

    private static byte[] EncodeUnsigned(float[] values, float scale)
    {
        ValidateValues(values);
        var bytes = new byte[checked(values.Length * 2)];
        for (int i = 0; i < values.Length; i++)
        {
            int rounded = RoundToInt(values[i] * scale);
            ushort packed = (ushort)Math.Clamp(rounded, 0, ushort.MaxValue);
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(i * 2, 2), packed);
        }
        return bytes;
    }

    private static float[] DecodeUnsigned(byte[] bytes, float scale)
    {
        ValidateLength(bytes, 2);
        var values = new float[bytes.Length / 2];
        for (int i = 0; i < values.Length; i++)
            values[i] = BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(i * 2, 2)) / scale;
        return values;
    }

    private static short PackHundredths(float value)
    {
        if (!float.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value), "Nonfinite wind component.");
        return (short)Math.Clamp(RoundToInt(value * 100f), short.MinValue, short.MaxValue);
    }

    private static int RoundToInt(float value)
    {
        if (float.IsNaN(value)) throw new ArgumentOutOfRangeException(nameof(value));
        // Mathf.RoundToInt uses ties-to-even. Clamp before conversion to avoid
        // undefined overflow from very large finite input values.
        if (value >= int.MaxValue) return int.MaxValue;
        if (value <= int.MinValue) return int.MinValue;
        return (int)MathF.Round(value, MidpointRounding.ToEven);
    }

    private static void ValidateValues(float[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateCount(values.Length);
        for (int i = 0; i < values.Length; i++)
            if (!float.IsFinite(values[i]))
                throw new ArgumentOutOfRangeException(nameof(values), $"Nonfinite climate value at index {i}.");
    }

    private static void ValidateCount(int count)
    {
        if (count < 0 || count > MaximumArrayElements)
            throw new InvalidDataException($"Climate array has invalid count: {count}.");
    }

    private static void ValidateLength(byte[] bytes, int bytesPerElement)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length % bytesPerElement != 0)
            throw new InvalidDataException($"Climate pack length {bytes.Length} is not a multiple of {bytesPerElement}.");
        ValidateCount(bytes.Length / bytesPerElement);
    }
}
