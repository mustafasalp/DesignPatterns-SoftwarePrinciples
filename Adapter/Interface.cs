using System;
using System.Collections.Generic;
using System.Text;
using Adapter.Models;

namespace Adapter
{
    public interface IShippingService
    {
        ShipmentResult CreateShipment(string receiverName, string city, double weightKg);
    }
}
    