using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lec_2_Oop_Assigment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Theoritcal

            //Q1

            // a) diif between class and struct

            // class:  is a refrence type stored at heap , could hold a null value , used for complex data
            // default ctor always created unless the user defined when so the {compiler removes this parameter less ctor}
            // Support all pillers of OOP and support [inheritance , polymorphism , encapsulation , abstraction]
            // support the 6 access modifiers { public , private , internal , protected , priv protected , internal protected}

            // struct: is a value type , stored at the stack , could not hold null values , used for simple data {Rectangle  and width only}
            // default ctor is always created Hata law 3amlt aamlt ctor with parameters , unless you defined a {parameterless} ctor {compiler removes the generated one}
            // Doesnt support inheritance so access modifiers {public , internal , private}
            // support { encapsulation ,  abstraction , polymorphism}


            // b) why are classes suitable for large application

            // Because classes objects lives more than the struct one's plus it supports inheritance so it makes code more {readable , maintainable , reusable}

            //======================================================================

            // Q2



            /*
             public Class Shipment
           {
                   public string TrackingCode {get;set;}
           }

           public Class ExpressShipment : Shipment
           {
               public decimal ExtraFee {get;set;}
           }
            */



            // a) parent class is the {Shipment} Shipment{parent} <-- ExpressShipment {child}
            // b) child class is {ExpressShipment}
            // c) ExpressShipment has TrackingCode {inherited} , ExtraFee {his own attribute}
            // d) Because if there exists a fields that must to be in every class so rather than creating these fields
            // in every class we just make the shared fields in one class and the others inherits from it
            // this acheives {reusability , mentainabilty , readability} and repition in coding is the number one enemy for developers ;) 

            #endregion

            #region Part 02 Practical

            Shipment ship = new Shipment();

            #region Test

            //ship.TrackingCode = "123456789"; // Cannot setted outside class {read only} ./
            //Console.WriteLine(ship.TrackingCode); // runs

            //ExpressShipment expressShipment = new ExpressShipment(-1);
            //expressShipment.ExtraFee = -1;
            //Console.WriteLine(expressShipment.ExtraFee);

            //DeliveryCenter deliveryCenter = new DeliveryCenter("Main Center");

            #endregion


            string? centerName;
            do
            {
                Console.WriteLine("Enter Center Name: ");
                centerName = Console.ReadLine();

            } while (string.IsNullOrEmpty(centerName) || string.IsNullOrWhiteSpace(centerName));

            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);



            StandardShipment StandardShipment = ReadStandardShipments();
            deliveryCenter.AddShipment(StandardShipment);

            ExpressShipment expressShipment = ReadExpressShipments();
            deliveryCenter.AddShipment(expressShipment);

            //InterNationalShipment interNationalShipment = InterNationalShipments();
            //deliveryCenter.AddShipment(interNationalShipment);


            Console.WriteLine("==================");

            deliveryCenter.PrintAllShipments();



            // search
            Console.WriteLine("\nEnter a tracking code to search: ");
            string? searchCode = Console.ReadLine();

            Shipment found = deliveryCenter[searchCode];

            if (found != null)
            {  
                Console.WriteLine("Shipment Found!");
                found.PrintShipment();

            }
            else
               Console.WriteLine("Shipment Not Found!");


            











            //Remove
            Console.WriteLine("\nEnter a tracking code to remove: ");
            string? removeCode = Console.ReadLine();

            if( deliveryCenter.RemoveShipment(removeCode!))
                 Console.WriteLine("Shipment removed successfully.");
            else
                 Console.WriteLine("Shipment not found, nothing removed.");


            Console.WriteLine("==================================");
            
            Console.WriteLine($"Remaining Shipments: ");
            deliveryCenter.PrintAllShipments();







            #endregion


        }

        public static void ReadShipments
            ( out string? trackingCode, out string? description, out int weight,
            out decimal deliveryFee
            , out DeliveryAddress destination)
        {
            Console.WriteLine($"Enter Shipment  Tracking code: ");
             trackingCode = Console.ReadLine();

            Console.WriteLine($"Enter Shipment  Description: ");
             description = Console.ReadLine();

            Console.WriteLine($"Enter Shipment  Weight: ");
             weight = int.Parse(Console.ReadLine()!);

            Console.WriteLine($"Enter Shipment  DeliveryFee: ");
             deliveryFee = decimal.Parse(Console.ReadLine()!);

            Console.WriteLine($"Enter Shipment  City: ");
             string? city = Console.ReadLine();

            Console.WriteLine($"Enter Shipment  Street: ");
            string? street = Console.ReadLine();

            Console.WriteLine($"Enter Shipment  Building number: ");
             int bulidingNumber = int.Parse(Console.ReadLine()!);

             destination = new DeliveryAddress(city, street, bulidingNumber);




        }






        public static StandardShipment ReadStandardShipments()
        {
            Console.WriteLine("STANDARD SHIPMENT");
            Console.WriteLine("--------------------------------");

            ReadShipments(out string? trackingCode, out string? description
                        , out int weight, out decimal deliveryFee, 
                       out DeliveryAddress destination);


            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }

        public static ExpressShipment ReadExpressShipments()
        {


            Console.WriteLine("EXPRESS SHIPMENT");
            Console.WriteLine("--------------------------------");


            ReadShipments(out string? trackingCode, out string? description, out int weight, out decimal deliveryFee
                 , out DeliveryAddress destination);



            Console.WriteLine($"Enter Shipment  Extra fees: ");
            decimal extraFees = decimal.Parse(Console.ReadLine()!);

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFees);

        }

        public static InterNationalShipment  InterNationalShipments()
        {
            Console.WriteLine("INTERNATIONAL SHIPMENT");
            Console.WriteLine("--------------------------------");

            ReadShipments(out string? trackingCode, out string? description, out int weight, out decimal deliveryFee, out DeliveryAddress destination);



            string? destinationCountry;
            do
            {
                Console.WriteLine($"Enter Shipment  Destination Country: ");
                destinationCountry = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(destinationCountry));



            Console.WriteLine($"Enter Shipment  customsFee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            Console.WriteLine("-------------------------");

            return new InterNationalShipment(trackingCode, description, weight
                , deliveryFee, destination, destinationCountry, customsFee);
        }
    }
}
