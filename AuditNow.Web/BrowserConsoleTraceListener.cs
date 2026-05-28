using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AuditNow.Core;

using Microsoft.JSInterop;

namespace AuditNow.Web;

public class BrowserConsoleTraceListener : TraceListener
{
    private static readonly int cMaxTraceEventTypeNameWidth;

    static BrowserConsoleTraceListener()
    {
        cMaxTraceEventTypeNameWidth = Enum.GetNames<TraceEventType>().Max(n => n.Length);
    }

    private IJSInProcessRuntime? JSIP;
    private AsyncLocal<TraceEventType?> mCurrentEvent;

    public BrowserConsoleTraceListener() : this(nameof(BrowserConsoleTraceListener).Spaced(nameof(TraceListener)))
    {
    }
    public BrowserConsoleTraceListener(string name) : base(name)
    {
        mCurrentEvent = new AsyncLocal<TraceEventType?>
                        {
                            Value = null
                        };
    }

    public void SetJSRuntime(IJSRuntime jsRuntime)
    {
        JSIP = jsRuntime as IJSInProcessRuntime;
    }

    public override void Write(string? message)
    {
        if(JSIP is not null && mCurrentEvent.Value.HasValue)
        {
            switch(mCurrentEvent.Value.Value)
            {
                case TraceEventType.Critical:
                    Console.Error.Write(message);
                    break;
                case TraceEventType.Error:
                    JSIP.InvokeVoid("console.error", message);
                    break;
                case TraceEventType.Warning:
                    JSIP.InvokeVoid("console.warn", message);
                    break;
                case TraceEventType.Information:
                    JSIP.InvokeVoid("console.info", message);
                    break;
                case TraceEventType.Verbose:
                case TraceEventType.Start:
                case TraceEventType.Stop:
                case TraceEventType.Suspend:
                case TraceEventType.Resume:
                case TraceEventType.Transfer:
                    JSIP.InvokeVoid("console.debug", message);
                    break;
                default:
                    JSIP.InvokeVoid("console.log", message);
                    break;
            }
        }
        else
        {
            Console.Write(message);
        }
    }
    public override void WriteLine(string? message)
    {
        if(JSIP is not null && mCurrentEvent.Value.HasValue)
        {
            switch(mCurrentEvent.Value.Value)
            {
                case TraceEventType.Critical:
                    Console.Error.WriteLine(message);
                    break;
                case TraceEventType.Error:
                    JSIP.InvokeVoid("console.error", message);
                    break;
                case TraceEventType.Warning:
                    JSIP.InvokeVoid("console.warn", message);
                    break;
                case TraceEventType.Information:
                    JSIP.InvokeVoid("console.info", message);
                    break;
                case TraceEventType.Verbose:
                case TraceEventType.Start:
                case TraceEventType.Stop:
                case TraceEventType.Suspend:
                case TraceEventType.Resume:
                case TraceEventType.Transfer:
                    JSIP.InvokeVoid("console.debug", message);
                    break;
                default:
                    Console.WriteLine(message);
                    break;
            }
        }
        else
        {
            Console.WriteLine(message);
        }
    }

    public override void TraceData(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, object? data)
    {
        if(Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, null, null, data, null))
        {
            return;
        }

        mCurrentEvent.Value = eventType;
        try
        {
            string? message = data?.ToString();

            string? tGroupLabel = BeginGroup(source, eventType, id, message, eventCache);
            WriteHeader(source, eventType, id, message);
            WriteFooter(eventCache);
            if(tGroupLabel is not null) EndGroup(tGroupLabel);
        }
        finally
        {
            mCurrentEvent.Value = null;
        }
    }
    public override void TraceData(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, params object?[]? data)
    {
        if(Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, data))
        {
            return;
        }

        mCurrentEvent.Value = eventType;
        try
        {
            string message;
            var tBuilder = new StringBuilder();
            if(data is not null)
            {
                for(int i = 0; i < data.Length; i++)
                {
                    if(i != 0)
                    {
                        tBuilder.Append(", ");
                    }
                    object? tData = data[i];
                    if(tData is not null)
                    {
                        tBuilder.Append(tData);
                    }
                }
            }
            message = tBuilder.ToString();

            string? tGroupLabel = BeginGroup(source, eventType, id, message, eventCache);
            WriteHeader(source, eventType, id, message);
            WriteFooter(eventCache);
            if(tGroupLabel is not null) EndGroup(tGroupLabel);
        }
        finally
        {
            mCurrentEvent.Value = null;
        }
    }

    public override void TraceEvent(TraceEventCache? eventCache, string source, TraceEventType eventType, int id)
    {
        TraceEvent(eventCache, source, eventType, id, String.Empty);
    }
    public override void TraceEvent(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? message)
    {
        if(Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, message, null, null, null))
        {
            return;
        }

        mCurrentEvent.Value = eventType;
        try
        {
            string? tGroupLabel = BeginGroup(source, eventType, id, message, eventCache);
            WriteHeader(source, eventType, id, message);
            WriteFooter(eventCache);
            if(tGroupLabel is not null) EndGroup(tGroupLabel);
        }
        finally
        {
            mCurrentEvent.Value = null;
        }
    }
    public override void TraceEvent(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? format, params object?[]? args)
    {
        if(Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, format, args, null, null))
        {
            return;
        }

        mCurrentEvent.Value = eventType;
        try
        {
            string? message;
            if(format is not null && args is not null)
            {
                message = String.Format(CultureInfo.InvariantCulture, format, args);
            }
            else
            {
                message = format;
            }

            string? tGroupLabel = BeginGroup(source, eventType, id, message, eventCache);
            WriteHeader(source, eventType, id, message);
            WriteFooter(eventCache);
            if(tGroupLabel is not null) EndGroup(tGroupLabel);
        }
        finally
        {
            mCurrentEvent.Value = null;
        }
    }

    public override void TraceTransfer(TraceEventCache? eventCache, string source, int id, string? message, Guid relatedActivityId)
    {
        TraceEvent(eventCache, source, TraceEventType.Transfer, id, message + ", relatedActivityId=" + relatedActivityId.ToString());
    }

    private bool HasFooter(TraceEventCache? eventCache)
    {
        if(eventCache is null)
            return false;
        return TraceOutputOptions > TraceOptions.None;
    }

    private string? BeginGroup(string source, TraceEventType eventType, int id, string? message, TraceEventCache? eventCache)
    {
        if(JSIP is null)
            return null;
        if(!HasFooter(eventCache))
            return null;

        string tEventTypeName = eventType.ToString();
        int tEventTypePaddingWidth = cMaxTraceEventTypeNameWidth - tEventTypeName.Length - 1;
        string tEventTypePadding = (tEventTypePaddingWidth > 0) ? new String(' ', cMaxTraceEventTypeNameWidth - tEventTypeName.Length) : String.Empty;
        string tMessage;
        if(id != 0)
        {
            tMessage = CommonHelper.Join(": ",
                String.Format(CultureInfo.InvariantCulture,
                    "[{0}]{1} {2} #{3}",
                    new object[]
                    {
                        tEventTypeName, tEventTypePadding, source, id,
                    }),
                message);
        }
        else
        {
            tMessage = CommonHelper.Join(": ",
                String.Format(CultureInfo.InvariantCulture,
                    "[{0}]{1} {2}",
                    new object[]
                    {
                        tEventTypeName, tEventTypePadding, source,
                    }),
                message);
        }

        JSIP.InvokeVoid("console.groupCollapsed", tMessage);

        return tMessage;
    }
    private void EndGroup(string groupLabel)
    {
        JSIP?.InvokeVoid("console.groupEnd", groupLabel);
    }

    public enum TraceEventType2
    {
        Critical = 1,
        Error = 2,
        Warning = 4,
        Information = 8,
        Verbose = 0x10,
        Start = 0x100,
        Stop = 0x200,
        Suspend = 0x400,
        Resume = 0x800,
        Transfer = 0x1000
    }

    private void WriteHeader(string source, TraceEventType eventType, int id, string? message)
    {
        string tEventTypeName = eventType.ToString();
        int tEventTypePaddingWidth = cMaxTraceEventTypeNameWidth - tEventTypeName.Length - 1;
        string tEventTypePadding = (tEventTypePaddingWidth > 0) ? new String(' ', cMaxTraceEventTypeNameWidth - tEventTypeName.Length) : String.Empty;
        string tMessage;
        if(id != 0)
        {
            tMessage = String.Format(CultureInfo.InvariantCulture,
                "[{0}]{1} [{2}] #{3} ",
                new object[]
                {
                    tEventTypeName, tEventTypePadding, source, id,
                }) + message;
        }
        else
        {
            tMessage = String.Format(CultureInfo.InvariantCulture,
                "[{0}]{1} [{2}] ",
                new object[]
                {
                    tEventTypeName, tEventTypePadding, source,
                }) + message;
        }
        WriteLine(tMessage);
    }
    private void WriteFooter(TraceEventCache? eventCache)
    {
        if(eventCache is null)
        {
            return;
        }
        if(IsEnabled(TraceOptions.ProcessId))
        {
            WriteLine("Process Id: " + eventCache.ProcessId);
        }
        if(IsEnabled(TraceOptions.LogicalOperationStack))
        {
            string[] tEntries = eventCache.LogicalOperationStack.Cast<object>().Select(o => o + String.Empty).ToArray();
            WriteLine("Logical Operation Stack: " + ((tEntries.Length > 0) ? CommonHelper.Join(" > ", tEntries) : "None"));
        }
        if(IsEnabled(TraceOptions.ThreadId))
        {
            WriteLine("Thread Id: " + eventCache.ThreadId);
        }
        if(IsEnabled(TraceOptions.DateTime))
        {
            WriteLine("Date/Time: " + eventCache.DateTime.ToString("o", CultureInfo.InvariantCulture));
        }
        if(IsEnabled(TraceOptions.Timestamp))
        {
            WriteLine("Timestamp: " + eventCache.Timestamp);
        }
        if(IsEnabled(TraceOptions.Callstack))
        {
            WriteLine("Call Stack: " + eventCache.Callstack);
        }
    }

    internal bool IsEnabled(TraceOptions opts)
    {
        return (opts & TraceOutputOptions) > TraceOptions.None;
    }
}
