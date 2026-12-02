namespace SmartDelivery
{
    // شحنة عادية: بترث من Shipment ومفيهاش أي Properties إضافية
    public class StandardShipment : Shipment
    {
        // base(...) = Constructor Chaining: بننادي constructor الأب
        // عشان يهيّئ كل الـ members الموروثة
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        // بنغير الاسم اللي بيتطبع بس
        protected override string ShipmentType => "Standard Shipment";
    }
}
