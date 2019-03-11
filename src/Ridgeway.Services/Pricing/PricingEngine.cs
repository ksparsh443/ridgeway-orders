using System;

namespace Ridgeway.Services.Pricing
{
    public static class PricingEngine
    {
        private const decimal FuelSurcharge = 0.12m;
        private const decimal MinimumCharge = 35m;
        private const decimal VatRate = 0.05m;

        public static decimal Price(decimal weightKg, decimal ratePerKg)
        {
            var basePrice = Math.Max(MinimumCharge, weightKg * ratePerKg);
            var withFuel = basePrice * (1 + FuelSurcharge);
            return Math.Round(withFuel * (1 + VatRate), 2);
        }
    }
}
