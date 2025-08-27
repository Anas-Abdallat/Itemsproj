using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ItemDAL
    {
        #region Insert And Update Items

        public bool InsertItems(string Barcode, string ItemName, decimal ItemSalesPrice, decimal ItemCostPrice, SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("InsertItems", trans.Connection, trans))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Barcode", Barcode);
                    cmd.Parameters.AddWithValue("@ItemName", ItemName);
                    cmd.Parameters.AddWithValue("@ItemSalesPrice", ItemSalesPrice);
                    cmd.Parameters.AddWithValue("@ItemCostPrice", ItemCostPrice);
                    return cmd.ExecuteNonQuery() > 0;

                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        public bool UpdateItems(int ItemID, string Barcode, string ItemName, decimal ItemSalesPrice, decimal ItemCostPrice,
                                    SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("UpdateItems", trans.Connection, trans))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ItemID", ItemID);
                    cmd.Parameters.AddWithValue("@Barcode", Barcode);
                    cmd.Parameters.AddWithValue("@ItemName", ItemName);
                    cmd.Parameters.AddWithValue("@ItemSalesPrice", ItemSalesPrice);
                    cmd.Parameters.AddWithValue("@ItemCostPrice", ItemCostPrice);
                    return cmd.ExecuteNonQuery() > 0;

                }
            }
            catch (Exception)
            {

                throw;
            }

        }
        #endregion

        #region Select Data

        public DataTable SelectAllItems()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectAllItems", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            using (DataTable dt = new DataTable())
                            {
                                da.Fill(dt);
                                return dt;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }


        }
        public DataTable SelectItemsByItemID(int ItemID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectItemsByItemID", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ItemID", ItemID);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            using (DataTable dt = new DataTable())
                            {
                                da.Fill(dt);
                                return dt;

                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable SelectItemByBarcode(string Barcode)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectItemsByBarcode", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Barcode", Barcode);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            using (DataTable dt = new DataTable())
                            {
                                da.Fill(dt);
                                return dt;

                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
    }
}
