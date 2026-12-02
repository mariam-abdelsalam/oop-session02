namespace SmartDelivery
{
    // الـ DeliveryAddress فضلت struct زي ما الأسايمنت طلب،
    // لأنه Value Object: بيمثل قيمة صغيرة (عنوان) وبيتنسخ بالقيمة مش بالـ Reference.
    public struct DeliveryAddress
    {
        // الشارع
        public string Street { get; set; }

        // المدينة
        public string City { get; set; }

        // Constructor بيستقبل بيانات العنوان ويخزنها
        public DeliveryAddress(string street, string city)
        {
            Street = street;
            City = city;
        }

        // بترجع العنوان كنص عشان نطبعه بسهولة
        public override string ToString() => $"{Street}, {City}";
    }
}
