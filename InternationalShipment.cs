using System;

namespace SmartDelivery
{
    // شحنة دولية: بترث من Shipment وبتضيف الدولة ورسوم الجمارك
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        // الدولة: ممنوع null أو فاضي أو مسافات
        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty.");
                _destinationCountry = value;
            }
        }

        // رسوم الجمارك: لازم >= 0
        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        // Constructor Chaining: base(...) للأب، وبعدها نهيّئ الـ Properties الجديدة
        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Override للتكلفة: DeliveryFee + (Weight × 5) + CustomsFee
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        protected override string ShipmentType => "International Shipment";

        // نضيف الدولة والجمارك في الطباعة
        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        }
    }
}
