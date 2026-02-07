namespace ERPSystem.Models
{
    public class GRN
    {
        public int GRNID { get; set; }
        public DateTime GRNDate { get; set; }
        public string ItemCode { get; set; } = string.Empty;   // required

        public decimal Qty { get; set; }

        public string? BatchCode { get; set; }   // ✅ Nullable
        public string? LoginID { get; set; }     // ✅ Nullable
        public string? VendorName { get; set; }  // ✅ Nullable

        public decimal ValueQty { get; set; }
    }
}
