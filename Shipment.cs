using System;

namespace OOP03_Smart_Delivery_Solution
{
    // Converted to a partial class - see Shipment.Tracking.cs for the tracking-related part.
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;

        // ---------------------------------------------------------------
        // Static Members
        // ---------------------------------------------------------------

        // Shared between ALL Shipment objects - keeps count of every shipment ever created.
        public static int TotalShipmentsCreated { get; private set; }

        // Runs once, automatically, right before the first Shipment (or derived object) is created
        // or the first time a static member of Shipment is accessed. It is never called manually.
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        // A short, human readable name of the concrete shipment type (e.g. "Standard").
        // Used by ShipmentExtensions.GetSummary().
        public abstract string ShipmentType { get; }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            TotalShipmentsCreated++;
        }

        // Abstract Members
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // Interface Implementation
        public abstract decimal CalculateInsurance();

        // ---------------------------------------------------------------
        // Object Copying
        // ---------------------------------------------------------------

        // Creates a copy of the current shipment (equivalent to a shallow copy).
        // shipment2 = shipment1 (reference assignment) does NOT call this method,
        // it simply makes shipment2 point to the exact same object as shipment1.
        public Shipment CopyShipment()
        {
            return (Shipment)this.MemberwiseClone();
        }

        // Shallow Copy: creates a NEW Shipment object, but its Destination still points
        // to the SAME DeliveryAddress object as the original.
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        // Deep Copy: creates a NEW Shipment object AND a new, independent DeliveryAddress,
        // so changing the copy's address never affects the original.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            if (this.Destination != null)
            {
                copy.Destination = new DeliveryAddress
                {
                    Street = this.Destination.Street,
                    City = this.Destination.City
                };
            }

            return copy;
        }

        // ---------------------------------------------------------------
        // Partial Method implementation
        // (declared in Shipment.Tracking.cs, implemented here - both parts
        // belong to the very same Shipment class even though they live in
        // different files).
        // ---------------------------------------------------------------
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
