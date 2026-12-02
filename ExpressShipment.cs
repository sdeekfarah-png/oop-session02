using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class ExpressShipment: Shipment
    {
        private decimal _ExtraFee;
        public decimal ExtraFee
        {
            set
            {
                if(value >=0) 
                    _ExtraFee = value;
            }

            get { return _ExtraFee; }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination ,decimal _ExtraFee) : base(TrackingCode, Weight, Description, DeliveryFee, Destination)
        {
            this.ExtraFee = _ExtraFee;
        }


    }
}
