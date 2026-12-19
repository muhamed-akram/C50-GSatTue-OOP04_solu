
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
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
