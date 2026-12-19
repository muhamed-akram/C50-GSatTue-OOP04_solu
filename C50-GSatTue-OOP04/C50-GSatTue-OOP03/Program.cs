using C50_GSatTue_OOP03.Smart_Delivery_Management_System;

namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        #region Part 01 — Theoretical Questions 
        #region Question 01
        //a)  What is the difference between Method Overloading and Method Overriding? 
        //Overloading: same method name, different parameters,
        //resolved at compile time.
        //Overriding: a derived class redefines a virtual base method with the same signature,
        //resolved at run time.

        //b)  What is the difference between Static Binding and Dynamic Binding? 
        //Static: the compiler picks the method based on the declared type.
        //Dynamic: the method is picked at run time based on the object's
        //actual type (virtual/override).
        #endregion

        #region Question 02
        //a)  What is the purpose of the sealed keyword when applied to a class? 
        //It prevents other classes from inheriting from it.

        //b) What is the difference between a sealed class and a sealed method?
        //A sealed class cannot be inherited. A sealed method cannot be overridden further,
        //but its class can still be inherited.

        //c) Can a sealed method be overridden? Why? 
        //No. sealed stops the overriding chain, so trying to override it is a compile error.

        #endregion
        #endregion
        static void Main(string[] args)
        {
            const string line = "==========================================";

            // a, b, c
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir St", 10);

            // d, e, f
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address, "Germany", 100);

            // g
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h
            Console.WriteLine(line);
            Console.WriteLine("Delivery Center");
            Console.WriteLine(line);
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine("------------------------------------------");
            center.PrintAllShipments();

            // i
            Console.WriteLine(line);
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            // j
            Console.WriteLine(line);
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.weight_update(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.weight_update(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            // k
            Console.WriteLine(line);
            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }

            // l
            // Sealed class: no class can inherit from CompletedShipment.
            CompletedShipment completed = new CompletedShipment("SH004", "Books", 4, 50, address);
            completed.PrintShipment();

            // Sealed method: GenerateCustomsReport can't be overridden after PriorityInternationalShipment.
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 1, 150, address, "France", 90);
            priority.GenerateCustomsReport();

            Console.WriteLine(line);
        }
    }
}
