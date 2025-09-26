
using Mapster;
using ReceivingService.Api.Infrastructure.Data;
using ReceivingService.Api.Interfaces;
using ReceivingService.Api.Services;
using WarehouseManagement.ServiceDefaults;
using MassTransit;
using ReceivingService.Api.Sagas;
using ReceivingService.Api.MappingConfigs;
using ReceivingService.Api.Messages;
namespace ReceivingService.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.AddSqlServerDbContext<ReceivingDbContext>("ReceivingDb");
        builder.AddServiceDefaults();

        builder.Services.AddControllers();
        builder.Services.AddMapster();
        builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        builder.Services.AddScoped<IPurchaseOrderItemService, PurchaseOrderItemService>();


        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.SetKebabCaseEndpointNameFormatter();
            busConfigurator.AddConsumers(typeof(Program).Assembly);
            // Adds all consumers in the current assembly
            busConfigurator.AddSagaStateMachine<AddToInventorySaga, AddToInventorySagaData>(cfg =>
            {
                cfg.UseMessageRetry(r => r.Incremental(5, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2)));
            }).EntityFrameworkRepository(r =>
            {
                r.ExistingDbContext<ReceivingDbContext>();
                r.UseSqlServer();
            })
            .EntityFrameworkRepository(cfg =>
            {
                cfg.ConcurrencyMode = ConcurrencyMode.Pessimistic;
                cfg.UseSqlServer();
                cfg.ExistingDbContext<ReceivingDbContext>();
            });
            busConfigurator.UsingRabbitMq((context, configurator) =>
            {
                var config = context.GetRequiredService<IConfiguration>();
                var rabbitMQConnectionString = config.GetConnectionString("RabbitMQ");
                configurator.Host(rabbitMQConnectionString);
                configurator.ConfigureEndpoints(context);
            });

            busConfigurator.AddEntityFrameworkOutbox<ReceivingDbContext>(o =>
            {
                o.UseSqlServer();
                o.UseBusOutbox();
            });
        });

        MaspterConfig.Configure();

        var app = builder.Build();

        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            await app.ConfigureDatabase();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
