using Assigments_Route_OOP.Session_01;
using Session_01.Session_01;
using System.Globalization;

namespace Assigments_Route_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            // 1. Read Standard Shipment Data
            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress = new DeliveryAddress(
                standardStreet,
                standardCity,
                standardBuilding);

            StandardShipment standardShipment = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                standardAddress);

            // 2. Read Express Shipment Data
            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            DeliveryAddress expressAddress = new DeliveryAddress(
                expressStreet,
                expressCity,
                expressBuilding);

            ExpressShipment expressShipment = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                expressAddress,
                extraFee);

            // 3. Read International Shipment Data
            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            DeliveryAddress internationalAddress = new DeliveryAddress(
                internationalStreet,
                internationalCity,
                internationalBuilding);

            InternationalShipment internationalShipment = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalFee,
                internationalAddress,
                destinationCountry,
                customsFee);

            // 4. Add Shipments to DeliveryCenter
            center.AddShipment(standardShipment);
            Console.WriteLine("Shipment Added Successfully.");

            center.AddShipment(expressShipment);
            Console.WriteLine("Shipment Added Successfully.");

            center.AddShipment(internationalShipment);
            Console.WriteLine("Shipment Added Successfully.");

            // 5. Print Center Header & All Shipments
            Console.WriteLine("===========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("===========================================");
            center.PrintAllShipments();

            // 6. Search for a Shipment Using String Indexer
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // 7. Remove a Shipment
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool isRemoved = center.RemoveShipment(removeCode);

            if (isRemoved)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // 8. Print Remaining Shipments
            Console.WriteLine("===========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("===========================================");
            center.PrintAllShipments();
        }
    }
}