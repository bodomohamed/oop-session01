namespace Assignment5;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part01
        #region Q01
        //No effect on the original
        //changes the original
        #endregion
        #region Q02
        //Lack of data validation: Because Description, Weight, and DeliveryFee are public fields
        // wroung syntax
        //Validation and guardrails: private backing fields hide the raw data, while public property set accessors can validate incoming values
        #endregion
        #endregion

        #region Part02
        DeliveryCenter center = new DeliveryCenter();

        
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter Shipment {i + 1} Data");

            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int buildingNumber = Convert.ToInt32(Console.ReadLine());

            DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (center.AddShipment(shipment))
                Console.WriteLine("\nShipment added successfully.");
            else
                Console.WriteLine("\nDelivery Center is full.");
        }

        
        Console.WriteLine("\n--- All Shipments");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine();
            center[i].PrintShipment();
        }

        
        Console.Write("\nEnter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? "";

        Shipment foundShipment = center[searchCode];

        if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
        {
            Console.WriteLine(
                $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}"
            );
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        
        Console.WriteLine("\n--- Struct Copy Test");

        DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.BuildingNumber = 20;
        copiedAddress.Street = "Makram Ebeid Street";

        Console.WriteLine("Original Address: " +
            originalAddress.GetFullAddress());

        Console.WriteLine("Copied Address: " +
            copiedAddress.GetFullAddress());
    
        #endregion
        

}
}
