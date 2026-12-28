using Adapter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public class CheckoutManager
    {
        private readonly IShippingService _shippingService;

        public CheckoutManager(IShippingService shippingService)
        {
            _shippingService = shippingService;
        }

        public void ShipOrder(string receiver, string city, double weightKg)
        {
            ShipmentResult result = _shippingService.CreateShipment(receiver, city, weightKg);

            if (result.IsSuccess)
                Console.WriteLine($"Kargo oluşturuldu. Takip No: {result.TrackingCode}");
            else
                Console.WriteLine($"Kargo hatası: {result.ErrorMessage}");
        }
    }
}
