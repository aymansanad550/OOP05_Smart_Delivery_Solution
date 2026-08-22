using System;

namespace OOP03_Smart_Delivery_Solution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            
            Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

            DeliveryAddress addr = new DeliveryAddress { Street = "Main St", City = "Cairo" };

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3m, 95m, addr);
            Console.WriteLine("Standard Shipment Created");

            // b. Create ExpressShipment
            ExpressShipment exp = new ExpressShipment("SH002", "Documents", 2m, 70m, addr, 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment intl = new InternationalShipment("SH003", "Gifts", 8m, 200m, addr, "Germany", 60m);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsuranceCosts();

            ITrackable[] trackableShipments = new ITrackable[] { std, exp, intl };
            IInsurable[] insurableShipments = new IInsurable[] { std, exp, intl };

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            // ----------------------------------------------------------------
            // Assignment 05 - Object Copying
            // ----------------------------------------------------------------
            DeliveryUtilities.PrintSystemTitle("Object Copying");

            Shipment shipment1 = std;
            Shipment shipment2 = shipment1;                 

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            // ---- Shallow Copy ----
            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');

            Shipment shallow = shipment1.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            shallow.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");

            // Reset the shared address so the Deep Copy demo starts from a clean state.
            shipment1.Destination.City = "Cairo";

            // ---- Deep Copy ----
            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');

            Shipment deep = shipment1.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();

            deep.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");

            // ----------------------------------------------------------------
            // Assignment 05 - Extension Methods
            // ----------------------------------------------------------------
            DeliveryUtilities.PrintSystemTitle("Extension Methods");

            Console.WriteLine(std.GetSummary());
            Console.WriteLine(exp.GetSummary());
            Console.WriteLine(intl.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {std.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {intl.IsDelivered()}");

            // ----------------------------------------------------------------
            // Assignment 05 - Tracking Status (partial method demo, part 1)
            // ----------------------------------------------------------------
            DeliveryUtilities.PrintSystemTitle("Tracking Status");

            exp.UpdateTrackingStatus("Out For Delivery");

            // ----------------------------------------------------------------
            // Assignment 05 - Static Utilities
            // ----------------------------------------------------------------
            DeliveryUtilities.PrintSystemTitle("Static Utilities");

            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // ----------------------------------------------------------------
            // Assignment 05 - Partial Method demo, part 2
            // ----------------------------------------------------------------
            DeliveryUtilities.PrintSystemTitle("Partial Method");

            std.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}
