using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DAL;

namespace BLL
{
    public class ItemBLL
    {
        #region Declarations

        ItemDAL ItemsDAL = new ItemDAL();

        #endregion

        #region Save Data
        public bool SaveAndUpdate(int ItemID, string Barcode, string ItemName, decimal ItemSalesPrice, decimal ItemCostPrice)
        {
            try
            {
                bool IsSave = false;

                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    con.Open();

                    using (SqlTransaction trans = con.BeginTransaction(IsolationLevel.ReadUncommitted))
                    {
                        if (ItemID == 0)
                            IsSave = ItemsDAL.InsertItems(Barcode, ItemName, ItemSalesPrice, ItemCostPrice, trans);
                        else
                            IsSave = ItemsDAL.UpdateItems(ItemID, Barcode, ItemName, ItemSalesPrice, ItemCostPrice, trans);

                        if (IsSave == false)
                        {
                            trans.Rollback();
                            return false;
                        }

                        trans.Commit();
                        trans.Dispose();
                    }
                }

                return IsSave;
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
                return ItemsDAL.SelectAllItems();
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
                return ItemsDAL.SelectItemsByItemID(ItemID);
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
                return ItemsDAL.SelectItemByBarcode(Barcode);
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
    }
}