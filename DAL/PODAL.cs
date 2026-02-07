using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.DAL
{
    public class PODAL
    {
        private readonly DbHelper _db;

        public PODAL(DbHelper db)
        {
            _db = db;
        }

        // INSERT PO (Auto OrderID)
        public int InsertPO(PO p)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertPO", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PONo", p.PONo);
            cmd.Parameters.AddWithValue("@Customerid", p.Customerid);
            cmd.Parameters.AddWithValue("@qty", p.qty);
            cmd.Parameters.AddWithValue("@productid", p.productid);
            cmd.Parameters.AddWithValue("@Description", p.Description ?? "");
            cmd.Parameters.AddWithValue("@LicenceType", p.LicenceType ?? "");
            cmd.Parameters.AddWithValue("@Saletype", p.Saletype ?? "");
            cmd.Parameters.AddWithValue("@Salesperson", p.Salesperson ?? "");
            cmd.Parameters.AddWithValue("@WarrantyYEAR", p.WarrantyYEAR);
            cmd.Parameters.AddWithValue("@Attachment", p.Attachment ?? "");

            con.Open();
            int orderId = Convert.ToInt32(cmd.ExecuteScalar()); // Auto OrderID
            return orderId;
        }

        // UPDATE PO
        public void UpdatePO(PO p)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdatePO", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@OrderID", p.OrderID);
            cmd.Parameters.AddWithValue("@PONo", p.PONo);
            cmd.Parameters.AddWithValue("@Customerid", p.Customerid);
            cmd.Parameters.AddWithValue("@qty", p.qty);
            cmd.Parameters.AddWithValue("@productid", p.productid);
            cmd.Parameters.AddWithValue("@Description", p.Description ?? "");
            cmd.Parameters.AddWithValue("@LicenceType", p.LicenceType ?? "");
            cmd.Parameters.AddWithValue("@Saletype", p.Saletype ?? "");
            cmd.Parameters.AddWithValue("@Salesperson", p.Salesperson ?? "");
            cmd.Parameters.AddWithValue("@WarrantyYEAR", p.WarrantyYEAR);
            cmd.Parameters.AddWithValue("@Attachment", p.Attachment ?? "");

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // GET ALL PO
        public List<PO> GetAllPO()
        {
            List<PO> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllPO", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new PO
                {
                    OrderID = Convert.ToInt32(dr["OrderID"]),
                    PONo = dr["PONo"].ToString(),
                    Customerid = dr["Customerid"].ToString(),
                    qty = Convert.ToInt32(dr["qty"]),
                    productid = dr["productid"].ToString(),
                    Description = dr["Description"].ToString(),
                    LicenceType = dr["LicenceType"].ToString(),
                    Saletype = dr["Saletype"].ToString(),
                    Salesperson = dr["Salesperson"].ToString(),
                    WarrantyYEAR = Convert.ToInt32(dr["WarrantyYEAR"]),
                    Attachment = dr["Attachment"].ToString()
                });
            }

            return list;
        }

        // GET PO BY OrderID
        public PO GetById(int orderId)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetPOById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OrderID", orderId);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new PO
                {
                    OrderID = Convert.ToInt32(dr["OrderID"]),
                    PONo = dr["PONo"].ToString(),
                    Customerid = dr["Customerid"].ToString(),
                    qty = Convert.ToInt32(dr["qty"]),
                    productid = dr["productid"].ToString(),
                    Description = dr["Description"].ToString(),
                    LicenceType = dr["LicenceType"].ToString(),
                    Saletype = dr["Saletype"].ToString(),
                    Salesperson = dr["Salesperson"].ToString(),
                    WarrantyYEAR = Convert.ToInt32(dr["WarrantyYEAR"]),
                    Attachment = dr["Attachment"].ToString()
                };
            }

            return null;
        }
    }
}
