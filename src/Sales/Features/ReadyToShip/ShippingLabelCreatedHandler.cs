using System.Threading.Tasks;
using NServiceBus;
using Shipping.Contracts;

namespace Sales.Features.ReadyToShip
{
    public class ShippingLabelCreatedHandler : IHandleMessages<ShippingLabelCreated>
    {
        public async Task Handle(ShippingLabelCreated message, IMessageHandlerContext context)
        {
            await context.SendLocal(new ReadyToShipOrderCommand
            {
                OrderId = message.OrderId
            });
        }
    }
}