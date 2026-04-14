using Assignment04.MovieTicketSystem;

namespace Assignment06OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region Question01
            /* abstraction in OOP is by hiding the internal logic and complex 
             * implementation while only showing the essential features ,
             * abstraction is what an object does and not how it does it , 
             * encapsulation is how data is protected 
             * the abstraction is hiding the complexity of implementation while the 
             * encapsulation is hiding the internal state / data */


            #endregion

            #region Question02
            /* the abstract class is a class that have all features of the construct 
             * class and as well as an abstract method that can be not implemented inside 
             * the class so the difference between interface and abstract class 
             * is like the diff betweeen interface and construct classes which are : 
             * a class can inherit from only one abstract class but can implement 
             * multiple interfaces , abstract class can have fields but interface can not 
             * only can have the method signature and for C# 8 it can have default 
             * implementation
             * interface does not have fields or properties 
             * interface can not define an Is-A relationship */


            #endregion

            #region Question03

            /* a) i can not because appliance is an abstract class so no objects 
             * can be made from it  */

            /* b) - PowerConsumption is an abstract method that will be implemented 
             *   for any class inherit from the abstract class appliance,
             *   
             *   - the virtual function has a default implementation but it is virtual 
             *   because some appliances may overrude it 
             *   
             *   
             *  -  the concrete method Label() is concrete because it will be general 
             *   for all appliances which means all objects or classes from 
             *   appliances will share the same logic of this Label();

             c) yes it can be called and it  will return the default "standby" because 
            the class Toaster didnt override it */


            #endregion

            #region Question04
            /* a) Partial Class is for splitting  class definition 
             * over multiple files , for organizing large classes 
             * 
             * 
             * b) partial method is when i put a signature of a method in partial class
             * and the implementation in the other part of the partial class ,
             *  if the signature is deleted i can not implement it it will not compiled 
             *  because the classes are partial which means they are likely one class 
             *  so if i make a partial method implementation there must be 
             *  a partial method signature. */

            #endregion
            #region MovieTicket


            //Ticket t = new Ticket("inception",200m);


            #endregion


        }
    }
}
