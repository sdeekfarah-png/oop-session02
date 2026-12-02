using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class Shipment
    {
        
       
        private string _description;

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }
        private decimal _weight;

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }

            }
        }
        private decimal _deliveryFee;

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }

            }
        }

        private string _trackingCode;
        public string TrackingCode
        {
            get { return _trackingCode; }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }
       

        public Shipment(string TrackingCode)
        {
            _trackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination)
        {
            _trackingCode = TrackingCode;

            this.Weight = Weight;
            this.Description = Description;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }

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
}
