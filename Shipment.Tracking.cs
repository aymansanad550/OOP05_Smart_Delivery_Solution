namespace OOP03_Smart_Delivery_Solution
{
    // Second part of the (partial) Shipment class - everything related to tracking.
    public abstract partial class Shipment
    {
        private string _trackingStatus = "Pending";

        // ITrackable implementation.
        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        // Updates the tracking status and raises OnTrackingStatusChanged so any
        // interested part of the class can react (e.g. log the change).
        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        // Lets a derived shipment set its initial status quietly (without
        // triggering the "changed" notification) at construction time.
        protected void SetInitialTrackingStatus(string initialStatus)
        {
            _trackingStatus = initialStatus;
        }

        // Partial method: declared here, called from UpdateTrackingStatus(),
        // implemented in Shipment.cs. If it had no implementation anywhere,
        // the compiler would simply remove the call - no error.
        partial void OnTrackingStatusChanged(string newStatus);
    }
}
