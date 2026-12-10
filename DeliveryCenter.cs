using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP01
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[10];
        private int _count = 0;

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                {
                    return _shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < _count)
                {
                    _shipments[index] = value;
                }
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment != null && _count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;
                return true;
            }
            return false;
        }
    }
