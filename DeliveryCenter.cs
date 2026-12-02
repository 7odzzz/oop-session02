using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_2_Oop_Assigment
{
    internal class DeliveryCenter
    {
        #region Fields
        private string? CenterName { get ; set; }
        private Shipment[]? shipments;
        #endregion


        #region CTOR


        public DeliveryCenter (string? centerName) // every center name has his own shipments
        {
            CenterName = centerName;
            shipments = new Shipment[20];

        }


        #endregion





        #region Indexers
        public Shipment this[int index]
        {
            get
            {
                //return shipments[index];
                if (index < 0 || index >= shipments.Length)
                    return default;
                return shipments[index];
            }

            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;
                shipments[index] = value;

            }


        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];

                }
                return default;
            }
        }

        #endregion



        #region Methods
        public bool AddShipment(Shipment shipment)
        {
           

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false; //center is full

        }


        public bool RemoveShipment (string trackingCode) 
        {

           
            for(int i = 0; i< shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] =  null! ; // restore to defaults , empty the slot
                    return true;
                }


            }
                return false; //shipment not found
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"========== {CenterName} Shipments ==========");

            bool isEmpty = true;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                    continue; // skip empty slots

                shipments[i].PrintShipment(); //  runs the child's version
                Console.WriteLine("--------------------------------");
                
                isEmpty = false;
            }

            if (isEmpty)
                Console.WriteLine("No shipments in this center.");
        }
    }

        #endregion
    }

