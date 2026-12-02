using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_2_Oop_Assigment

{
    //ERROR : because the child default ctor automatically
    //chains on the parent default ctor but the parent has no default now 
    internal class StandardShipment : Shipment
    {
        #region CTOR
        public StandardShipment(string? trackingCode, string? description
           , decimal weight, decimal deliveryFee, DeliveryAddress destination)
                                                                               : base(trackingCode, description, weight, deliveryFee, destination)
        {
            
        }



        #endregion

        public override string ToString()
        {
            return $"Tracking Code: {TrackingCode} -- Description: {Description} -- Weight: {Weight} -- Delivery Fee: {DeliveryFee} -- Destination: {Destination.GetFullAddress()}" ;
        }
    }

}