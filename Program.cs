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
        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Hello, World!");
        //}
    }
}
