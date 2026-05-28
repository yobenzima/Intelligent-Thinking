using AuditNow.Core;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services;

/// <summary>
/// Backwards-compatible composite interface. Prefer the smaller, specific interfaces:
/// <see cref="IEntityReadService{T}"/>, <see cref="IEntityWriteService{T}"/>, <see cref="IEntityTreeService{T}"/>.
/// </summary>
public partial interface IEntityService<T> : IEntityReadService<T>, IEntityWriteService<T>
{
}
