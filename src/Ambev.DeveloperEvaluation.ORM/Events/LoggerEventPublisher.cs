using System.Threading;
using System.Threading.Tasks;
using Ambev.DeveloperEvaluation.Application.Sales.Abstractions;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Infrastructure.Events
{
    public class LoggerEventPublisher : IEventPublisher
    {
        private readonly ILogger<LoggerEventPublisher> _logger;
        public LoggerEventPublisher(ILogger<LoggerEventPublisher> logger) => _logger = logger;

        public Task PublishAsync<T>(T @event, CancellationToken ct = default)
        {
            _logger.LogInformation("Event published: {EventType} {@Event}", typeof(T).Name, @event);
            return Task.CompletedTask;
        }
    }
}