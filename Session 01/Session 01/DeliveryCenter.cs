using System;
using System.Collections.Generic;
using System.Text;

namespace Assigments_Route_OOP.Session_01
{
    internal struct DeliveryCenter  // Next assignment change to class
    {
        
            private Shipment[] shipments;

            public DeliveryCenter()
            {
                shipments = new Shipment[10];
            }

            // Integer Indexer
            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        return shipments[index];
                    }

                    return default;
                }
                set
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        shipments[index] = value;
                    }
                }
            }

            
            public Shipment this[string trackingCode]
            {
                get
                {
                    foreach (Shipment shipment in shipments)
                    {
                        if (shipment.TrackingCode == trackingCode)
                        {
                            return shipment;
                        }
                    }

                    return default;
                }
            }

            // AddShipment Method
            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
        
    }
}
