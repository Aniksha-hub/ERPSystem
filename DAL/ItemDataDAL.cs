using ERPSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace ERPSystem.DAL
{
    public class ItemDataDAL
    {
        private readonly DbHelper _db;

        public ItemDataDAL(DbHelper db)
        {
            _db = db;
        }

        // ============================
        // INSERT
        // ============================
        public void InsertItemdata(ItemData i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertItemdata", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@itemcode", i.itemcode);
            cmd.Parameters.AddWithValue("@itemname", i.itemname);

            cmd.Parameters.AddWithValue("@itemdata",
                string.IsNullOrEmpty(i.itemdata) ? DBNull.Value : i.itemdata);

            cmd.Parameters.AddWithValue("@SpecID",
                string.IsNullOrEmpty(i.SpecID) ? DBNull.Value : i.SpecID);

            cmd.Parameters.AddWithValue("@SpecData",
                string.IsNullOrEmpty(i.SpecData) ? DBNull.Value : i.SpecData);

            con.Open();

            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Primary Key violation
                    throw new Exception("Item Code already exists.");
                else
                    throw;
            }
        }

        // ============================
        // GET ALL
        // ============================
        public List<ItemData> GetAllItemdata()
        {
            List<ItemData> list = new();

            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllItemdata", con);

            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ItemData
                {
                    itemcode = dr["itemcode"].ToString(),
                    itemname = dr["itemname"].ToString(),
                    itemdata = dr["itemdata"].ToString(),
                    SpecID = dr["SpecID"].ToString(),
                    SpecData = dr["SpecData"].ToString()
                });
            }

            return list;
        }

        // ============================
        // GET BY ITEMCODE
        // ============================
        public ItemData GetByItemCode(string code)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetItemdataByCode", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@itemcode", code);

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new ItemData
                {
                    itemcode = dr["itemcode"].ToString(),
                    itemname = dr["itemname"].ToString(),
                    itemdata = dr["itemdata"].ToString(),
                    SpecID = dr["SpecID"].ToString(),
                    SpecData = dr["SpecData"].ToString()
                };
            }

            return null;
        }

        // ============================
        // UPDATE
        // ============================
        public void UpdateItemdata(ItemData i)
        {
            using SqlConnection con = _db.GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateItemdata", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@itemcode", i.itemcode);
            cmd.Parameters.AddWithValue("@itemname", i.itemname);
            cmd.Parameters.AddWithValue("@itemdata", i.itemdata);
            cmd.Parameters.AddWithValue("@SpecID", i.SpecID);
            cmd.Parameters.AddWithValue("@SpecData", i.SpecData);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
