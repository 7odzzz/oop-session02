using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lec_2_Oop_Assigment
{
    internal class Shipment
    {

        #region Fields

        private string? trackingCode ;
        private string?  description ;
        private decimal weight ;
        private decimal deliveryFee;

        #endregion


        #region Properties

        public DeliveryAddress Destination { get; set; } // CLR created an attribute in dll file {backend}

        public string? TrackingCode // can holds null
        {
            get // runs when retreives value
            { 
                return trackingCode; 
            }
           
            private set // runs when a value is setted
            {
                if(string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)) // empty = "" whitespace = "   "
                {
                    return;
                }
                trackingCode = value;
            }
        }

        public string? Description
        {
            get 
            {
                return description;
            }

            set
            {
                if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value)) 
                {
                    return;
                }
                description = value;
            }
        }

        public decimal Weight 
        {
            get
            {
                return weight;
            }
            set 
            {
                if (value < 0)
                    return;
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value < 0)
                    return;
                deliveryFee = value;
            }
        }

        public virtual decimal EstimatedCost  // Computed prop {virtual} to override
        { 
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion


        #region CTOR

        public Shipment()
        { }
        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress(); //default address
        }

        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        #endregion

        #region Mehtods
        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee > 0 ? newFee : DeliveryFee;

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

        }

        #endregion
    }
}
