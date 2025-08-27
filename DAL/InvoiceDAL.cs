using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class InvoiceDAL
    {
        #region Insert And Update

        // ID = uniqueidentifier Data Type in DataBase but Data Type in C# ID = Guid . 
        public bool InsertInvoiceHeader(Guid ID, string CustomerName, double Discount, double Net, double Total,
                                  int InvoiceType, SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("InsertInvoiceHeader", trans.Connection, trans)) //Proc Name In Data Base "InsertInvoiceHeader"
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@Discount", Discount);
                    cmd.Parameters.AddWithValue("@Net", Net);
                    cmd.Parameters.AddWithValue("@Total", Total);
                    cmd.Parameters.AddWithValue("@InvoiceType", InvoiceType);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool UpdateInvoiceHeader(Guid ID, int InvoiceID, string CustomerName, double Discount, double Net, double Total,
                          int InvoiceType, SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("UpdateInvoiceHeader", trans.Connection, trans)) //Proc Name In Data Base "UpdateInvoiceHeader"
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@InvoiceID", InvoiceID);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@Discount", Discount);
                    cmd.Parameters.AddWithValue("@Net", Net);
                    cmd.Parameters.AddWithValue("@Total", Total);
                    cmd.Parameters.AddWithValue("@InvoiceType", InvoiceType);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool InsertInvoiceDetails(Guid HeaderID, string Barcode, string ItemName, double Price, double QTY, double Total, SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("InsertInvoiceDetails", trans.Connection, trans)) //Proc Name In Data Base "InsertInvoiceDetails"
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HeaderID", HeaderID);
                    cmd.Parameters.AddWithValue("@Barcode", Barcode);
                    cmd.Parameters.AddWithValue("@ItemName", ItemName);
                    cmd.Parameters.AddWithValue("@Price", Price);
                    cmd.Parameters.AddWithValue("@Quantity", QTY);
                    cmd.Parameters.AddWithValue("@Total", Total);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool DeleteInvoiceDetailsByHeaderID(Guid HeaderID, SqlTransaction trans)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("DeleteInvoiceDetailsByHeaderID", trans.Connection, trans)) //Proc Name In Data Base "DeleteInvoiceDetailsByHeaderID"
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HeaderID", HeaderID);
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
        public DataTable SelectAllInvoiceHeader()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectAllInvoiceHeader", con)) //Proc Name In Data Base "SelectAllInvoiceHeader"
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

        public DataTable SelectInvoiceHeaderByID(Guid ID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectInvoiceHeaderByID", con)) //Proc Name In Data Base "SelectInvoiceHeaderByID"
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ID", ID);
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
        public DataTable SelectInvoiceDetailsByHeaderID(Guid ID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    using (SqlCommand cmd = new SqlCommand("SelectInvoiceDetailsByHeaderID", con)) //Proc Name In Data Base "SelectInvoiceDetailsByHeaderID"
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HeaderID", ID);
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
