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
            Console.WriteLine();
        }
    }
}
