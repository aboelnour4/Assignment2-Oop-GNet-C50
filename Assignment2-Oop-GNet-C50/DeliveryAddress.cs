using System;
using System.Collections.Generic;
using System.Text;


namespace Assignment_01_OOP_C50
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, Building {BuildingNumber}";
        }
    }
}
