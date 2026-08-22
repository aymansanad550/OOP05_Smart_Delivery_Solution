using System;
using System.Collections.Generic;

namespace OOP03_Smart_Delivery_Solution
{
    public class DeliveryCenter
    {
        private List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            if (shipment != null)
                _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle("Delivery Center");

            for (int i = 0; i < _shipments.Count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("\n------------------------------------------\n");
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status\n");

            foreach (ITrackable t in _shipments)
            {
                Console.WriteLine(t.GetTrackingStatus());
                Console.WriteLine();
            }
        }

        public void PrintInsuranceCosts()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance\n");

            foreach (IInsurable i in _shipments)
            {
                if (i is StandardShipment)
                    Console.WriteLine($"Standard Shipment Insurance : {i.CalculateInsurance():0.02} EGP\n");
                else if (i is ExpressShipment)
                    Console.WriteLine($"Express Shipment Insurance : {i.CalculateInsurance():0.02} EGP\n");
                else if (i is InternationalShipment)
                    Console.WriteLine($"International Shipment Insurance : {i.CalculateInsurance():0.02} EGP\n");
            }
        }
    }
}
