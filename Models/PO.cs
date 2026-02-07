namespace ERPSystem.Models
{
    public class PO
    {
        public int OrderID { get; set; }          // 🔵 Auto PK (system)
        public string PONo { get; set; }          // PDF: PO No (changeable)
        public string Customerid { get; set; }    // PDF
        public int qty { get; set; }               // PDF
        public string productid { get; set; }     // PDF
        public string Description { get; set; }   // PDF
        public string LicenceType { get; set; }   // PDF
        public string Saletype { get; set; }       // PDF
        public string Salesperson { get; set; }   // PDF
        public int WarrantyYEAR { get; set; }      // PDF
        public string Attachment { get; set; }     // PDF
    }
}

