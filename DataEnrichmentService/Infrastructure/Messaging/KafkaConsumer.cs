using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace DataEnrichmentService.Infrastructure.Messaging;

public class KafkaConsumer
{
    private readonly ConsumerConfig _config;

    public KafkaConsumer(IOptions<KafkaSettings> settings)
    {
        _config = new ConsumerConfig
        {
            BootstrapServers = settings.Value.BootstrapServers,
            GroupId = settings.Value.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };
    }

    public IConsumer<string, string> Build()
    {
        return new ConsumerBuilder<string, string>(_config).Build();
    }
}

public class KafkaSettings
{
    public string BootstrapServers { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string InputTopic { get; set; } = string.Empty;
}