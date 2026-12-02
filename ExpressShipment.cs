using System;

namespace SmartDelivery
{
    // شحنة سريعة: بترث من Shipment وبتضيف ExtraFee
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        // الرسوم الإضافية: لازم >= 0
        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        // Constructor: بيبعت البيانات المشتركة للأب بـ base(...) وبيهيّئ ExtraFee بنفسه
        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        // Override للتكلفة: DeliveryFee + (Weight × 5) + ExtraFee
        // base.EstimatedCost = DeliveryFee + (Weight × 5) فنضيف عليها ExtraFee بس
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        protected override string ShipmentType => "Express Shipment";

        // نضيف سطر Extra Fee في الطباعة
        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        }
    }
}
