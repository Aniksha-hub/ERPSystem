using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace ERPSystem.DAL
{
    public class SpecDAL
    {
        private readonly DbHelper _db;

        public SpecDAL(DbHelper db)
        {
            _db = db;
        }

        // ============================
        // INSERT SPEC
        // ============================
        public void InsertSpec(Spec s)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_tblSpec_Insert", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", s.ItemCode);
            cmd.Parameters.AddWithValue("@ItemName", s.ItemName);
            cmd.Parameters.AddWithValue("@SpecId", s.SpecId);
            cmd.Parameters.AddWithValue("@SpecData", s.SpecData);
            cmd.Parameters.AddWithValue("@SpecValue", s.SpecValue);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // ============================
        // GET SPECS BY ITEM CODE
        // ============================
        public List<Spec> GetByItemCode(string itemCode)
        {
            List<Spec> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_tblSpec_GetByItemCode", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCode", itemCode);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Spec
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    ItemName = dr["ItemName"].ToString(),
                    SpecId = dr["SpecId"].ToString(),
                    SpecData = dr["SpecData"].ToString(),
                    SpecValue = dr["SpecValue"].ToString()
                });
            }

            return list;
        }

        // ============================
        // GET SINGLE SPEC (EDIT)
        // ============================
        public Spec GetById(string itemCode, string specId)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_tblSpec_GetById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCode", itemCode);
            cmd.Parameters.AddWithValue("@SpecId", specId);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Spec
                {
                    ItemCode = dr["ItemCode"].ToString(),
                    ItemName = dr["ItemName"].ToString(),
                    SpecId = dr["SpecId"].ToString(),
                    SpecData = dr["SpecData"].ToString(),
                    SpecValue = dr["SpecValue"].ToString()
                };
            }

            return null;
        }

        // ============================
        // UPDATE SPEC
        // ============================
        public void UpdateSpec(Spec s)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_tblSpec_Update", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ItemCode", s.ItemCode);
            cmd.Parameters.AddWithValue("@SpecId", s.SpecId);
            cmd.Parameters.AddWithValue("@SpecData", s.SpecData);
            cmd.Parameters.AddWithValue("@SpecValue", s.SpecValue);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
