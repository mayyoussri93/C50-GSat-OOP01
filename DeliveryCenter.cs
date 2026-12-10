using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP01
{
    internal struct DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
            _count = 0;
        }

        public Shipment this[int i]
        {
            get
            {
                if (_shipments != null && i >= 0 && i < _count)
                {
                    return _shipments[i];
                }
                return default;
            }
            set
            {
                if (_shipments != null && i >= 0 && i < _count)
                {
                    _shipments[i] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
                _shipments = new Shipment[10];

            if (_count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;
                return true;
            }

            return false; 
        }
    }
}
