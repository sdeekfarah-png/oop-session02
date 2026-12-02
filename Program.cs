namespace oopAssiment2Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             a) What is the difference between a class and a struct?
            //Class: A reference type. When we create an object, the variable stores a reference to that object.
            //Struct: A value type. When we assign a struct to another variable, a copy of its value is created

            b) Why are classes more suitable than structs for large applications?
            //Classes are more suitable for large applications because they support inheritance, polymorphism, and reference sharing. They are also easier to use when working with complex objects and relationships.
             */
            #endregion

            #region Q2
            /*
            //a) shipment is the parent class
            //b)ExpressShipment is the child class
            //c) class ExpressShipment inherite TrakingCode() from Shipment 
            //d)  inheritance in better bacause it promotes code reusability , reduce code dupplication ,and make code easy to modify and maintain
            */
            #endregion

            //1
            DeliveryCenter center = new DeliveryCenter();
            //2
            Console.Write("Enter Center Name: ");
            center.CenterName = Console.ReadLine();
            //3
            //StandardShipment standardShipment = new StandardShipment();
            //4
            //ExpressShipment expressShipment = new ExpressShipment();
            //5
            //InternationalShipment internationalShipment = new InternationalShipment();
            //6
            Console.WriteLine("Enter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(standardCity, standardStreet, standardBuildingNumber);

            StandardShipment standardShipment =
                new StandardShipment(standardTrackingCode, standardWeight,
                standardDescription, standardDeliveryFee, standardAddress);

            //7
            Console.WriteLine("Enter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuildingNumber);

            ExpressShipment expressShipment =
                new ExpressShipment(expressTrackingCode, expressWeight,
                expressDescription, expressDeliveryFee, expressAddress, extraFee);

            Console.WriteLine("Enter International Shipment Data");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuildingNumber);

            InternationalShipment internationalShipment =
                new InternationalShipment(internationalTrackingCode, internationalWeight,
                internationalDescription, internationalDeliveryFee, internationalAddress,
                destinationCountry, customsFee);
            //7
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);
            //8
            Console.Clear();
            center.PrintAllShipments();
            //9
            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();
            Shipment foundShipment = center[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine("Shipment Found!");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found!");
            }
            //10
            Console.Write("Enter Tracking Code to Remove: ");
            string trackingCodeToRemove = Console.ReadLine();
            bool isRemoved = center.RemoveShipment(trackingCodeToRemove);
            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully!");
            }
            else
            {
                Console.WriteLine("Shipment Not Found!");
            }
            //11
            Console.WriteLine("Remaining Shipments:");
            center.PrintAllShipments();
        }
    }
}
