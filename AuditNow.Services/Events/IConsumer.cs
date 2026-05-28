using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Events;
/// <summary>
/// Consumer interface
/// </summary>
/// <typeparam name="T">Type</typeparam>
public partial interface IConsumer<T>
{
    /// <summary>
    /// Handle event
    /// </summary>
    /// <param name="eventMessage">Event</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task HandleEventAsync(T eventMessage);
}
