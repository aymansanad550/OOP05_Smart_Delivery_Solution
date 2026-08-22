namespace OOP03_Smart_Delivery_Solution
{
    // Extension methods must live inside a static class.
    public static class ShipmentExtensions
    {
        // The "this" keyword before the first parameter is what makes this an
        // extension method, letting us call shipment.GetSummary() directly.
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
    }
}
