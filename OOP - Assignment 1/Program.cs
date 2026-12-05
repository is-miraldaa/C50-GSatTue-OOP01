namespace OOP___Assignment_1
{
    #region Q1 - Theory
    /*
    1- 
    a) The original address variable won't be modified bacause it will copy the value as the struct is value type.

    b) The object will be changed.because class is a ref type,
    so when i copy the ref in stack , both references (the original & the copy ) will point to the same object.
    */
    #endregion

    #region Q2 - Theory
    /*
     * 2-
    a) 1- All fields are public ant one could modify the data.
       2- No validation ( struct could accept ant values for ex : negative.
       3- No Getters & Setters which help us to control what data i need to expose & which one to hide.

    b) Private fields will hide the data , Public prop ( set & get) will help in: 
    get --> Read Only.
    set --> Set Validations.
    */
    #endregion

    public struct DeliveryAddress
    {
        //fields
        public string City;
        public string Street;
        public int BuildingNumber;

        // Ctor & Methods
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City},{Street},{BuildingNumber}";
        }

    }

    public struct Shipment
    {
        //Fields
        private string _trackingcode;
        private string _description;
        private double _weight;
        private decimal _deliveryfee;


        //Properties
        public DeliveryAddress Destination
        {
            get;
            set;
        }

        public string? TrackingCode
        {
            get { return _trackingcode; }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(" TrackingCode cannot be null, empty, or whitespace.");

                _trackingcode = value;
            }
        }

        public string? Description
        {
            get { return _description; }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(" TrackingCode cannot be null, empty, or whitespace.");

                _description = value;
            }
        }

        public double Weight
        {
            get { return _weight; }

            set
            {
                if (value <= 0)
                    throw new ArgumentException(" Weight Must be greater than 0");

                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryfee; }

            private set
            {
                if (value <= 0)
                    throw new ArgumentException(" Fees Must be greater than 0");

                _deliveryfee = value;
            }
        }
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)(Weight * 5); }

        }
        // Constructors
        public Shipment(string trackingCode)
        {
            _trackingcode = "";
            _description = "";
            _weight = 1;
            _deliveryfee = 0;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 0;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingcode = "";
            _description = "";
            _weight = 1;
            _deliveryfee = 1;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        //Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress address_one = new DeliveryAddress("Edinburgh", "Queen Mary Street", 8);

            DeliveryAddress address_two = address_one;

            address_two.City = "London";

            Console.WriteLine(address_one.GetFullAddress());
            Console.WriteLine(address_two.GetFullAddress());
        }
    }
        

}
