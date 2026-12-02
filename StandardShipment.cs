using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class StandardShipment: Shipment
    {
        public StandardShipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination) :base(TrackingCode , Weight,Description,DeliveryFee,Destination)
        { }
    }
}
