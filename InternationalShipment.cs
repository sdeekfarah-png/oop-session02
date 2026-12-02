using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class InternationalShipment:Shipment
    {
        private string _destinationCountry;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
               
            }
        }
        private decimal _customsFee;

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
                
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) +CustomsFee;
            }
        }

        public InternationalShipment(
    string TrackingCode,
    decimal Weight,
    string Description,
    decimal DeliveryFee,
    DeliveryAddress Destination,
    string DestinationCountry,
    decimal CustomsFee)
    : base(TrackingCode, Weight, Description, DeliveryFee, Destination)
        {
            this.DestinationCountry = DestinationCountry;
            this.CustomsFee = CustomsFee;
        }
    }
}
