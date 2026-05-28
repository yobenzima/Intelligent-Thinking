using AuditNow.Core.GuardClauses;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Represents the class implementation of the secure cryptographic random number generator <see cref="RandomNumberGenerator"/>.
/// </summary>
public partial class SecureRandomNumberGenerator : RandomNumberGenerator
{
	#region Fields
	protected bool mDisposed;
	protected RandomNumberGenerator mRng;
    #endregion

    #region Ctor
    /// <summary>
    /// Initializes an instance of the SecureRandomNumberGenerator
    /// </summary>
    public SecureRandomNumberGenerator()
    {
        mRng = Create();
    }
    #endregion

    #region Methods
    /// <summary>
    /// Generate the next number using the Maximum value of integer
    /// </summary>
    /// <returns>A random cryptographically strong integer </returns>
    public int Next()
    {
        var tData = new byte[sizeof(int)];
        mRng.GetBytes(tData);
        return BitConverter.ToInt32(tData, 0) & (int.MaxValue - 1);
    }
    /// <summary>
    /// Generate the next number using the given maxValue.
    /// </summary>
    /// <param name="maxValue"></param>
    /// <returns>A random cryptographically strong number </returns>
    public int Next(int maxValue)
    {
        return Next(0, maxValue);
    }
    /// <summary>
    /// Generate the next number using the given minValue and maxValue.
    /// </summary>
    /// <param name="minValue">The smallest value</param>
    /// <param name="maxValue">the maximum value</param>
    /// <returns></returns>
    public int Next(int minValue, int maxValue)
    {
        // Minimum value must not exceed the maximum value
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minValue, maxValue);        
        return (int)Math.Floor(minValue + ((double)maxValue - minValue) * NextDouble());
    }
    /// <summary>
    /// Generate the next number using the Maximum value of unsigned integer.
    /// </summary>
    /// <returns>A random cryptographically strong double </returns>
    public double NextDouble()
    {
        var tData = new byte[sizeof(uint)];
        mRng.GetBytes(tData);
        var tRandUint = BitConverter.ToUInt32(tData, 0);
        return tRandUint / (uint.MaxValue + 1.0);
    }
    /// <summary>
    /// Get bytes from the byte array.
    /// </summary>
    /// <param name="data"></param>
    public override void GetBytes(byte[] data)
    {
        mRng.GetBytes(data);
    }
    /// <summary>
    /// Get non-zero bytes.
    /// </summary>
    /// <param name="data"></param>
    override public void GetNonZeroBytes(byte[] data)
    {
        mRng.GetNonZeroBytes(data);
    }
    #endregion

    #region Cleanup
    /// <summary>
    /// Dispose secure random.
    /// </summary>
    public new void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Protected implementation of the Dispose pattern.
    /// </summary>
    /// <param name="disposing"></param>
    protected override void Dispose(bool disposing)
    {
        if(mDisposed)
            return;

        if(disposing )
            mRng?.Dispose();

        mDisposed = true;
    }
    #endregion
}
