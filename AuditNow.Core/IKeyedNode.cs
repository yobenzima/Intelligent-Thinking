using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;

/// <summary>
/// Implement this interface for entities that use <see cref="TreeNode{T}"/> as a base class."/>
/// </summary>
public partial interface IKeyedNode
{
    /// <summary>
    /// Gets the unique key of the node item. If an object of type <see cref="IKeyedNode"/>
    /// is passed to a TreeNode, the return value of this method is used as the node key.
    /// </summary>
    object? GetNodeKey();
}
