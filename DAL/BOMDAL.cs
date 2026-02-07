using ERPSystem.DAL;
using ERPSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

public class BOMDAL
{
    private readonly DbHelper _db;

    public BOMDAL(DbHelper db)
    {
        _db = db;
    }

    // INSERT
    public void Insert(BOM b)
    {
        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand("sp_InsertBOM", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@ProductID", b.ProductID);
        cmd.Parameters.AddWithValue("@ModelNo", b.ModelNo);
        cmd.Parameters.AddWithValue("@Description", b.Description);
        cmd.Parameters.AddWithValue("@ItemCode", b.ItemCode);
        cmd.Parameters.AddWithValue("@ItemName", b.ItemName);
        cmd.Parameters.AddWithValue("@Qty", b.Qty);

        con.Open();
        cmd.ExecuteNonQuery();
    }

    // GET BY PRODUCT
    public List<BOM> GetByProduct(string productId)
    {
        List<BOM> list = new();

        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand("sp_GetBOMByProduct", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@ProductID", productId);

        con.Open();
        using SqlDataReader dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new BOM
            {
                BOMID = Convert.ToInt32(dr["BOMID"]),
                ProductID = dr["ProductID"].ToString(),
                ModelNo = dr["ModelNo"].ToString(),
                Description = dr["Description"].ToString(),
                ItemCode = dr["ItemCode"].ToString(),
                ItemName = dr["ItemName"].ToString(),
                Qty = Convert.ToInt32(dr["Qty"])
            });
        }

        return list;
    }

    // GET ITEM
    public BOM GetById(int id)
    {
        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand("sp_GetBOMById", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BOMID", id);

        con.Open();
        using SqlDataReader dr = cmd.ExecuteReader();

        if (dr.Read())
        {
            return new BOM
            {
                BOMID = Convert.ToInt32(dr["BOMID"]),
                ProductID = dr["ProductID"].ToString(),
                ModelNo = dr["ModelNo"].ToString(),
                Description = dr["Description"].ToString(),
                ItemCode = dr["ItemCode"].ToString(),
                ItemName = dr["ItemName"].ToString(),
                Qty = Convert.ToInt32(dr["Qty"])
            };
        }

        return null;
    }

    // UPDATE
    public void Update(BOM b)
    {
        using SqlConnection con = _db.GetConnection();
        using SqlCommand cmd = new SqlCommand("sp_UpdateBOM", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@BOMID", b.BOMID);
        cmd.Parameters.AddWithValue("@ProductID", b.ProductID);
        cmd.Parameters.AddWithValue("@ModelNo", b.ModelNo);
        cmd.Parameters.AddWithValue("@Description", b.Description);
        cmd.Parameters.AddWithValue("@ItemCode", b.ItemCode);
        cmd.Parameters.AddWithValue("@ItemName", b.ItemName);
        cmd.Parameters.AddWithValue("@Qty", b.Qty);

        con.Open();
        cmd.ExecuteNonQuery();
    }
}
