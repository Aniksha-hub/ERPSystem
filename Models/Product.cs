namespace ERPSystem.Models
{
    public class Product
    {
        public string ProductID { get; set; }   // 🔵 PK
        public string ProdName { get; set; }
        public string ModelNo { get; set; }
        public string ModelName { get; set; }
        public string Description { get; set; }
    }
}
