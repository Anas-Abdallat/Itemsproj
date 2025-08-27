using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmInvoice : Form
    {
        #region Declarations
        InvoiceBLL InvoiceHeaderBLL = new InvoiceBLL();
        #endregion

        #region Constructor

        public frmInvoice()
        {
            InitializeComponent();
        }

        #endregion

        #region Form
        private void frmInvoice_Load(object sender, EventArgs e)
        {
            RefreshForm();
        }
        #endregion

        #region Methods

        #region Refresh

        void RefreshForm()
        {
            try
            {
                txtInvoiceID.Text = string.Empty;
                txtCustomerName.Text = string.Empty;
                dtpCreationDate.Text = string.Empty;
                txtBarcode.Text = string.Empty;
                txtTotal.Text = "0.000";
                txtNet.Text = "0.000";
                txtDiscount.Text = "0.000";
                txtCustomerName.Select();

            }
            catch (Exception)
            {

                throw;
            }

        }

        #endregion

        #region Fill Grid
        void FillInvoiceList()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = InvoiceHeaderBLL.SelectAllInvoiceHeader();
                if (dt.Rows.Count > 0 && dt != null)
                {
                    DataView dv = new DataView(dt);
                    if (txtBarcode.Text != string.Empty)
                        if (dv.RowFilter == string.Empty)
                            dv.RowFilter = clmBarcode.DataPropertyName + "=" + Convert.ToInt32(txtBarcode.Text);
                        else
                            dv.RowFilter += " and " + clmBarcode.DataPropertyName + " = " + Convert.ToInt32(txtBarcode.Text);

                    if (txtInvoiceID.Text != string.Empty)
                        if (dv.RowFilter == string.Empty)
                            dv.RowFilter = clmItemName.DataPropertyName + " Like '%" + txtInvoiceID.Text + "%'";
                        else
                            dv.RowFilter += " and " + clmItemName.DataPropertyName + " Like '%" + txtInvoiceID.Text + "%'";
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        #endregion

        #region Fill Form

        void FillForm(Guid ID)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = InvoiceHeaderBLL.SelectInvoiceHeaderByID(ID);

                if (dt.Rows.Count > 0 && dt != null)
                {
                    txtInvoiceID.Text = txtInvoiceID.ToString();
                    txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
                    txtDiscount.Text = dt.Rows[0]["Discount"].ToString();
                    txtTotal.Text = dt.Rows[0]["Total"].ToString();
                    txtNet.Text = dt.Rows[0]["Net"].ToString();
                    //txtBarcode.Text = dt.Rows[0]["Barcode"].ToString();
                    //txtInvoiceType.Text = dt.Rows[0]["InvoiceType"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        #endregion

        #region Save data
        bool SaveInvoice()
        {
            try
            {
                bool IsSave = false;
                int id = 0;

                if (txtInvoiceID.Text != string.Empty)
                    id = Convert.ToInt32(txtInvoiceID.Text);

                IsSave = InvoiceHeaderBLL.SaveAndUpdate(id, Convert.ToInt16(txtInvoiceID.Text) ,txtCustomerName.Text,
                                                Convert.ToDouble(txtDiscount.Text), Convert.ToDouble(txtTotal.Text),
                                                Convert.ToDouble(txtNet.Text), Convert.ToInt16(txtBarcode.Text));
                
                return IsSave;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion

        #endregion

        #region Events

        #region Tool Strip 


        private void tsbtnfrmInvoice_Click(object sender, EventArgs e)
        {
            RefreshForm();
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            if (SaveInvoice())
            {
                MessageBox.Show("تم الحفظ بنجاح");
                RefreshForm();
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {

        }

        private void tsbtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #endregion

        #endregion

        #region table Layout Panel

        private void btnSearch_Click(object sender, EventArgs e)
        {
            frmInvoiceDetails frmInvoiceDetails = new frmInvoiceDetails();
            frmInvoiceDetails.ShowDialog();
        }

        #endregion

    }
}
