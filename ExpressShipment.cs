using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_2_Oop_Assigment
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
        
        
        
        #region PROPERTIES
        public decimal ExtraFee
        {
            get
            { return extraFee; }

            set
            {
                if (value < 0)
                    return;

                extraFee = value;

            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        #endregion




        #region CTOR
        public ExpressShipment(string? trackingCode, string? description
          , decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                                                                        : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;

        }
        #endregion


        #region Methods
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee:{ExtraFee}");
        }

        #endregion




    }




    

   



}

