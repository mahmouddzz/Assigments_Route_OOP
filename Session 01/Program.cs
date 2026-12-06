using Assigments_Route_OOP.Session_01;
using System.Globalization;

namespace Assigments_Route_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Smart Delivery Management System 

            #region Part 01 Question 01


            // a) When a DeliveryAddress variable struct is copied into another variable a copy of its values is created because a struct is a Value Type.

            // If the copied variable is modified the changes affect only the copy and do not affect the original variable Each variable has its own independent copy of the data.

            //-----------------------------------------------------------------------------------------------

            //B) The reference is copied not a new copy of the object is created
            #endregion

            #region Part 01 Question 02

            // A) 1_ Public fields , 2_ No data validation , 3_ Lack of data protection ;

            // B) Private fields protect data from direct access, while public properties allow controlled access, data validation, and modification using get and set.
            #endregion



            // 1. Create Delivery Center
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            // 2. Read Shipment Data
            Console.WriteLine("Enter Shipment 1 Data");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            // 3. Create Address and Shipment
            DeliveryAddress address = new DeliveryAddress(
                street, city, buildingNumber
            );

            Shipment shipment = new Shipment(
                trackingCode, description, weight, deliveryFee, address
            );

            // 4. Add Shipment
            bool added = deliveryCenter.AddShipment(shipment);

            if (added)
                Console.WriteLine("\nShipment added successfully.");

            // 5. Print Shipment using Integer Indexer
            Console.WriteLine("\n--- All Shipments");

            Shipment currentShipment = deliveryCenter[0];

            Console.WriteLine("--- Tracking Code:");
            Console.WriteLine($"{currentShipment.TrackingCode} Description: {currentShipment.Description}");
            Console.WriteLine($"Weight: {currentShipment.Weight} KG");
            Console.WriteLine($"Delivery Fee: {currentShipment.DeliveryFee} EGP");
            Console.WriteLine($"Destination: {currentShipment.Destination.BuildingNumber} {currentShipment.Destination.Street}, {currentShipment.Destination.City}");
            Console.WriteLine($"Estimated Cost: {currentShipment.EstimatedCost} EGP");

            // 6. Search using String Indexer
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = deliveryCenter[searchCode];

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 7. Struct Copy Test
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Tahrir Street", "Cairo", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.BuildingNumber} {originalAddress.Street}, {originalAddress.City}"
            );

            Console.WriteLine(
                $"Copied Address: {copiedAddress.BuildingNumber} {copiedAddress.Street}, {copiedAddress.City}"
            );
        }
    }


}
    