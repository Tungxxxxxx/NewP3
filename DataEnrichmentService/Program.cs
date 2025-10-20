using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using DataEnrichmentService.Infrastructure.Persistence;
using DataEnrichmentService.Domain.Interfaces;
using DataEnrichmentService.Application.Services;
using DataEnrichmentService.Infrastructure.Messaging;
using DataEnrichmentService.Workers;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        // MongoDB
        var mongoSettings = context.Configuration.GetSection("MongoDb").Get<MongoDbSettings>();
        services.AddSingleton<IMongoClient>(new MongoClient(mongoSettings.ConnectionString));
        services.AddSingleton<IMongoDatabase>(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.DatabaseName));
        services.AddSingleton<IEnrichmentRepository, MongoDbRepository>();

        // Kafka
        services.Configure<KafkaSettings>(context.Configuration.GetSection("Kafka"));
        services.AddSingleton<KafkaConsumer>();

        // Services
        services.AddSingleton<IEnrichmentService, EnrichmentService>();

        // Worker
        services.AddHostedService<EnrichmentWorker>();
    })
    .Build();

await host.RunAsync();

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
}