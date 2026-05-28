using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.ComponentModel;
/// <summary>
/// Reader/Write locker type
/// </summary>
public enum ReaderWriteLockType
{
    /// <summary>
    /// Read lock
    /// </summary>
    Read,
    /// <summary>
    /// Write lock
    /// </summary>
    Write,
    /// <summary>
    /// Upgradeable read lock
    /// </summary>
    UpgradeableRead,
    ///// <summary>
    ///// Upgradeable read to write lock
    ///// </summary>
    //UpgradeableReadToWrite
}
