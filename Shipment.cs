using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        // TrackingCode: Read Only
        public string TrackingCode
        {
            get { return trackingCode; }
        }

        // Description: Read / Write with validation
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        // Weight: Read / Write with validation
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        // DeliveryFee: Public Getter, Private Setter
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        // Calculated Property
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)? "Unknown" : trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)? "Unknown" : trackingCode;

            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = default;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Print Shipment
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
