using System.Threading;

namespace AuditNow.Web;

public sealed class AppState
{
    private volatile int mBusyFlagCount;

    public event EventHandler? BusyStateChanged;

    public bool IsBusyFlag => mBusyFlagCount > 0;

    public int BusyFlagCount => mBusyFlagCount;

    public void SetBusyFlag()
    {
        Interlocked.Increment(ref mBusyFlagCount);
        BusyStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearBusyFlag()
    {
        var count = Interlocked.Decrement(ref mBusyFlagCount);

        if (count < 0)
        {
            Interlocked.Exchange(ref mBusyFlagCount, 0);
        }

        BusyStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public IDisposable EnterBusyScope()
    {
        return new BusyScope(this);
    }

    private sealed class BusyScope : IDisposable
    {
        private AppState? mAppState;

        public BusyScope(AppState appState)
        {
            mAppState = appState;
            mAppState.SetBusyFlag();
        }

        public void Dispose()
        {
            var appState = Interlocked.Exchange(ref mAppState, null);
            appState?.ClearBusyFlag();
        }
    }
}
