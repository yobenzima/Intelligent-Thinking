using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Hash helper class
/// </summary>
public partial class HashHelper
{
    /// <summary>
    /// Create a data hash
    /// </summary>
    /// <param name="data">The data for calculating the hash</param>
    /// <param name="hashAlgorithm">Hash algorithm</param>
    /// <param name="trimByteCount">The number of bytes, which will be used in the hash algorithm; leave 0 to use all array</param>
    /// <returns>Data hash</returns>
    public static string CreateHash(byte[] data, string hashAlgorithm, int trimByteCount = 0)
    {
        ArgumentException.ThrowIfNullOrEmpty(hashAlgorithm);

        HashAlgorithm tHashAlgorithm = CryptoConfig.CreateFromName(hashAlgorithm) as HashAlgorithm ?? throw new ArgumentException("Unrecognized hash name");

        if(trimByteCount > 0 && data.Length > trimByteCount)
        {
            byte[] tNewData = new byte[trimByteCount];
            Array.Copy(data, tNewData, trimByteCount);
            return BitConverter.ToString(tHashAlgorithm.ComputeHash(tNewData)).Replace("-", String.Empty);
        }

        return BitConverter.ToString(tHashAlgorithm.ComputeHash(data)).Replace("-", String.Empty);
    }

    #region Hashing

    /// <summary>
    /// Compute Murmur 32bit Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeMurmur32HashBase64(string data)
    {
        return Convert.ToBase64String(ComputeMurmur32Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute Murmur 32bit Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeMurmur32HashHex(string data)
    {
        return Convert.ToHexString(ComputeMurmur32Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute Murmur 32bit Hash
    /// </summary>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeMurmur32Hash(byte[] data)
    {
        byte[] tDataBuffer = data;
        Murmur.Murmur32 tHashProvider = Murmur.MurmurHash.Create32();
        byte[] tHashBuffer = tHashProvider.ComputeHash(tDataBuffer);
        tHashProvider.Clear();
        return tHashBuffer;
    }

    /// <summary>
    /// Compute Murmur 32bit Hash
    /// </summary>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeMurmur32Hash(Stream stream)
    {
        Murmur.Murmur32 tHashProvider = Murmur.MurmurHash.Create32();
        byte[] tHashBuffer = tHashProvider.ComputeHash(stream);
        tHashProvider.Clear();
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA256 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeSHA256HashBase64(string data)
    {
        return Convert.ToBase64String(ComputeSHA256Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA256 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeSHA256HashHex(string data)
    {
        return Convert.ToHexString(ComputeSHA256Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA256 Hash
    /// </summary>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA256Hash(byte[] data)
    {
        byte[] tDataBuffer = data;
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA256.Create())
            tHashBuffer = tHashProvider.ComputeHash(tDataBuffer);
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA256 Hash
    /// </summary>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA256Hash(Stream stream)
    {
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA256.Create())
            tHashBuffer = tHashProvider.ComputeHash(stream);
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA384 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeSHA384HashBase64(string data)
    {
        return Convert.ToBase64String(ComputeSHA384Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA384 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeSHA384HashHex(string data)
    {
        return Convert.ToHexString(ComputeSHA384Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA384 Hash
    /// </summary>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA384Hash(byte[] data)
    {
        byte[] tDataBuffer = data;
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA384.Create())
            tHashBuffer = tHashProvider.ComputeHash(tDataBuffer);
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA384 Hash
    /// </summary>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA384Hash(Stream stream)
    {
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA384.Create())
            tHashBuffer = tHashProvider.ComputeHash(stream);
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA512 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeSHA512HashBase64(string data)
    {
        return Convert.ToBase64String(ComputeSHA512Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA512 Hash
    /// </summary>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeSHA512HashHex(string data)
    {
        return Convert.ToHexString(ComputeSHA512Hash(Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute SHA512 Hash
    /// </summary>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA512Hash(byte[] data)
    {
        byte[] tDataBuffer = data;
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA512.Create())
            tHashBuffer = tHashProvider.ComputeHash(tDataBuffer);
        return tHashBuffer;
    }

    /// <summary>
    /// Compute SHA512 Hash
    /// </summary>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeSHA512Hash(Stream stream)
    {
        byte[] tHashBuffer;
        using(HashAlgorithm tHashProvider = SHA512.Create())
            tHashBuffer = tHashProvider.ComputeHash(stream);
        return tHashBuffer;
    }

    /// <summary>
    /// Using Tuple.CombineHashCodes
    /// </summary>
    public static int CombineHashCodes(int h1, int h2)
    {
        return (h1 << 5) + h1 ^ h2;
    }

    #endregion

    #region Keyed Hashing

    /// <summary>
    /// Compute Key based SHA256 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Base64 Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeKeySHA256HashBase64(string hashKey, string data)
    {
        return ComputeKeyHashBase64<HMACSHA256>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA256 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Hex Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeKeySHA256HashHex(string hashKey, string data)
    {
        return ComputeKeyHashHex<HMACSHA256>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA256 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA256Hash(byte[] hashKey, byte[] data)
    {
        return ComputeKeyHash<HMACSHA256>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA256 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA256Hash(byte[] hashKey, Stream stream)
    {
        return ComputeKeyHash<HMACSHA256>(hashKey, stream);
    }

    /// <summary>
    /// Compute Key based SHA384 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Base64 Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeKeySHA384HashBase64(string hashKey, string data)
    {
        return ComputeKeyHashBase64<HMACSHA384>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA384 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Hex Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeKeySHA384HashHex(string hashKey, string data)
    {
        return ComputeKeyHashHex<HMACSHA384>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA384 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA384Hash(byte[] hashKey, byte[] data)
    {
        return ComputeKeyHash<HMACSHA384>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA384 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA384Hash(byte[] hashKey, Stream stream)
    {
        return ComputeKeyHash<HMACSHA384>(hashKey, stream);
    }

    /// <summary>
    /// Compute Key based SHA512 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Base64 Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeKeySHA512HashBase64(string hashKey, string data)
    {
        return ComputeKeyHashBase64<HMACSHA512>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA512 Hash
    /// </summary>
    /// <param name="hashKey">Key Data String (Hex Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeKeySHA512HashHex(string hashKey, string data)
    {
        return ComputeKeyHashHex<HMACSHA512>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA512 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA512Hash(byte[] hashKey, byte[] data)
    {
        return ComputeKeyHash<HMACSHA512>(hashKey, data);
    }

    /// <summary>
    /// Compute Key based SHA512 Hash
    /// </summary>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeySHA512Hash(byte[] hashKey, Stream stream)
    {
        return ComputeKeyHash<HMACSHA512>(hashKey, stream);
    }

    /// <summary>
    /// Compute Key based Hash
    /// </summary>
    /// <typeparam name="T">HMAC Implementation</typeparam>
    /// <param name="hashKey">Key Data String (Base64 Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Base64 Encoded)</returns>
    public static string ComputeKeyHashBase64<T>(string hashKey, string data) where T : HMAC, new()
    {
        return Convert.ToBase64String(ComputeKeyHash<T>(Convert.FromBase64String(hashKey), Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute Key based Hash in Hex
    /// </summary>
    /// <typeparam name="T">HMAC Implementation</typeparam>
    /// <param name="hashKey">Key Data String (Hex Encoded)</param>
    /// <param name="data">Source Data String</param>
    /// <returns>Hash String (Hex Encoded)</returns>
    public static string ComputeKeyHashHex<T>(string hashKey, string data) where T : HMAC, new()
    {
        return Convert.ToHexString(ComputeKeyHash<T>(Convert.FromHexString(hashKey), Encoding.UTF8.GetBytes(data)));
    }

    /// <summary>
    /// Compute Key based Hash
    /// </summary>
    /// <typeparam name="T">HMAC Implementation</typeparam>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="data">Source Data Bytes</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeyHash<T>(byte[] hashKey, byte[] data) where T : HMAC, new()
    {
        var tKeyedHashProvider = new T { Key = hashKey };
        byte[] tDataBuffer = data;
        byte[] tHashBuffer = tKeyedHashProvider.ComputeHash(tDataBuffer);
        tKeyedHashProvider.Clear();
        return tHashBuffer;
    }

    /// <summary>
    /// Compute Key based Hash
    /// </summary>
    /// <typeparam name="T">HMAC Implementation</typeparam>
    /// <param name="hashKey">Key Data Bytes</param>
    /// <param name="stream">Source Data Stream</param>
    /// <returns>Hash Bytes</returns>
    public static byte[] ComputeKeyHash<T>(byte[] hashKey, Stream stream) where T : HMAC, new()
    {
        var tKeyedHashProvider = new T { Key = hashKey };
        byte[] tHashBuffer = tKeyedHashProvider.ComputeHash(stream);
        tKeyedHashProvider.Clear();
        return tHashBuffer;
    }

    public static Rfc2898DeriveBytes CreateRfc2898DeriveBytes(byte[] passwordBytes, byte[] saltBytes, int iterationCount, HashAlgorithmName hashAlgorithm)
    {
        return new Rfc2898DeriveBytes(passwordBytes, saltBytes, iterationCount, hashAlgorithm);
    }

    /// <summary>
    /// Password-Based Key Derivation Function 2 (PBKDF2)
    /// </summary>
    /// <param name="hashLength"></param>
    /// <param name="passwordBytes"></param>
    /// <param name="saltBytes"></param>
    /// <param name="hashAlgorithm"></param>
    /// <param name="iterationCount"></param>
    /// <returns></returns>
    public static byte[] PBKDF2(int hashLength, byte[] passwordBytes, byte[] saltBytes, HashAlgorithmName hashAlgorithm, int iterationCount)
    {
        using(Rfc2898DeriveBytes tDeriveBytes = CreateRfc2898DeriveBytes(passwordBytes, saltBytes, iterationCount, hashAlgorithm))
            return tDeriveBytes.GetBytes(hashLength);
    }
    #endregion
}
