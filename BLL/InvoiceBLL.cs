using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DAL;
using System.Windows.Forms;

namespace BLL
{
    public class InvoiceBLL
    {
        #region  Declarations
        InvoiceDAL invoiceHeaderDAL = new InvoiceDAL();
        #endregion

        #region  Save Data
        public bool SaveAndUpdate(Guid ID, int InvoiceID, string CustomerName, double Discount, double Net, double Total,
                                  int InvoiceType, DataGridView dgv, DataGridViewColumn clmBarcode,
                                  DataGridViewColumn clmItemName, DataGridViewColumn clmPrice, DataGridViewColumn clmDiscount,
                                  DataGridViewColumn clmQty, DataGridViewColumn clmTotal)
        {
            try
            {
                bool IsSave = false;

                using (SqlConnection con = new SqlConnection(ConnectionDAL.Connections))
                {
                    con.Open();

                    using (SqlTransaction trans = con.BeginTransaction(IsolationLevel.ReadUncommitted))
                    {
                        if (InvoiceID == 0)
                        {
                            ID = Guid.NewGuid();
                            IsSave = invoiceHeaderDAL.InsertInvoiceHeader(ID, CustomerName, Discount, Net, Total, InvoiceType, trans);
                        }
                        else
                            IsSave = invoiceHeaderDAL.UpdateInvoiceHeader(ID, InvoiceID, CustomerName, Discount, Net, Total, InvoiceType, trans);


                        if (InvoiceID > 0)
                            IsSave = invoiceHeaderDAL.DeleteInvoiceDetailsByHeaderID(ID, trans);

                        if (IsSave == false)
                            return false;
                        else
                        {
                            for (int i = 0; i < dgv.Rows.Count; i++)
                            {
                                IsSave = invoiceHeaderDAL.InsertInvoiceDetails(ID, dgv.Rows[i].Cells[clmBarcode.Name].Value.ToString(),
                                                                               dgv.Rows[i].Cells[clmItemName.Name].Value.ToString(),
                                                                               Convert.ToDouble(dgv.Rows[i].Cells[clmPrice.Name].Value),
                                                                               Convert.ToDouble(dgv.Rows[i].Cells[clmQty.Name].Value),
                                                                               Convert.ToDouble(dgv.Rows[i].Cells[clmTotal.Name].Value), trans);

                                if (IsSave == false)
                                {
                                    trans.Rollback();
                                    return false;
                                }
                            }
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
        public DataTable SelectAllInvoiceHeader()
        {
            try
            {
                return invoiceHeaderDAL.SelectAllInvoiceHeader();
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
                return invoiceHeaderDAL.SelectInvoiceHeaderByID(ID);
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
                return invoiceHeaderDAL.SelectInvoiceDetailsByHeaderID(ID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
