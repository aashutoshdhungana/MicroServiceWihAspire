
using InventoryService.Api.Infrastructure.Data;
using InventoryService.Api.Interfaces;
using InventoryService.Api.Messages;
using InventoryService.Api.Services;
using MassTransit;
using WarehouseManagement.ServiceDefaults;

namespace InventoryService.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddSqlServerDbContext<InventoryDbContext>("InventoryDb");
        builder.AddServiceDefaults();

        // Add services to the container.
        builder.Services.AddScoped<IProductService, ProductService>();
        builder.Services.AddScoped<IInventoryItemService, InventoryItemService>();
        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.AddConsumers(typeof(Program).Assembly);
            busConfigurator.SetKebabCaseEndpointNameFormatter();
            busConfigurator.UsingRabbitMq((context, configurator) =>
            {
                var config = context.GetRequiredService<IConfiguration>();
                var rabbitMQConnectionString = config.GetConnectionString("RabbitMQ");
                configurator.Host(rabbitMQConnectionString);
                configurator.ConfigureEndpoints(context);
            });
            busConfigurator.AddEntityFrameworkOutbox<InventoryDbContext>(o =>
            {
                o.UseSqlServer();
                o.UseBusOutbox();
            });
        });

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
