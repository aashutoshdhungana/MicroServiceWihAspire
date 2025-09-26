using MassTransit;
using MassTransit.Configuration;
using ReceivingService.Api.Infrastructure.Data;

namespace ReceivingService.Api.Sagas
{
    public class AddToInventorySagaDefinition :
        SagaDefinition<AddToInventorySagaData>
    {
        protected override void ConfigureSaga(IReceiveEndpointConfigurator endpointConfigurator, ISagaConfigurator<AddToInventorySagaData> sagaConfigurator, IRegistrationContext context)
        {
            endpointConfigurator.UseMessageRetry(r => r.Intervals(100, 500, 1000, 1000, 1000, 1000, 1000));

            endpointConfigurator.UseEntityFrameworkOutbox<ReceivingDbContext>(context);
        }
    }
}
