using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmItems : Form
    {

        #region Declarations
        ItemBLL ItemsBLL = new ItemBLL();
        #endregion

        #region Constructor
        public frmItems()
        {
            InitializeComponent();
        }
        #endregion

        #region Form
        private void frmItems_Load(object sender, EventArgs e)
        {
            RefreshForm();

        }
        #endregion


        #region Methods

        #region Refresh Form
        void RefreshForm()
        {
            try
            {
                txtItemID.Text = string.Empty;
                txtItemName.Text = string.Empty;
                txtBarcode.Text = string.Empty;
                txtItemSalesPrice.Text = "0.000";
                txtItemCostPrice.Text = "0.000";
                dtpCreationDate.Text = string.Empty;
                txtSearchByName.Text = string.Empty;
                txtSearchID.Text = string.Empty;
                txtItemName.Select();
                dgvItemsList.DataSource = null;
                FillItemsList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region Fill Grid
        void FillItemsList()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ItemsBLL.SelectAllItems();
                if (dt.Rows.Count > 0 && dt != null)
                {
                    DataView dv = new DataView(dt);

                    if (txtSearchID.Text != string.Empty)
                        if (dv.RowFilter == string.Empty)
                            dv.RowFilter = clmItemID.DataPropertyName + " = " + Convert.ToInt32(txtSearchID.Text);
                        else
                            dv.RowFilter += " and " + clmItemID.DataPropertyName + " = " + Convert.ToInt32(txtSearchID.Text);

                    if (txtSearchByName.Text != string.Empty)
                        if (dv.RowFilter == string.Empty)
                            dv.RowFilter = clmItemName.DataPropertyName + " Like '%" + txtSearchByName.Text + "%'";
                        else
                            dv.RowFilter += " and " + clmItemName.DataPropertyName + " Like '%" + txtSearchByName.Text + "%'";

                    dgvItemsList.AutoGenerateColumns = false;
                    dgvItemsList.DataSource = dv.ToTable();
                }
                else
                    dgvItemsList.DataSource = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region Fill Form
        void FillForm(int ItemID)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ItemsBLL.SelectItemsByItemID(ItemID);

                if (dt.Rows.Count > 0 && dt != null)
                {
                    txtItemID.Text = ItemID.ToString();
                    txtBarcode.Text = dt.Rows[0]["Barcode"].ToString();
                    txtItemName.Text = dt.Rows[0]["ItemName"].ToString();
                    txtItemSalesPrice.Text = dt.Rows[0]["ItemSalesPrice"].ToString();
                    txtItemCostPrice.Text = dt.Rows[0]["ItemCostPrice"].ToString();
                    dtpCreationDate.Text = dt.Rows[0]["CreationDate"].ToString();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        #endregion

        #region Save Data 
        bool SaveItems()
        {
            try
            {
                bool IsSave = false;
                int id = 0;

                if (txtItemID.Text != string.Empty)
                    id = Convert.ToInt32(txtItemID.Text);

                IsSave = ItemsBLL.SaveAndUpdate(id, txtBarcode.Text, txtItemName.Text,
                                                Convert.ToDecimal(txtItemSalesPrice.Text), Convert.ToDecimal(txtItemCostPrice.Text));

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


        #region Event

        #region Tool Strip Button Events

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            if (SaveItems())
            {
                MessageBox.Show("تم الحفظ بنجاح");
                RefreshForm();
            }
        }

        private void tsbtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsbtnNew_Click(object sender, EventArgs e)
        {
            RefreshForm();
        }

        #endregion

        #region Text Box Events
        private void txtSearchID_TextChanged(object sender, EventArgs e)
        {
            FillItemsList();
        }

        private void txtSearchByName_TextChanged(object sender, EventArgs e)
        {
            FillItemsList();
        }

        #endregion

        #region Data Grid View Events
        private void dgvItemsList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            if (dgvItemsList.Rows.Count == 0)
                return;

            FillForm(Convert.ToInt32(dgvItemsList.Rows[e.RowIndex].Cells[clmItemID.Name].Value));
        }
        #endregion


        #endregion

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void labelItemID_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }


    }
}
