using ERPSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace ERPSystem.DAL
{
    public class GRNDAL
    {
        private readonly DbHelper _db;

        public GRNDAL(DbHelper db)
        {
            _db = db;
        }

        // ============================
        // INSERT
        // ============================
        public void Insert(GRN g)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertGRN", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@GRNDate", g.GRNDate);
            cmd.Parameters.AddWithValue("@ItemCode", g.ItemCode);
            cmd.Parameters.AddWithValue("@Qty", g.Qty);
            cmd.Parameters.AddWithValue("@BatchCode", g.BatchCode ?? string.Empty);
            cmd.Parameters.AddWithValue("@LoginID", g.LoginID ?? string.Empty);
            cmd.Parameters.AddWithValue("@VendorName", g.VendorName ?? string.Empty);
            cmd.Parameters.AddWithValue("@ValueQty", g.ValueQty);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // ============================
        // GET ALL
        // ============================
        public List<GRN> GetAll()
        {
            List<GRN> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllGRN", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new GRN
                {
                    GRNID = dr["GRNID"] != DBNull.Value ? (int)dr["GRNID"] : 0,
                    GRNDate = dr["GRNDate"] != DBNull.Value
                        ? (DateTime)dr["GRNDate"]
                        : DateTime.MinValue,

                    ItemCode = dr["ItemCode"]?.ToString() ?? string.Empty,

                    Qty = dr["Qty"] != DBNull.Value
                        ? (decimal)dr["Qty"]
                        : 0,

                    BatchCode = dr["BatchCode"] == DBNull.Value
                        ? null
                        : dr["BatchCode"].ToString(),

                    LoginID = dr["LoginID"] == DBNull.Value
                        ? null
                        : dr["LoginID"].ToString(),

                    VendorName = dr["VendorName"] == DBNull.Value
                        ? null
                        : dr["VendorName"].ToString(),

                    ValueQty = dr["ValueQty"] == DBNull.Value
                        ? 0
                        : (decimal)dr["ValueQty"]
                });
            }

            return list;
        }

        // ============================
        // GET BY ID
        // ============================
        public GRN? GetById(int id)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetGRNById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GRNID", id);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new GRN
                {
                    GRNID = dr["GRNID"] != DBNull.Value ? (int)dr["GRNID"] : 0,
                    GRNDate = dr["GRNDate"] != DBNull.Value
                        ? (DateTime)dr["GRNDate"]
                        : DateTime.MinValue,

                    ItemCode = dr["ItemCode"]?.ToString() ?? string.Empty,

                    Qty = dr["Qty"] != DBNull.Value
                        ? (decimal)dr["Qty"]
                        : 0,

                    BatchCode = dr["BatchCode"] == DBNull.Value
                        ? null
                        : dr["BatchCode"].ToString(),

                    LoginID = dr["LoginID"] == DBNull.Value
                        ? null
                        : dr["LoginID"].ToString(),

                    VendorName = dr["VendorName"] == DBNull.Value
                        ? null
                        : dr["VendorName"].ToString(),

                    ValueQty = dr["ValueQty"] == DBNull.Value
                        ? 0
                        : (decimal)dr["ValueQty"]
                };
            }

            return null; // safe nullable return
        }

        // ============================
        // UPDATE
        // ============================
        public void Update(GRN g)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateGRN", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@GRNID", g.GRNID);
            cmd.Parameters.AddWithValue("@GRNDate", g.GRNDate);
            cmd.Parameters.AddWithValue("@ItemCode", g.ItemCode);
            cmd.Parameters.AddWithValue("@Qty", g.Qty);
            cmd.Parameters.AddWithValue("@BatchCode", g.BatchCode ?? string.Empty);
            cmd.Parameters.AddWithValue("@LoginID", g.LoginID ?? string.Empty);
            cmd.Parameters.AddWithValue("@VendorName", g.VendorName ?? string.Empty);
            cmd.Parameters.AddWithValue("@ValueQty", g.ValueQty);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
