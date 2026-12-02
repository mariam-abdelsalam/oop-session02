using System;

namespace SmartDelivery
{
    internal class Program
    {
        // ====== دوال مساعدة لقراءة المدخلات مع إعادة المحاولة لو المدخل غلط ======

        // قراءة نص غير فاضي
        static string ReadText(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Value cannot be empty, try again.");
            }
        }

        // قراءة رقم decimal لا يقل عن min
        static decimal ReadDecimal(string label, decimal min, bool allowEqual)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal value) &&
                    (allowEqual ? value >= min : value > min))
                    return value;
                Console.WriteLine("Invalid number, try again.");
            }
        }

        // قراءة العنوان (الشارع والمدينة) وإرجاعه كـ struct
        static DeliveryAddress ReadAddress()
        {
            string street = ReadText("Street");
            string city = ReadText("City");
            return new DeliveryAddress(street, city);
        }

        static void Main(string[] args)
        {
            // 1 + 2) إنشاء المركز وقراءة اسمه
            Console.WriteLine("Enter Delivery Center Name:");
            DeliveryCenter center = new DeliveryCenter(ReadText("Name"));

            // 3 + 6) Standard Shipment وقراءة بياناتها
            Console.WriteLine("\n--- Standard Shipment ---");
            StandardShipment standard = new StandardShipment(
                ReadText("Tracking Code"),
                ReadText("Description"),
                ReadDecimal("Weight", 0, false),
                ReadDecimal("Delivery Fee", 0, true),
                ReadAddress());

            // 4 + 6) Express Shipment وقراءة بياناتها
            Console.WriteLine("\n--- Express Shipment ---");
            ExpressShipment express = new ExpressShipment(
                ReadText("Tracking Code"),
                ReadText("Description"),
                ReadDecimal("Weight", 0, false),
                ReadDecimal("Delivery Fee", 0, true),
                ReadAddress(),
                ReadDecimal("Extra Fee", 0, true));

            // 5 + 6) International Shipment وقراءة بياناتها
            Console.WriteLine("\n--- International Shipment ---");
            InternationalShipment international = new InternationalShipment(
                ReadText("Tracking Code"),
                ReadText("Description"),
                ReadDecimal("Weight", 0, false),
                ReadDecimal("Delivery Fee", 0, true),
                ReadAddress(),
                ReadText("Destination Country"),
                ReadDecimal("Customs Fee", 0, true));

            // 7) إضافة الشحنات للمركز (كلها من نوع Shipment عن طريق الوراثة)
            Console.WriteLine();
            Console.WriteLine(center.AddShipment(standard) ? "Shipment Added Successfully." : "Failed to add shipment.");
            Console.WriteLine(center.AddShipment(express) ? "Shipment Added Successfully." : "Failed to add shipment.");
            Console.WriteLine(center.AddShipment(international) ? "Shipment Added Successfully." : "Failed to add shipment.");

            // 8) طباعة كل الشحنات
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();

            // 9) البحث بكود التتبع باستخدام الـ Indexer
            Console.WriteLine();
            string searchCode = ReadText("Enter Tracking Code to Search");
            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine();
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 10) حذف شحنة بكود التتبع
            Console.WriteLine();
            string removeCode = ReadText("Enter Tracking Code to Remove");
            Console.WriteLine(center.RemoveShipment(removeCode)
                ? "Shipment Removed Successfully."
                : "Shipment not found.");

            // 11) طباعة الشحنات المتبقية
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();
        }
    }
}
