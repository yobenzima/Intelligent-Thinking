using AuditNow.Core.Extensions;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Threading;

using Microsoft.CodeAnalysis;

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;

/// <summary>
/// TreeNodeBase class
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class TreeNodeBase<T> where T : TreeNodeBase<T>
{
    /// <summary>
    /// Gets the parent node
    /// </summary>
    private T? mParent;
    /// <summary>
    /// Gets or lists the children nodes
    /// </summary>
    private List<T> mChildren = new List<T>();
    /// <summary>
    /// Gets the depth of the node
    /// </summary>
    private int? mDepth = null;
    /// <summary>
    /// Gets the index of the node
    /// </summary>
    private int mIndex = -1;
    /// <summary>
    /// Gets the id of the node
    /// </summary>
    protected object? mId;
    /// <summary>
    /// The map of the node
    /// </summary>
    private Dictionary<object, TreeNodeBase<T>>? mNodeMap;

    protected IDictionary<string, object?>? mMetadata;
    private readonly static AppState<Dictionary<string, object?>> mAppState = new("TreeNodeBase.ContextMetadata");

    public TreeNodeBase()
    {
    }

    #region Id

    private void PropagateNodeId(object? value /* Id */, IDictionary<object, TreeNodeBase<T>> nodeMap)
    {
        if(value is not null)
        {
            var tNodeIds = value as IEnumerable<object> ?? new object[] { value };
            foreach(var tNodeId in tNodeIds)
            {
                if(!nodeMap.ContainsKey(tNodeId))
                    nodeMap[tNodeId] = this;
            }
        }
    }

    private static void RemoveNodeId(object? value /* Id */, IDictionary<object, TreeNodeBase<T>> idNodeMap)
    {
        if(value != null)
        {
            // We support multi-keys for single nodes
            var ids = value as IEnumerable<object> ?? new object[] { value };
            foreach(var id in ids)
            {
                if(idNodeMap.ContainsKey(id))
                {
                    idNodeMap.Remove(id);
                }
            }
        }
    }

    /// <summary>
    /// Responsible for propagating node ids when detaching/attaching nodes
    /// </summary>
    private void FixIdNodeMap(T? prevParent, T? newParent)
    {
        ICollection<TreeNodeBase<T>>? keyedNodes = null;

        if(prevParent != null)
        {
            // A node is moved. We need to detach first.
            keyedNodes = new List<TreeNodeBase<T>>();

            // Detach ids from prev map
            var prevMap = prevParent.GetIdNodeMap();

            Traverse(x =>
            {
                // Collect all child node's ids
                if(x.mId != null)
                {
                    keyedNodes.Add(x);
                    // Remove from map
                    TreeNodeBase<T>.RemoveNodeId(x.mId, prevMap);
                }
            }, true);
        }

        if(keyedNodes == null && mNodeMap != null)
        {
            // An orphan/root node is attached
            keyedNodes = mNodeMap.Values;
        }

        if(newParent != null)
        {
            // Get new *root map
            var map = newParent.GetIdNodeMap();

            // Merge *this map with *root map
            if(keyedNodes != null)
            {
                foreach(var node in keyedNodes)
                {
                    node.PropagateNodeId(node.mId, map);
                }

                // Get rid of *this map after memorizing keyed nodes
                if(mNodeMap != null)
                {
                    mNodeMap.Clear();
                    mNodeMap = null;
                }
            }

            if(prevParent == null && mId != null)
            {
                // When *this was a root, but is keyed, then *this id
                // was most likely missing in the prev id-node-map.
                PropagateNodeId(mId, map);
            }
        }
    }

    public object? Id
    {
        get
        {
            return mId;
        }
        set
        {
            var prevId = mId;
            mId = value;

            if(mParent != null)
            {
                var map = GetIdNodeMap();

                // Remove old id(s) from map
                TreeNodeBase<T>.RemoveNodeId(prevId, map);

                // Push id
                PropagateNodeId(value, map);
            }
        }
    }

    public T? SelectNodeById(object? id)
    {
        if(id == null || IsLeaf)
        {
            return null;
        }

        var map = GetIdNodeMap();
        var node = (T?)map?.Get(id);

        if(node != null && !IsAncestorOfOrSelf(node))
        {
            // Found node is NOT a child of this node
            return null;
        }

        return node;
    }

    private Dictionary<object, TreeNodeBase<T>> GetIdNodeMap()
    {
        var map = Root.mNodeMap ??= new Dictionary<object, TreeNodeBase<T>>();
        return map;
    }

    #endregion

    #region Metadata

    public IDictionary<string, object?> Metadata
    {
        get => mMetadata ??= new Dictionary<string, object?>();
        set => mMetadata = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetMetadata(string key, object? value)
    {
        Guard.Against.Empty(key, nameof(key));

        Metadata[key] = value;
    }

    public void SetContextMetadata(string key, object value)
    {
        Guard.Against.Empty(key, nameof(key));

        var state = mAppState.Get();
        if(state == null)
        {
            state = new Dictionary<string, object?>();
            mAppState.Push(state);
        }

        state[GetContextKey(this, key)] = value;
    }

    public TMetadata? GetMetadata<TMetadata>(string key, bool recursive = true)
    {
        Guard.Against.NullOrEmpty(key);

        object? metadata;

        if(!recursive)
        {
            return TryGetMetadataForNode(this, key, out metadata) ? (TMetadata)metadata! : default;
        }

        // recursively search for the metadata value in current node and ancestors
        var current = this;
        while(!TryGetMetadataForNode(current, key, out metadata))
        {
            current = current.Parent;
            if(current == null)
                break;
        }

        if(metadata != null)
        {
            return (TMetadata)metadata;
        }

        return default;
    }

    private static bool TryGetMetadataForNode(TreeNodeBase<T> node, string key, [MaybeNullWhen(false)] out object? metadata)
    {
        metadata = null;

        var state = mAppState.Get();

        if(state != null)
        {
            var contextKey = GetContextKey(node, key);
            if(state.TryGetValue(contextKey, out metadata))
            {
                return true;
            }
        }

        if(node.mMetadata != null && node.mMetadata.TryGetValue(key, out metadata))
        {
            return true;
        }

        return false;
    }

    private static string GetContextKey(TreeNodeBase<T> node, string key)
    {
        return node.GetHashCode().ToString() + key;
    }

    #endregion

    private List<T> ChildrenInternal
    {
        get
        {
            mChildren ??= new List<T>();
            return mChildren;
        }
    }

    private void AddChild(T node, bool clone, bool append = true)
    {
        var childNode = node;
        if(clone)
        {
            childNode = node.Clone(true);
        }
        childNode.AttachTo((T)this, append ? null : 0);
    }

    private void AttachTo(T newParent, int? index)
    {
        Guard.Against.Null(newParent);

        var prevParent = mParent;

        // Detach from parent
        mParent?.Remove((T)this);

        if(index == null)
        {
            newParent.ChildrenInternal.Add((T)this);
            mIndex = newParent.ChildrenInternal.Count - 1;
        }
        else
        {
            newParent.ChildrenInternal.Insert(index.Value, (T)this);
            mIndex = index.Value;
            FixIndexes(newParent.mChildren, mIndex + 1, 1);
        }

        mParent = newParent;

        FixIdNodeMap(prevParent, newParent);
    }

    [IgnoreDataMember]
    public T? Parent
    {
        get => mParent;
    }

    public T? this[int i]
    {
        get => mChildren?[i];
    }

    public IReadOnlyList<T> Children
    {
        get => ChildrenInternal;
    }

    [IgnoreDataMember]
    public IEnumerable<T> LeafNodes
    {
        get => mChildren?.Where(x => x.IsLeaf) ?? Enumerable.Empty<T>();
    }

    [IgnoreDataMember]
    public IEnumerable<T> NonLeafNodes
    {
        get => mChildren?.Where(x => !x.IsLeaf) ?? Enumerable.Empty<T>();
    }


    [IgnoreDataMember]
    public T? FirstChild
    {
        get => mChildren?.FirstOrDefault();
    }

    [IgnoreDataMember]
    public T? LastChild
    {
        get => mChildren?.LastOrDefault();
    }

    [IgnoreDataMember]
    public bool IsLeaf
    {
        get => mChildren == null || mChildren.Count == 0;
    }

    [IgnoreDataMember]
    public bool HasChildren
    {
        get => mChildren == null || mChildren.Count > 0;
    }

    [IgnoreDataMember]
    public bool IsRoot
    {
        get => mParent == null;
    }

    [IgnoreDataMember]
    public int Index
    {
        get => mIndex;
    }

    /// <summary>
    /// Root starts with 0
    /// </summary>
    [IgnoreDataMember]
    public int Depth
    {
        get
        {
            if(!mDepth.HasValue)
            {
                var node = this;
                int depth = 0;
                while(node != null && !node.IsRoot)
                {
                    depth++;
                    node = node.Parent;
                }
                mDepth = depth;
            }

            return mDepth.Value;
        }
    }

    [IgnoreDataMember]
    public T Root
    {
        get
        {
            var root = this;
            while(root.mParent != null)
            {
                root = root.mParent;
            }
            return (T)root;
        }
    }

    [IgnoreDataMember]
    public T? First
    {
        get => mParent?.mChildren?.FirstOrDefault();
    }

    [IgnoreDataMember]
    public T? Last
    {
        get => mParent?.mChildren?.LastOrDefault();
    }

    [IgnoreDataMember]
    public T? Next
    {
        get => mParent?.mChildren?.ElementAtOrDefault(mIndex + 1);
    }

    [IgnoreDataMember]
    public T? Previous
    {
        get => mParent?.mChildren?.ElementAtOrDefault(mIndex - 1);
    }

    public bool IsDescendantOf(T node)
    {
        Guard.Against.Null(node);

        var parent = mParent;
        while(parent != null)
        {
            if(parent == node)
            {
                return true;
            }
            parent = parent.mParent;
        }

        return false;
    }

    public bool IsDescendantOfOrSelf(T node)
    {
        Guard.Against.Null(node);

        if(node == (T)this)
        {
            return true;
        }

        return IsDescendantOf(node);
    }

    public bool IsAncestorOf(T node)
    {
        Guard.Against.Null(node);

        return node.IsDescendantOf((T)this);
    }

    public bool IsAncestorOfOrSelf(T node)
    {
        Guard.Against.Null(node);

        if(node == (T)this)
            return true;

        return node.IsDescendantOf((T)this);
    }

    [IgnoreDataMember]
    public IEnumerable<T> Trail
    {
        get
        {
            var trail = mDepth.HasValue ? new List<T>(mDepth.Value + 1) : new List<T>();

            var node = (T)this;
            do
            {
                trail.Insert(0, node);
                node = node.mParent;
            } while(node != null);

            return trail;
        }
    }

    /// <summary>
    /// Gets the first element that matches the predicate by testing the node itself 
    /// and traversing up through its ancestors in the tree.
    /// </summary>
    /// <param name="predicate">predicate</param>
    /// <returns>The closest node</returns>
    public T? Closest(Func<T, bool> predicate)
    {
        Guard.Against.Null(predicate);

        var test = predicate;

        if(test((T)this))
        {
            return (T)this;
        }

        var parent = mParent;

        while(parent != null)
        {
            if(test(parent))
            {
                return parent;
            }
            parent = parent.mParent;
        }

        return null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T Append(T value)
    {
        Guard.Against.Null(value);

        AddChild(value, false, true);
        return value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendRange(IEnumerable<T> values)
    {
        Guard.Against.Null(values);

        foreach(var value in values)
        {
            Append(value);
        }
    }

    public void AppendChildrenOf(T? node)
    {
        if(node?.mChildren != null)
        {
            node.mChildren.Each(x => AddChild(x, true, true));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T Prepend(T value)
    {
        Guard.Against.Null(value);

        AddChild(value, false, false);
        return value;
    }

    public void InsertAfter(int index)
    {
        var refNode = mChildren?.ElementAtOrDefault(index);
        if(refNode != null)
        {
            InsertAfter(refNode);
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InsertAfter(T refNode)
    {
        Insert(refNode, true);
    }

    public void InsertBefore(int index)
    {
        var refNode = mChildren?.ElementAtOrDefault(index);
        if(refNode != null)
        {
            InsertBefore(refNode);
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InsertBefore(T refNode)
    {
        Insert(refNode, false);
    }

    private void Insert(T refNode, bool after)
    {
        Guard.Against.Null(refNode);

        var refParent = refNode.mParent;
        if(refParent == null)
        {
            throw new ArgumentException("The reference node cannot be a root node and must be attached to the tree.", nameof(refNode));
        }

        AttachTo(refParent, refNode.mIndex + (after ? 1 : 0));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T? SelectNode(Func<T, bool> predicate, bool includeSelf = false)
    {
        Guard.Against.Null(predicate);

        return FlattenNodes(predicate, includeSelf).FirstOrDefault();
    }

    /// <summary>
    /// Selects all nodes (recursively) witch match the given <c>predicate</c>
    /// </summary>
    /// <param name="predicate">The predicate to match against</param>
    /// <returns>A readonly collection of node matches</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<T> SelectNodes(Func<T, bool> predicate, bool includeSelf = false)
    {
        Guard.Against.Null(predicate);

        return FlattenNodes(predicate, includeSelf);
    }

    private static void FixIndexes(IList<T> list, int startIndex, int summand = 1)
    {
        if(startIndex < 0 || startIndex >= list.Count)
            return;

        for(var i = startIndex; i < list.Count; i++)
        {
            list[i].mIndex += summand;
        }
    }

    public void Remove(T node)
    {
        Guard.Against.Null(node);

        if(!node.IsRoot)
        {
            var list = node.mParent?.mChildren;
            if(list != null && list.Remove(node))
            {
                node.FixIdNodeMap(node.mParent, null);

                FixIndexes(list, node.mIndex, -1);

                node.mIndex = -1;
                node.mParent = null;
                node.Traverse(x => x.mDepth = null, true);
            }
        }
    }

    public void Clear()
    {
        Traverse(x => x.mDepth = null, false);
        mChildren?.Clear();

        FixIdNodeMap(mParent, null);
    }

    public void Traverse(Action<T> action, bool includeSelf = false)
    {
        Guard.Against.Null(action);

        if(includeSelf)
        {
            action((T)this);
        }

        if(mChildren != null)
        {
            foreach(var child in mChildren)
            {
                child.Traverse(action, true);
            }
        }
    }

    public async Task TraverseAwait(Func<T, Task> action, bool includeSelf = false)
    {
        Guard.Against.Null(action);

        if(includeSelf)
        {
            await action((T)this);
        }

        if(mChildren != null)
        {
            foreach(var child in mChildren)
            {
                await child.TraverseAwait(action, true);
            }
        }
    }

    public void TraverseParents(Action<T> action, bool includeSelf = false)
    {
        Guard.Against.Null(action);

        if(includeSelf)
        {
            action((T)this);
        }

        var parent = mParent;

        while(parent != null)
        {
            action(parent);
            parent = parent.mParent;
        }
    }

    public async Task TraverseParentsAwait(Func<T, Task> action, bool includeSelf = false)
    {
        Guard.Against.Null(action);

        if(includeSelf)
        {
            await action((T)this);
        }

        var parent = mParent;

        while(parent != null)
        {
            await action(parent);
            parent = parent.mParent;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<T> FlattenNodes(bool includeSelf = true)
    {
        return FlattenNodes(null, includeSelf);
    }

    protected IEnumerable<T> FlattenNodes(Func<T, bool>? predicate, bool includeSelf = true)
    {
        var list = includeSelf ? new[] { (T)this } : Enumerable.Empty<T>();

        if(mChildren == null)
        {
            return list;
        }

        var result = list.Union(mChildren.SelectMany(x => x.FlattenNodes()));
        if(predicate != null)
        {
            result = result.Where(predicate);
        }

        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T Clone()
    {
        return Clone(true);
    }

    public virtual T Clone(bool deep)
    {
        var clone = CreateInstance();
        if(deep)
        {
            clone.AppendChildrenOf((T)this);
        }
        return clone;
    }

    protected abstract T CreateInstance();

}
