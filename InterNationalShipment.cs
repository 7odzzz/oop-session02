using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_2_Oop_Assigment
{
    internal class InterNationalShipment : Shipment // no error cause default ctor created
    {


		#region Fields

		private string? destinationCountry;
		private decimal customsFee;

       

        #endregion


        #region PROPERTIES

        public string? DestinationCountry

		{
			get { return destinationCountry; }
			
			set
			{

				if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
					return;

				destinationCountry = value;
			}
		}


		public decimal CustomsFee
		{
			get { return customsFee; }
			
			//mrinfuv
			set 
			{
				if (customsFee < 0)
					return;
				
				customsFee = value;
			}
		}

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }
        #endregion


        #region CTOR

        public InterNationalShipment(string? destinationCountry)
        {
            DestinationCountry = destinationCountry;

        }
        public InterNationalShipment(string? trackingCode, string? description
			, decimal weight, decimal deliveryFee, DeliveryAddress destination , string? destinationCountry , decimal customsFee)
			
					: base(trackingCode, description, weight, deliveryFee, destination)
        {
			DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion


        #region Methods

        public override void PrintShipment()
		{
			base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
		#endregion




	}
}
