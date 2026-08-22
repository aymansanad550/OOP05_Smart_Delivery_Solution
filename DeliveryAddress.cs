namespace OOP03_Smart_Delivery_Solution
{
    public class DeliveryAddress
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Street}, {City}";
        }
    }
}
