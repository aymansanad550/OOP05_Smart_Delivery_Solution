using System;

namespace OOP03_Smart_Delivery_Solution
{
    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            SetInitialTrackingStatus("Delivered");
        }

        public override string ShipmentType => "International";

        public override decimal EstimatedCost => DeliveryFee + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code        : {TrackingCode}");
            Console.WriteLine($"Destination Country  : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost       : {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
