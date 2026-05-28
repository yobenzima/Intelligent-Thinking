using AuditNow.Core.GuardClauses;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AuditNow.Core.Threading;

/// <summary>
/// Keeps the states of the application.
/// </summary>
public abstract class AppState
{
    private readonly static AsyncLocal<StateHolder> mAsyncLocalState = new AsyncLocal<StateHolder>();

    public static IDictionary<string, object> StartAsyncFlow()
    {
        States = new Dictionary<string, object>();
        return mAsyncLocalState.Value?.States;
    }
    public static IDictionary<string, object>? States
    {
        get => mAsyncLocalState.Value?.States;

        protected set
        {
            Guard.Against.Null(value, nameof(value));
            var tStateHolder = mAsyncLocalState.Value;
            if (tStateHolder != null)
            {
                tStateHolder.States = null;
            }

            if(value != null)
            {
                mAsyncLocalState.Value = new StateHolder { States = value };
            }
        }
    }

    class StateHolder
    {
        /// <summary>
        /// It is a dictionary that holds the states of the application.
        /// </summary>
        public IDictionary<string, object>? States { get; set; }
    }
}

/// <summary>
/// Holds some state for the current local call context
/// </summary>
/// <typeparam name="T">The type of data to store</typeparam>
public class AppState<T> : AppState
{
    private readonly string mName;
    private readonly Func<T> mDefaultValue;

    public AppState(string name): this(name, null)
    {
    }

    public AppState(string name, Func<T> defaultValue)
    {
        Guard.Against.Empty(name, nameof(name));

        mName = name;
        mDefaultValue = defaultValue;
    }

    public T? Get()
    {
        var tStates = States;

        if (tStates != null && tStates.TryGetValue(mName, out var tValue))
        {
            return (T)tValue;
        }

        if (mDefaultValue != null)
        {
            var tState = mDefaultValue();
            Push(tState);
            return tState;
        }

        return default;
    }

    public T? Push(T state)
    {
        var tStates = States;

        if(state == null)
        {
            return default;
        }
        if(state == null && tStates == null)
        {
            return default;
        }

        if(tStates == null)
        {
            tStates = StartAsyncFlow();
        }

        if(state == null && tStates.ContainsKey(mName))
        {
            tStates.Remove(mName);
        }

        if(state != null)
        {
            tStates[mName] = state;
        }

        return state;
    }
}
