using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.ComponentModel;
/// <summary>
/// Provides a convenience methodology for implementing locked access to resources. 
/// </summary>
/// <remarks>
/// Intended as an infrastructure class.
/// </remarks>
public partial class ReaderWriteLockDisposable : IDisposable
{
    #region Fields
    private bool mDisposed;
    private readonly ReaderWriterLockSlim mRWLock;
    private readonly ReaderWriteLockType mReaderLockType;
    #endregion

    #region Ctors
    /// <summary>
    /// Initializes a new instance of the <see cref="ReaderWriteLockDisposable"/> class.
    /// </summary>
    /// <param name="rwLock">The readers–writer lock</param>
    /// <param name="readerWriteLockType">Lock type</param>
    public ReaderWriteLockDisposable(ReaderWriterLockSlim rwLock, ReaderWriteLockType readerLockType = ReaderWriteLockType.Write)
    {
        mRWLock = rwLock;
        mReaderLockType = readerLockType;
        switch(mReaderLockType)
        {
            case ReaderWriteLockType.Read:
                mRWLock.EnterReadLock();
                break;
            case ReaderWriteLockType.Write:
                mRWLock.EnterWriteLock();
                break;
            case ReaderWriteLockType.UpgradeableRead:
                mRWLock.EnterUpgradeableReadLock();
                break;
                //case ReaderWriteLockType.UpgradeableReadToWrite:
                //    mRWLock.EnterUpgradeableReadLock();
                //    mRWLock.EnterWriteLock();
                //break;
                //default:
                //    throw new ArgumentOutOfRangeException(nameof(readerLockType), readerLockType, null);
        }
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Protected implementation of Dispose pattern.
    /// </summary>
    /// <param name="disposing">Specifies whether to disposing resources</param>
    protected virtual void Dispose(bool disposing)
    {
        if(mDisposed)
            return;

        if(disposing)
        {
            switch(mReaderLockType)
            {
                case ReaderWriteLockType.Read:
                    mRWLock.ExitReadLock();
                    break;
                case ReaderWriteLockType.Write:
                    mRWLock.ExitWriteLock();
                    break;
                case ReaderWriteLockType.UpgradeableRead:
                    mRWLock.ExitUpgradeableReadLock();
                    break;
                    //case ReaderWriteLockType.UpgradeableReadToWrite:
                    //    mRWLock.ExitWriteLock();
                    //    mRWLock.ExitUpgradeableReadLock();
                    //    break;
                    //default:
                    //    throw new ArgumentOutOfRangeException(nameof(mReaderLockType), mReaderLockType, null);
            }
        }

        mDisposed = true;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Public implementation of Dispose pattern callable by consumers.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    #endregion
}
