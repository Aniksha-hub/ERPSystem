namespace ERPSystem.Models
{
    public class ItemData
    {
        public string itemcode { get; set; }   // 🔵 PK
        public string itemname { get; set; }
        public string itemdata { get; set; }
        public string SpecID { get; set; }     // 🔵 PK
        public string SpecData { get; set; }
    }
}
