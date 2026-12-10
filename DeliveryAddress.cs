using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP01
{
    internal struct DeliveryAddress
    {
        public string City { set; get; }
        public string Street { set; get; }
        public int BuildingNumber { set; get; }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
      
        public string GetFullAddress()
        {
            return $"Building {BuildingNumber}, {Street}, {City}";
        }
    }
}
