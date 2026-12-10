using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        #region
        //Q1.Part 01 : Theoretical Questions



        //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        //DeliveryAddress Is a Struct is a value type, so when a DeliveryAddress variable is copied into another variable,
        //a new copy of the data is created. If the copy is modified,
        //it does not affect the original variable. Each variable holds its own separate copy of the data.


        //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
        // Customer is a class is a reference type, so when a Customer variable is copied into another variable,
        //both variables point to the same object in memory. If one variable modifies the object,
        //the changes are visible through the other variable as well.
        #endregion


        #region
        //Q2.Part 01 : Theoretical Questions

        //a) 
        //1- No Data Validation: Any external code can assign invalid  values directly to the fields
        //(for example, setting Weight = -10.5, DeliveryFee = -50m, or Description = null).
        //2. No Access Control: All fields can be freely read and changed by external code; you cannot make a field read-only.
        //3. Hard to Update: If you change how a field is stored or calculated later,
        //it can break other parts of the program that use it directly.

        //b)
        //1. Checks Data (Validation): The set block in a property lets you reject invalid values (like negative numbers).
        //2. Controls Access: You can make data read - only for outside code(using get only or private set) so it cannot be changed by mistake.
        //3. Protects Internal Code: Private fields hide the actual data,
        //allowing you to safely add logic(like calculating the fee automatically) without breaking external code.

        //public struct Shipment
        //{
        //    private double _weight;
        //    private decimal _deliveryFee;

        //    public string Description { get; set; }

        //    public double Weight
        //    {
        //        get { return _weight; }
        //        set
        //        {
        //            if (value > 0) _weight = value; // Prevents negative weight
        //        }
        //    }

        //    public decimal DeliveryFee
        //    {
        //        get { return _deliveryFee; } // Read-only for outside code
        //    }
        //}


        #endregion
        #region
        //Part 02 : Practical
        //Smart Delivery Management System
        //User Story: You are building a simple Smart Delivery Management System for a delivery company.The system
        //man-ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that
        //reads data from the user and prints shipment information.
        //What you need to build :
        //1. Create a DeliveryAddress struct with :
        //• City of type string.
        //• Street of type string.
        //• BuildingNumber of type int.
        //• A constructor that initializes all fields.
        //• A GetFullAddress() method that returns the complete address as one string.
        //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
        //the original did not change.

        //static void Main(string[] args)
        //{
        //// Read data from the user
        //Console.Write("Enter City: ");
        //string city = Console.ReadLine();

        //Console.Write("Enter Street: ");
        //string street = Console.ReadLine();

        //Console.Write("Enter Building Number: ");
        //int buildingNumber = int.Parse(Console.ReadLine());

        //// Create the original DeliveryAddress value
        //DeliveryAddress originalAddress = new DeliveryAddress(city, street, buildingNumber);


        //// Copy it into a second variable (creates an independent copy because struct is a value type)
        //DeliveryAddress copiedAddress = originalAddress;

        //// Modify the copy
        //copiedAddress.City = "Jeddah";
        //copiedAddress.Street = "King fahd Street";
        //copiedAddress.BuildingNumber = 999;

        //// Print both values to prove the original did not change
        //Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
        //Console.WriteLine("Copied Address:   " + copiedAddress.GetFullAddress());
        //}
        #endregion

        #region
        //2.Ceate a Shipment struct
        //  The struct should contain the following private fields:
        //● TrackingCode
        //● Description
        //● Weight
        //● DeliveryFee
        //It should also contain a public property:
        //● Destination(DeliveryAddress)
        //Apply proper encapsulation using public properties with the following validation rules:
        //● TrackingCode cannot be null, empty, or whitespace.
        //● Description cannot be null, empty, or whitespace.
        //● Weight must be greater than 0.
        //● DeliveryFee must be greater than 0.
        //● If an invalid value is assigned, keep the previous valid value.
        //Add the following properties:
        //● TrackingCode: read-only from outside the struct.
        //● Description: read/write property with validation.
        //● Weight: read/write property with validation.
        //● DeliveryFee: public getter and private setter.
        //● Destination: public read/write property.
        //● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
        //The EstimatedCost value must be calculated when requested and must not be stored in a separate field

        //static void Main(string[] args)
        //{
        //    DeliveryAddress address = new DeliveryAddress("Dhahran", "King Fahd Street", 42);
        //    Shipment shipment = new Shipment("TRK-101", "Electronics Box", 3.5, 20.0m, address);

        //    // Test valid and invalid updates
        //    shipment.Weight = -10; // Invalid: keeps previous valid value (3.5)
        //    shipment.Description = "   "; // Invalid: keeps previous valid value ("Electronics Box")

        //    Console.WriteLine($"Tracking Code:  {shipment.TrackingCode}");
        //    Console.WriteLine($"Description:    {shipment.Description}");
        //    Console.WriteLine($"Weight:         {shipment.Weight} kg");
        //    Console.WriteLine($"Delivery Fee:   {shipment.DeliveryFee} SAR");
        //    Console.WriteLine($"Estimated Cost: {shipment.EstimatedCost} SAR");
        //    Console.WriteLine($"Destination:    {shipment.Destination.GetFullAddress()}");
        //}
        #endregion


        #region
        //Q2.2. Add constructor overloading to Shipment:
        //• The first constructor receives only trackingCode.
        //• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
        //default destination.
        //• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
        //• Each constructor must initialize the object with valid data.

        #endregion
        #region
        //Q2.3. Add the following methods to Shipment:
        //• UpdateDeliveryFee(decimal newFee) : updates the fee only when newFee is greater than 0.
        //• PrintShipment() : prints all shipment information, including the estimated cost.
        //static void Main(string[] args)
        //{
        //    DeliveryAddress address = new DeliveryAddress("Dhahran", "King Fahd Street", 42);
        //    Shipment shipment = new Shipment("TRK-101", "Electronics Box", 3.5, 20.0m, address);

        //    shipment.UpdateDeliveryFee(-.5m);

        //    shipment.PrintShipment();
        //}

        #endregion

        #region
        //5. Create a DeliveryCenter struct
        //        Note: For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
        //learning Classes and Inheritance, you will refactor it into a class.
        //The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
        //Add an integer indexer:
        //● Returns the shipment at the given position.
        //● Allows replacing a shipment.
        //● If the index is invalid, the getter returns default.
        //● If the index is invalid while setting, do nothing.
        //Add a string indexer:
        //● Returns the first shipment with the matching tracking code.
        //● Returns default if no matching shipment is found.
        //Add Method named AddShipment:
        //● Adds the shipment to the first available position.
        //● Returns true if the shipment was added successfully.
        //● Returns false if the delivery center is full
        #endregion
        #region
        //Q6.In Main, build a Console Application that does the following:

        static void Main(string[] args)
        {
            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b) & c) Read data for three shipments, create each Shipment, and add it to DeliveryCenter
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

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

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("\nShipment added successfully.\n");
                }
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine("---------------------");
            }

            // e) Ask the user to enter a tracking code
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            // f) Search for the shipment using the string indexer
            Shipment foundShipment = center[searchCode];

            // g) Print the shipment if found; otherwise print: Shipment not found.
            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) Demonstrate the DeliveryAddress struct copy behavior
            Console.WriteLine("\n--- DeliveryAddress Copy Behavior ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Alexandria";
            copiedAddress.BuildingNumber = 99;

            Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
            Console.WriteLine("Copied Address:   " + copiedAddress.GetFullAddress());
        }
        #endregion
    }

}

