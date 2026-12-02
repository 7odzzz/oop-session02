using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_2_Oop_Assigment
{
    internal struct DeliveryAddress
    {

        #region Fields/Prop

        public string? City { get; set; }
        public string? Street { get; set; }
        public int BuildingNumber { get; set; }

        #endregion

        #region ctor

        public DeliveryAddress(string? city, string? street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        #endregion


        #region methods
        public string GetFullAddress()
        {
            return $"City: {City} -- Street: {Street} -- BuildingName:  {BuildingNumber}";
        }

        #endregion      
    }
}
