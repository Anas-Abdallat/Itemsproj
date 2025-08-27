namespace GUI
{
    partial class frmInvoiceDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInvoiceDetails));
            this.dgvInvoiceDetails = new System.Windows.Forms.DataGridView();
            this.TLPSearch = new System.Windows.Forms.TableLayoutPanel();
            this.labelSearchByBarcode = new System.Windows.Forms.Label();
            this.labelInvoiceID = new System.Windows.Forms.Label();
            this.txtInvoiceID = new System.Windows.Forms.TextBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.clmInvoiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCostPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceDetails)).BeginInit();
            this.TLPSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvInvoiceDetails
            // 
            this.dgvInvoiceDetails.AllowUserToAddRows = false;
            this.dgvInvoiceDetails.AllowUserToDeleteRows = false;
            this.dgvInvoiceDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInvoiceDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmInvoiceID,
            this.clmBarcode,
            this.clmItemName,
            this.clmPrice,
            this.clmQuantity,
            this.clmCostPrice});
            this.dgvInvoiceDetails.Location = new System.Drawing.Point(-1, 97);
            this.dgvInvoiceDetails.Name = "dgvInvoiceDetails";
            this.dgvInvoiceDetails.ReadOnly = true;
            this.dgvInvoiceDetails.RowHeadersWidth = 62;
            this.dgvInvoiceDetails.RowTemplate.Height = 28;
            this.dgvInvoiceDetails.Size = new System.Drawing.Size(934, 413);
            this.dgvInvoiceDetails.TabIndex = 0;
            // 
            // TLPSearch
            // 
            this.TLPSearch.ColumnCount = 5;
            this.TLPSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.66202F));
            this.TLPSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69.33798F));
            this.TLPSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.TLPSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 304F));
            this.TLPSearch.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 226F));
            this.TLPSearch.Controls.Add(this.labelSearchByBarcode, 0, 0);
            this.TLPSearch.Controls.Add(this.labelInvoiceID, 2, 0);
            this.TLPSearch.Controls.Add(this.txtInvoiceID, 1, 0);
            this.TLPSearch.Controls.Add(this.txtBarcode, 3, 0);
            this.TLPSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.TLPSearch.Location = new System.Drawing.Point(0, 0);
            this.TLPSearch.Name = "TLPSearch";
            this.TLPSearch.RowCount = 2;
            this.TLPSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.64835F));
            this.TLPSearch.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.35165F));
            this.TLPSearch.Size = new System.Drawing.Size(933, 91);
            this.TLPSearch.TabIndex = 1;
            // 
            // labelSearchByBarcode
            // 
            this.labelSearchByBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSearchByBarcode.Location = new System.Drawing.Point(848, 12);
            this.labelSearchByBarcode.Name = "labelSearchByBarcode";
            this.labelSearchByBarcode.Size = new System.Drawing.Size(82, 23);
            this.labelSearchByBarcode.TabIndex = 0;
            this.labelSearchByBarcode.Text = "رقم الفاتوره :";
            // 
            // labelInvoiceID
            // 
            this.labelInvoiceID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelInvoiceID.Location = new System.Drawing.Point(533, 12);
            this.labelInvoiceID.Name = "labelInvoiceID";
            this.labelInvoiceID.Size = new System.Drawing.Size(110, 23);
            this.labelInvoiceID.TabIndex = 1;
            this.labelInvoiceID.Text = "باركود المنتج :";
            // 
            // txtInvoiceID
            // 
            this.txtInvoiceID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInvoiceID.Location = new System.Drawing.Point(649, 10);
            this.txtInvoiceID.Name = "txtInvoiceID";
            this.txtInvoiceID.Size = new System.Drawing.Size(193, 26);
            this.txtInvoiceID.TabIndex = 2;
            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Location = new System.Drawing.Point(229, 10);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(298, 26);
            this.txtBarcode.TabIndex = 3;
            // 
            // clmInvoiceID
            // 
            this.clmInvoiceID.HeaderText = "رقم الفاتوره :";
            this.clmInvoiceID.MinimumWidth = 8;
            this.clmInvoiceID.Name = "clmInvoiceID";
            this.clmInvoiceID.ReadOnly = true;
            this.clmInvoiceID.Width = 150;
            // 
            // clmBarcode
            // 
            this.clmBarcode.HeaderText = "الباركود";
            this.clmBarcode.MinimumWidth = 8;
            this.clmBarcode.Name = "clmBarcode";
            this.clmBarcode.ReadOnly = true;
            this.clmBarcode.Width = 150;
            // 
            // clmItemName
            // 
            this.clmItemName.HeaderText = "اسم المنتج";
            this.clmItemName.MinimumWidth = 8;
            this.clmItemName.Name = "clmItemName";
            this.clmItemName.ReadOnly = true;
            this.clmItemName.Width = 150;
            // 
            // clmPrice
            // 
            this.clmPrice.HeaderText = "السعر";
            this.clmPrice.MinimumWidth = 8;
            this.clmPrice.Name = "clmPrice";
            this.clmPrice.ReadOnly = true;
            this.clmPrice.Width = 150;
            // 
            // clmQuantity
            // 
            this.clmQuantity.HeaderText = "الكمية";
            this.clmQuantity.MinimumWidth = 8;
            this.clmQuantity.Name = "clmQuantity";
            this.clmQuantity.ReadOnly = true;
            this.clmQuantity.Width = 150;
            // 
            // clmCostPrice
            // 
            this.clmCostPrice.HeaderText = "سعر التكلفة";
            this.clmCostPrice.MinimumWidth = 8;
            this.clmCostPrice.Name = "clmCostPrice";
            this.clmCostPrice.ReadOnly = true;
            this.clmCostPrice.Width = 150;
            // 
            // frmInvoiceDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 511);
            this.Controls.Add(this.TLPSearch);
            this.Controls.Add(this.dgvInvoiceDetails);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInvoiceDetails";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmInvoiceDetails";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoiceDetails)).EndInit();
            this.TLPSearch.ResumeLayout(false);
            this.TLPSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvInvoiceDetails;
        private System.Windows.Forms.TableLayoutPanel TLPSearch;
        private System.Windows.Forms.Label labelSearchByBarcode;
        private System.Windows.Forms.Label labelInvoiceID;
        private System.Windows.Forms.TextBox txtInvoiceID;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmInvoiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCostPrice;
    }
}