using System;
using NServiceBus;

namespace Sales.Features.ReadyToShip
{
    public class ReadyToShipOrderCommand: ICommand
    {
        public Guid OrderId { get; set; }
    }
}