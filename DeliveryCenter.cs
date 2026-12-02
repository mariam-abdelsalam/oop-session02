using System;

namespace SmartDelivery
{
    // مركز التوصيل: اتحول لـ class وبيخزن لحد 20 شحنة
    public class DeliveryCenter
    {
        // أقصى عدد شحنات
        private const int MaxShipments = 20;

        // الـ Array لازم يكون private (Encapsulation)
        // ونوعه Shipment[] فيقدر يشيل أي نوع من الأبناء (Polymorphism)
        private Shipment[] _shipments = new Shipment[MaxShipments];

        // عدد الشحنات المخزنة فعليًا
        private int _count = 0;

        private string _centerName;

        // اسم المركز: ممنوع يكون فاضي
        public string CenterName
        {
            get => _centerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Center name cannot be empty.");
                _centerName = value;
            }
        }

        // عدد الشحنات الحالي (قراءة فقط من برا الكلاس)
        public int Count => _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // ====== Indexers ======

        // Indexer بالرقم: center[0]
        public Shipment this[int index]
        {
            get
            {
                // نتأكد إن الرقم داخل الشحنات المخزنة فعلًا
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid index.");
                return _shipments[index];
            }
        }

        // Indexer بكود التتبع: center["SH001"]
        // بيرجع null لو مفيش شحنة بالكود ده
        public Shipment this[string trackingCode]
        {
            get
            {
                int i = FindIndex(trackingCode);
                return i >= 0 ? _shipments[i] : null;
            }
        }

        // ====== Methods ======

        // دالة مساعدة خاصة: بتدور على الشحنة وترجع مكانها أو -1
        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                    return i;
            }
            return -1;
        }

        // إضافة شحنة: بترجع true لو اتضافت، false لو المركز مليان أو الكود مكرر
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= MaxShipments)
                return false;

            // نمنع تكرار كود التتبع
            if (FindIndex(shipment.TrackingCode) >= 0)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        // حذف شحنة بكود التتبع
        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);

            // مش موجودة
            if (index < 0)
                return false;

            // نزحّف العناصر اللي بعدها خطوة لورا عشان نسد الفراغ
            for (int i = index; i < _count - 1; i++)
                _shipments[i] = _shipments[i + 1];

            // نفضّي آخر خانة ونقلل العدد
            _shipments[_count - 1] = null;
            _count--;
            return true;
        }

        // طباعة كل الشحنات
        public void PrintAllShipments()
        {
            if (_count == 0)
            {
                Console.WriteLine("No shipments.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                // PrintShipment هنا بتشتغل بنسخة الابن الصح (Polymorphism / Override)
                _shipments[i].PrintShipment();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
            }
        }
    }
}
