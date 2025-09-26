using Mapster;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Entities;
using ReceivingService.Api.Models;

namespace ReceivingService.Api.MappingConfigs
{
    public static class MaspterConfig
    {
        public static void Configure()
        {
            // Add Mapster configs
            TypeAdapterConfig<PurchaseOrder, PurchaseOrderDTO>.NewConfig()
                .Map(dest => dest.Items, src => src.PurchaseOrderItems.Adapt<List<PurchaseOrderItemDTO>>());
        }
    }
}
