using Assignment_01_OOP_C50;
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


            //  -----------------------------------------------------------------------------------------------------
            #region part2 



            Console.Write("Enter Center Name ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.Write("Tracking Code ");
            string code1 = Console.ReadLine() ?? "";

            Console.Write("Description ");
            string desc1 = Console.ReadLine() ?? "";

            Console.Write("Weight ");
            decimal weight1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee ");
            decimal fee1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City ");
            string city1 = Console.ReadLine() ?? "";

            Console.Write("Street ");
            string street1 = Console.ReadLine() ?? "";

            Console.Write("Building Number ");
            int building1 = Convert.ToInt32(Console.ReadLine());

            DeliveryAddress address1 =
                new DeliveryAddress(city1, street1, building1);

            StandardShipment standard = new StandardShipment(
                code1, desc1, weight1, fee1, address1
            );


            Console.Write("Tracking Code ");
            string code2 = Console.ReadLine() ?? "";

            Console.Write("Description ");
            string desc2 = Console.ReadLine() ?? "";

            Console.Write("Weight ");
            decimal weight2 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee ");
            decimal fee2 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City ");
            string city2 = Console.ReadLine() ?? "";

            Console.Write("Street ");
            string street2 = Console.ReadLine() ?? "";

            Console.Write("Building Number ");
            int building2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Extra Fee ");
            decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address2 =
                new DeliveryAddress(city2, street2, building2);

            ExpressShipment express = new ExpressShipment(
                code2, desc2, weight2, fee2, address2, extraFee
            );

            

            Console.Write("Tracking Code ");
            string code3 = Console.ReadLine() ?? "";

            Console.Write("Description ");
            string desc3 = Console.ReadLine() ?? "";

            Console.Write("Weight ");
            decimal weight3 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee ");
            decimal fee3 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City ");
            string city3 = Console.ReadLine() ?? "";

            Console.Write("Street ");
            string street3 = Console.ReadLine() ?? "";

            Console.Write("Building Number ");
            int building3 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Destination Country ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee ");
            decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address3 =
                new DeliveryAddress(city3, street3, building3);

            InternationalShipment international =
                new InternationalShipment(
                    code3,
                    desc3,
                    weight3,
                    fee3,
                    address3,
                    country,
                    customsFee
                );

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            Console.Write("  Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine(" Shipment Found");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found ");
            }

            Console.Write(" Enter Tracking Code to Remove ");
            string removeCode = Console.ReadLine() ?? "";

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment Removed Successfully");
            else
                Console.WriteLine("Shipment not found ");


            center.PrintAllShipments();

            Console.ReadKey();





        }
    }
}
    #endregion