
using C50_GSatTue_OOP03;
using C50_GSatTue_OOP03.Interfaces;
using C50_GSatTue_OOP03.Smart_Delivery_Management_System;
using System.Diagnostics.Contracts;

namespace C50_GSatTue_OOP04
    
{
    #region Part 01 — Theoretical Questions 
    #region Q1  Abstraction
    //a) What is Abstraction in Object-Oriented Programming?
    //it's hiding the complex implementation details and
    //exposing only what's necessary to use an object

    //b) Why is abstraction considered one of the four pillars of OOP?
    //because it addresses the most fundamental problem in software
    //managing complexity
    //It enables loose coupling

    #endregion

    #region Q2  Abstract Classes vs. Interfaces 
    //a)  What is the difference between an Abstract Class and an Interface? 
    //An abstract class is a partially built class. It can hold state,
    //implemented methods, and abstract methods.
    //It represents an "is-a" relationship and a
    //shared base for closely related classes.

    // An interface is a pure contract.
    // It declares what a class can do,
    // with no state of its own.
    // It represents a "can-do" capability that unrelated classes can share.

    //b)  When would you choose an Interface instead of an Abstract Class?
    //Choose an interface when you want to define what a class can do
    //without dictating what it is or how it's built.

    //c)  Can a class inherit from multiple abstract classes?
    //Can it implement multiple interfaces?

    //can inherit from only one abstract class, but can inherit from multible interfaces 

    #endregion
    #endregion
    internal class Program
    {
        //i had a proplem with the folders structure with my project so i couldn't run the project
        static void Main(string[] args)
        {
            //a,b,c
            StandardShipment s1 = new StandardShipment("SH001","MACBOOK",10.05m,25m,"Cairo","Nasr street",23);
            ExpressShipment s2 = new ExpressShipment("SH002", "Iphone", 20, 14, "Alex", "Khalid street", 10,12);
            InternationalShipment s3 = new InternationalShipment("SH003", "Samsung", 19.2m, 25, "London", "Free will", 17, "England", 277);
            //d,
            DeliveryCenter delivery = new DeliveryCenter("Main streem");
            delivery.AddShipment(s1);
            delivery.AddShipment(s2);
            delivery.AddShipment(s3);

            //e
            for (int i = 0; i < 3; i++)
            {
                delivery.PrintAllShipments();
            }
            //f
            delivery.PrintTrackingStatuses();
            //g
            delivery.printInsurance();
            //h
            ITrackable[] trackables = { s1, s2, s3 };
            foreach (ITrackable t in trackables)
                Console.WriteLine(t.GetTrackingStatus());
            //i
            DeliveryReport report = new DeliveryReport();
            IInsurable[] insurables = { s1, s2, s3 };
            foreach (IInsurable i in insurables)
                report.PrintInsurance(i);
        }
    }
}
