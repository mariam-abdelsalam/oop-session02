using System;

namespace SmartDelivery
{
    // الكلاس الأب (Parent / Base Class) لكل أنواع الشحنات.
    // اتحول من struct إلى class زي المطلوب.
    public class Shipment
    {
        // ====== Private Fields ======
        // بنخزن القيم في fields خاصة، والـ Validation بيتعمل في الـ Properties
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        // ====== Properties مع الـ Validation ======

        // كود التتبع: ممنوع يكون null أو فاضي أو مسافات فقط
        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        // الوصف: ممنوع يكون فاضي
        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        // الوزن: لازم يكون أكبر من صفر
        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0.");
                _weight = value;
            }
        }

        // رسوم التوصيل: لازم تكون أكبر من أو تساوي صفر
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        // عنوان الوجهة (struct)
        public DeliveryAddress Destination { get; set; }

        // ====== EstimatedCost ======
        // Property للقراءة فقط، و virtual عشان الكلاسات الأبناء تعمل لها override.
        // الصيغة الأساسية: DeliveryFee + (Weight × 5)
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        // ====== Constructor Overloading ======

        // Constructor كامل: بياخد كل البيانات
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            // بنستخدم الـ Properties (مش الـ fields) عشان الـ Validation يشتغل
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Constructor تاني (Overload) بدون رسوم توصيل: الرسوم بتبقى 0
        // this(...) = Constructor Chaining جوه نفس الكلاس
        public Shipment(string trackingCode, string description, decimal weight,
                        DeliveryAddress destination)
            : this(trackingCode, description, weight, 0m, destination)
        {
        }

        // ====== Methods ======

        // تحديث رسوم التوصيل (الـ Validation بيتعمل تلقائي من الـ Property)
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        // اسم نوع الشحنة اللي بيظهر في الطباعة. الأبناء بيعملوا override.
        protected virtual string ShipmentType => "Shipment";

        // Hook: مكان بيضيف فيه الأبناء بياناتهم الإضافية (فاضي في الأب)
        protected virtual void PrintExtraDetails()
        {
        }

        // طباعة الشحنة. الأب بيطبع الأساسيات، واستدعاء PrintExtraDetails
        // بيخلي كل ابن يضيف بياناته في المكان الصح قبل الـ Estimated Cost.
        public virtual void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination}");
            PrintExtraDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
