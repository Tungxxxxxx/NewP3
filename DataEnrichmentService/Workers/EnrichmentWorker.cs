using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DataEnrichmentService.Application.Services;
using DataEnrichmentService.Infrastructure.Messaging;

namespace DataEnrichmentService.Workers;

public class EnrichmentWorker : BackgroundService
{
    private readonly ILogger<EnrichmentWorker> _logger;
    private readonly IEnrichmentService _enrichmentService;
    private readonly KafkaConsumer _kafkaConsumer;
    private readonly string _inputTopic;

    public EnrichmentWorker(ILogger<EnrichmentWorker> logger, IEnrichmentService enrichmentService, KafkaConsumer kafkaConsumer, KafkaSettings kafkaSettings)
    {
        _logger = logger;
        _enrichmentService = enrichmentService;
        _kafkaConsumer = kafkaConsumer;
        _inputTopic = kafkaSettings.InputTopic;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var consumer = _kafkaConsumer.Build();
        consumer.Subscribe(_inputTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = consumer.Consume(stoppingToken);
                if (consumeResult?.Message == null) continue;

                _logger.LogInformation("Received message: {Key}", consumeResult.Message.Key);

                await _enrichmentService.EnrichAndSaveAsync(consumeResult.Message.Value);

                consumer.Commit(consumeResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                // Retry logic: Có thể add backoff retry nếu cần
            }
        }
    }
}