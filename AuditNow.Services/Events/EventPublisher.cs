using AuditNow.Core.Events;
using AuditNow.Core.Infrastructure;
using AuditNow.Services.Logging;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Events;

/// <summary>
/// Represents the event publisher implementation
/// </summary>
public partial class EventPublisher : IEventPublisher
{
    #region Methods
    /// <summary>
    /// Publish event to consumers
    /// </summary>
    /// <typeparam name="TEvent">Type of event</typeparam>
    /// <param name="event">Event object</param>
    public Task Publish<TEvent>(TEvent @event)
    {
        // Get all event consumers
        var tConsumers = EngineContext.Current.ResolveAll<IConsumer<TEvent>>().ToList();

        foreach(var tConsumer in tConsumers)
            try
            {
                // Try to handle event
                tConsumer.HandleEventAsync(@event).Wait();
            }
            catch(Exception ex)
            {
                // Log error
                try
                {
                    var logger = EngineContext.Current.Resolve<ILogger>();
                    if(logger == null)
                        return Task.CompletedTask;

                    logger.Error(ex.Message, ex);
                }
                catch
                {
                    // ignored
                }
            }

        return Task.CompletedTask;
    }
    /// <summary>
    /// Publish event to consumers
    /// </summary>
    /// <typeparam name="TEvent">Type of event</typeparam>
    /// <param name="event">Event object</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task PublishAsync<TEvent>(TEvent @event)
    {
        // Get all event consumers
        var tConsumers = EngineContext.Current.ResolveAll<IConsumer<TEvent>>().ToList();

        // Check if there are any consumers - there should be some at least
        if(!tConsumers.Any())
            return;

        // Handle event by each tConsumer
        foreach(var tConsumer in tConsumers)
            try
            {
                // Try to handle event
                await tConsumer.HandleEventAsync(@event);
            }
            catch(Exception ex)
            {
                try
                {
                    // Get logger
                    var tLogger = EngineContext.Current.Resolve<ILogger>();
                    if(tLogger == null)
                        return;

                    // Log error
                    await tLogger.ErrorAsync(ex.Message, ex);
                }
                catch
                {
                    // Ignore
                }
            }
    }
    #endregion
}
