using System;
using System.Collections.Generic;
using Adapter.Models;

namespace Adapter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sdk = new LegacyCargoSdk();
            IShippingService shippingService = new LegacyKargoAdapter(sdk);
            var checkout = new CheckoutManager(shippingService);

            checkout.ShipOrder("Ahmet Yılmaz", "İzmir", 2.5);     
            checkout.ShipOrder("Mehmet Demir", "İzmir", 60.5);    
        }
    }
}