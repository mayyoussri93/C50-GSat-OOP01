namespace C50_GSat_OOP01
{
    internal struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;


        public Shipment(string trackingCode)
          : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = "TRK-000";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        //public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        //{
        //    _trackingCode = string.Empty;
        //    _description = string.Empty;
        //    _weight = 0;
        //    _deliveryFee = 0;

        //    TrackingCode = trackingCode;
        //    Description = description;
        //    Weight = weight;
        //    DeliveryFee = deliveryFee;
        //    Destination = destination;
        //}



        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                _deliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code:  {TrackingCode}");
            Console.WriteLine($"Description:    {Description}");
            Console.WriteLine($"Weight:         {Weight}");
            Console.WriteLine($"Delivery Fee:   {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination:    {Destination.GetFullAddress()}");
        }
    }
}
