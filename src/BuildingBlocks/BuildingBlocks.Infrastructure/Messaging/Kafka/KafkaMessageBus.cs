using System.Text;

using BuildingBlocks.Domain.Primitives;
using BuildingBlocks.Infrastructure.Outbox;

using Confluent.Kafka;

using Microsoft.Extensions.Options;

namespace BuildingBlocks.Infrastructure.Messaging.Kafka;

public sealed class KafkaBusOptions
{
    public string Topic { get; set; } = "integration-events";
    public string DlqTopic { get; set; } = "integration-events-dlq";
}

public sealed class KafkaMessageBus : IMessageBus
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaBusOptions _kafkaOptions;

    public KafkaMessageBus(IProducer<string, string> producer, IOptions<KafkaBusOptions> options)
    {
        _producer = producer;
        _kafkaOptions = options.Value;
    }

    public Task PublishAsync(
        Guid messsageId,
        TenantId tenantId,
        string type,
        int version,
        string payload,
        CancellationToken cancellationToken)
            => PublishAsyncInternal(_kafkaOptions.Topic,
            messsageId,
            tenantId: null,
            type,
            version,
            payload,
            attempt: 0,
            extraHeaders: null,
            cancellationToken);

    public Task PublishDlqAsync(
        Guid messageId,
        TenantId tenantId,
        string type,
        int version,
        string payload,
        int attempt,
        IReadOnlyDictionary<string, string> dlqHeaders,
        CancellationToken cancellationToken)
            => PublishAsyncInternal(
                _kafkaOptions.DlqTopic,
                messageId,
                tenantId,
                type,
                version,
                payload,
                attempt,
                dlqHeaders,
                cancellationToken);

    public Task PublishRetryAsync(
        Guid messageId,
        TenantId tenantId,
        string type,
        int version,
        string payload,
        int attempt,
        CancellationToken cancellationToken)
            => PublishAsyncInternal(
                _kafkaOptions.Topic,
                messageId,
                tenantId,
                type,
                version,
                payload,
                attempt,
                extraHeaders: null,
                cancellationToken);

    private async Task PublishAsyncInternal(
        string topic,
        Guid messageId,
        TenantId? tenantId,
        string type,
        int version,
        string payload,
        int attempt,
        IReadOnlyDictionary<string, string>? extraHeaders,
        CancellationToken cancellationToken)
    {
        var key = tenantId is not null ? tenantId.Value.ToString() : messageId.ToString();

        var message = new Message<string, string>
        {
            Key = key,
            Value = payload,
            Headers = []
        };

        message.Headers.Add("message_id", Encoding.UTF8.GetBytes(messageId.ToString()));
        message.Headers.Add("type", Encoding.UTF8.GetBytes(type));
        message.Headers.Add("version", Encoding.UTF8.GetBytes(version.ToString()));
        message.Headers.Add("attempt", Encoding.UTF8.GetBytes(attempt.ToString()));

        if (tenantId is not null) message.Headers.Add("tenant_id", Encoding.UTF8.GetBytes(tenantId.Value.ToString()));

        await _producer.ProduceAsync(topic, message, cancellationToken).ConfigureAwait(false);
    }
}