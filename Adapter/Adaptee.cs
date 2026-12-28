using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter
{
    public sealed class LegacyCargoSdk // can't inherit, and you can't change it it is B2B code.
    {
        // payload formatı: "Alıcı Adı|ŞEHİR"
        // Dönüş kodları:
        //  1 : Başarılı
        // -1 : Geçersiz ağırlık (1g - 50.000g arası olmalı)
        // -2 : Desteklenmeyen şehir
        public int DispatchPackage(string payload, int weightInGrams, out string? refCode)
        {
            refCode = null;

            if (string.IsNullOrWhiteSpace(payload) || !payload.Contains('|'))
                return -99;

            if (weightInGrams <= 0 || weightInGrams > 50_000)
                return -1;

            if (payload.EndsWith("|ADALAR", StringComparison.OrdinalIgnoreCase))
                return -2;

            refCode = $"TRK-{Random.Shared.Next(10000, 99999)}";
            return 1;
        }
    }
}
