using Adapter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public class LegacyKargoAdapter : IShippingService
    {
        private readonly LegacyCargoSdk _legacyKargoService;

        public LegacyKargoAdapter(LegacyCargoSdk legacyKargoService)
        {
            ArgumentNullException.ThrowIfNull(legacyKargoService); // null gelmesin abi.
            _legacyKargoService = legacyKargoService;
        }

        public ShipmentResult CreateShipment(string receiverName, string city, double weightKg)
        {
            string payload = $"{receiverName}|{city}";
            int weightInGrams = (int)(weightKg * 1000);

            int statusCode = _legacyKargoService.DispatchPackage(payload, weightInGrams, out string? refCode);

            return statusCode switch // 1 dönerse başarılı, diğer durumlarda(_, default) başarısız.
            {
                1 => new ShipmentResult(true, refCode),
                _ => new ShipmentResult(false, null, $"Hata kodu: {statusCode}")
            };
        }
    }
}
