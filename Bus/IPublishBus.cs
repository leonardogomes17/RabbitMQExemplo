using MassTransit;

namespace RabbitMQ.Bus
{
    internal interface IPublishBus
    {
        Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class;
    }

    internal class PublishBus : IPublishBus
    {
        private readonly IPublishEndpoint _busEndpoint;

        public PublishBus(IPublishEndpoint publishEndpoint) 
        { 
            _busEndpoint = publishEndpoint;
        }

        public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class 
        {
            return _busEndpoint.Publish(message, ct);
        }
    }
}
