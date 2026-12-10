using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;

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

        public struct Shipment
        {
            private double _weight;
            private decimal _deliveryFee;

            public string Description { get; set; }

            public double Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0) _weight = value; // Prevents negative weight
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; } // Read-only for outside code
            }
        }


        #endregion

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Hello, World!");
        //}
    }
}
