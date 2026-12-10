using System;
namespace Task_05
{
    #region Question 1 

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    #endregion

    #region Question 2 

    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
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

    #endregion

        #region Question 3 

        // First Constructor
        public Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode;
            }
            else
            {
                _trackingCode = "Unknown";
            }

            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = default;
        }

        // Second Constructor
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode;
            }
            else
            {
                _trackingCode = "Unknown";
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                _description = description;
            }
            else
            {
                _description = "Unknown";
            }

            if (weight > 0)
            {
                _weight = weight;
            }
            else
            {
                _weight = 1;
            }

            if (deliveryFee > 0)
            {
                _deliveryFee = deliveryFee;
            }
            else
            {
                _deliveryFee = 50;
            }

            Destination = destination;
        }

        #endregion

        #region Question 4 

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    #endregion

    #region Question 5 

    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        // Integer Indexer

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        // String Indexer

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment.TrackingCode == trackingCode)
                        return shipment;
                }

                return default;
            }
        }

        // AddShipment Method

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }

    #endregion

    #region Question 6 - Main

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create DeliveryCenter

            DeliveryCenter center = new DeliveryCenter();

            // Read Data for Three Shipments

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine()!;

                Console.Write("Description: ");
                string description = Console.ReadLine()!;

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City: ");
                string city = Console.ReadLine()!;

                Console.Write("Street: ");
                string street = Console.ReadLine()!;

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine()!);

                // Create DeliveryAddress

                DeliveryAddress address = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );

                // Create Shipment

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );

                // Add Shipment

                bool added = center.AddShipment(shipment);

                if (added)
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            // Print All Shipments Using Integer Indexer:

            Console.WriteLine(" All Shipments ");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" Shipment {i + 1}:");
                center[i].PrintShipment();
            }

            // Search by Using String Indexer :

            Console.Write(" Enter a tracking code to search: ");
            string searchCode = Console.ReadLine()!;

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine(" Shipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Demonstrate Struct Copy : 

            Console.WriteLine(" Struct Copy Test ");

            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo",
                "Tahrir Street",
                15
            );

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Giza";
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.GetFullAddress()}"
            );

            Console.WriteLine(
                $"Copied Address: {copiedAddress.GetFullAddress()}"
            );
        }
    }

    #endregion
}
