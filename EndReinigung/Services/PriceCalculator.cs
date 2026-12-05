using EndReinigung.Models;

namespace EndReinigung.Services
{
    /// <summary>
    /// Authoritative server-side price calculation. Keep in sync with wwwroot/js/calculator.js.
    /// </summary>
    public static class PriceCalculator
    {
        private static readonly Dictionary<string, decimal> ApartmentPrices = new()
        {
            { "1", 499 }, { "1.5", 549 }, { "2", 599 }, { "2.5", 649 },
            { "3", 799 }, { "3.5", 849 }, { "4", 919 }, { "4.5", 969 },
            { "5", 1099 }, { "5.5", 1149 }, { "6", 1299 }, { "6.5", 1349 },
        };

        private static readonly Dictionary<string, decimal> HousePrices = new()
        {
            { "3", 1299 }, { "3.5", 1799 }, { "4", 1599 }, { "4.5", 2099 },
            { "5", 1899 }, { "5.5", 2399 }, { "6", 2199 }, { "6.5", 2699 },
            { "7", 2399 }, { "7.5", 2899 }, { "8", 2599 }, { "8.5", 3099 },
        };

        private static readonly string[] ApartmentRoomOrder = { "1", "1.5", "2", "2.5", "3", "3.5", "4", "4.5", "5", "5.5", "6", "6.5" };

        /// <summary>Apartment base price per exact room count, smallest first (read-only view of the table above).</summary>
        public static IReadOnlyList<(string Rooms, int Price)> ApartmentRoomPrices =>
            ApartmentRoomOrder.Select(r => (r, (int)ApartmentPrices[r])).ToList();

        /// <summary>Base price for an exact apartment room count, or null when the calculator has none.</summary>
        public static int? ApartmentPrice(string rooms) =>
            ApartmentPrices.TryGetValue(rooms, out var p) ? (int)p : null;

        /// <summary>Lowest and highest house base price and the room counts the calculator offers for houses.</summary>
        public static (int From, int To, string MinRooms, string MaxRooms) HouseRange =>
            ((int)HousePrices.Values.Min(), (int)HousePrices.Values.Max(),
             HousePrices.Keys.MinBy(RoomNumber)!, HousePrices.Keys.MaxBy(RoomNumber)!);

        private static double RoomNumber(string rooms) =>
            double.Parse(rooms, System.Globalization.CultureInfo.InvariantCulture);

        public const decimal PriceBasement = 50m;
        public const decimal PriceBalcony = 45m;
        public const decimal PriceUtilityBalcony = 35m;
        public const decimal PriceBath = 65m;
        public const decimal PriceWc = 40m;
        public const decimal PriceCarpet = 120m;
        public const decimal PriceBalconyPressure = 50m;
        public const decimal PriceGaragePressure = 65m;

        public static decimal Compute(BookingViewModel b)
        {
            if (b.Service == "baureinigung")
            {
                return ComputeBaureinigung(b);
            }

            var table = b.PropertyType == "house" ? HousePrices : ApartmentPrices;
            if (!table.TryGetValue(b.RoomSize, out var basePrice))
            {
                return 0m;
            }

            decimal extras = 0m;
            if (b.Basement) extras += PriceBasement;
            extras += b.Balcony * PriceBalcony;
            extras += b.UtilityBalcony * PriceUtilityBalcony;
            extras += b.Bath * PriceBath;
            extras += b.Wc * PriceWc;
            extras += b.Carpet * PriceCarpet;
            extras += b.BalconyPressure * PriceBalconyPressure;
            extras += b.GaragePressure * PriceGaragePressure;

            return basePrice + extras;
        }

        private static decimal ComputeBaureinigung(BookingViewModel b)
        {
            var table = b.PropertyType == "house" ? BaureinigungPricing.HausRoomSizes : BaureinigungPricing.WohnungRoomSizes;
            var match = table.FirstOrDefault(r => r.Value == b.RoomSize);
            if (match is null) return 0m;

            decimal extras = 0m;
            if (b.Bauschutt) extras += BaureinigungPricing.PriceBauschutt;
            if (b.Fassade) extras += BaureinigungPricing.PriceFassade;
            // Reuse shared countables — same per-unit prices on both services.
            extras += b.Balcony * PriceBalcony;
            extras += b.Bath * PriceBath;
            extras += b.Wc * PriceWc;
            extras += b.GaragePressure * PriceGaragePressure;

            return match.Price + extras;
        }
    }
}
