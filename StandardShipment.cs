using System;

namespace OOP03_Smart_Delivery_Solution
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            SetInitialTrackingStatus("In Transit");
        }

        public override string ShipmentType => "Standard";

        public override decimal EstimatedCost => DeliveryFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
