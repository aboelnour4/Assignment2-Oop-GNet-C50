using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment2_Oop_GNet_C50
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Q1
            // A) What is the difference between a class and a struct?
            // --------------------------------------
            // Class A reference typeWhen we create an object the variable stores a reference to that object classes support inheritance
            // Struct A value type When we assign a struct to another variable a copy of its value is created Structs do not support inheritance from other structs or classes
            //b) Why are classes more suitable than structs for large applications?
            //------------------------------------------
            // b) Why are classes more suitable than structs for large applications?
            // because they support inheritance polymorphism and code reusability they also make it easier to organize and manage complex data and relationships between objects
            #endregion

            #region Q2

          
          //a) Which class is the parent class?

           //Shipment is the parent class

           //b) Which class is the child class?

           //ExpressShipment is the child class

           //c) What members are inherited by ExpressShipment?

           //expressShipment inherits the trackingcode property from the shipment class

           //d) Why is inheritance better than duplicating the same code in multiple classes?
 
           //inheritance promotes code reusability reduces code duplication and makes the code easier to maintain and modify


                #endregion










        }
    }
}
