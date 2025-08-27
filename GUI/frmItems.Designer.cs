namespace GUI
{
    partial class frmItems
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmItems));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtnNew = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tsbtnExit = new System.Windows.Forms.ToolStripButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelItemID = new System.Windows.Forms.Label();
            this.labelItemName = new System.Windows.Forms.Label();
            this.labelItemSalesPrice = new System.Windows.Forms.Label();
            this.labelItemCostPrice = new System.Windows.Forms.Label();
            this.txtItemCostPrice = new System.Windows.Forms.TextBox();
            this.txtItemID = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.labelCreationDate = new System.Windows.Forms.Label();
            this.labelBarcode = new System.Windows.Forms.Label();
            this.txtItemSalesPrice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearchByName = new System.Windows.Forms.TextBox();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.dtpCreationDate = new System.Windows.Forms.DateTimePicker();
            this.txtSearchID = new System.Windows.Forms.TextBox();
            this.dgvItemsList = new System.Windows.Forms.DataGridView();
            this.clmItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmItemSalesPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmItemCostPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCreationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnNew,
            this.tsbtnSave,
            this.tsbtnExit});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(980, 136);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtnNew
            // 
            this.tsbtnNew.AutoSize = false;
            this.tsbtnNew.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnNew.Image")));
            this.tsbtnNew.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnNew.Name = "tsbtnNew";
            this.tsbtnNew.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tsbtnNew.Size = new System.Drawing.Size(110, 100);
            this.tsbtnNew.Text = "New";
            this.tsbtnNew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtnNew.Click += new System.EventHandler(this.tsbtnNew_Click);
            // 
            // tsbtnSave
            // 
            this.tsbtnSave.AutoSize = false;
            this.tsbtnSave.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnSave.Image")));
            this.tsbtnSave.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSave.Name = "tsbtnSave";
            this.tsbtnSave.Size = new System.Drawing.Size(110, 100);
            this.tsbtnSave.Text = "Save";
            this.tsbtnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtnSave.Click += new System.EventHandler(this.tsbtnSave_Click);
            // 
            // tsbtnExit
            // 
            this.tsbtnExit.AutoSize = false;
            this.tsbtnExit.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnExit.Image")));
            this.tsbtnExit.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnExit.Name = "tsbtnExit";
            this.tsbtnExit.Size = new System.Drawing.Size(110, 100);
            this.tsbtnExit.Text = "Exit";
            this.tsbtnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtnExit.Click += new System.EventHandler(this.tsbtnExit_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.01563F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.98438F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 97F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 374F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tableLayoutPanel1.Controls.Add(this.labelItemID, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelItemName, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelItemSalesPrice, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelItemCostPrice, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtItemCostPrice, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtItemID, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtItemName, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelCreationDate, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelBarcode, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtItemSalesPrice, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label2, 3, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtSearchByName, 4, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtBarcode, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.dtpCreationDate, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtSearchID, 1, 5);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 131);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.42857F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.57143F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(980, 204);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // labelItemID
            // 
            this.labelItemID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelItemID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelItemID.Location = new System.Drawing.Point(857, 11);
            this.labelItemID.Name = "labelItemID";
            this.labelItemID.Size = new System.Drawing.Size(120, 28);
            this.labelItemID.TabIndex = 0;
            this.labelItemID.Text = "رقم المنتج :";
            this.labelItemID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelItemID.Click += new System.EventHandler(this.labelItemID_Click);
            // 
            // labelItemName
            // 
            this.labelItemName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelItemName.Location = new System.Drawing.Point(857, 48);
            this.labelItemName.Name = "labelItemName";
            this.labelItemName.Size = new System.Drawing.Size(120, 28);
            this.labelItemName.TabIndex = 0;
            this.labelItemName.Text = "اسم السلعة :";
            this.labelItemName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelItemName.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelItemSalesPrice
            // 
            this.labelItemSalesPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelItemSalesPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelItemSalesPrice.Location = new System.Drawing.Point(857, 83);
            this.labelItemSalesPrice.Name = "labelItemSalesPrice";
            this.labelItemSalesPrice.Size = new System.Drawing.Size(120, 28);
            this.labelItemSalesPrice.TabIndex = 0;
            this.labelItemSalesPrice.Text = "سعر بيع السلعة :";
            this.labelItemSalesPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelItemSalesPrice.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelItemCostPrice
            // 
            this.labelItemCostPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelItemCostPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelItemCostPrice.Location = new System.Drawing.Point(857, 119);
            this.labelItemCostPrice.Name = "labelItemCostPrice";
            this.labelItemCostPrice.Size = new System.Drawing.Size(120, 28);
            this.labelItemCostPrice.TabIndex = 0;
            this.labelItemCostPrice.Text = "كلفة السلعة :";
            this.labelItemCostPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelItemCostPrice.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtItemCostPrice
            // 
            this.txtItemCostPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemCostPrice.Location = new System.Drawing.Point(675, 120);
            this.txtItemCostPrice.Name = "txtItemCostPrice";
            this.txtItemCostPrice.Size = new System.Drawing.Size(176, 26);
            this.txtItemCostPrice.TabIndex = 1;
            // 
            // txtItemID
            // 
            this.txtItemID.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtItemID.Location = new System.Drawing.Point(747, 8);
            this.txtItemID.Name = "txtItemID";
            this.txtItemID.Size = new System.Drawing.Size(104, 26);
            this.txtItemID.TabIndex = 1;
            // 
            // txtItemName
            // 
            this.txtItemName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemName.Location = new System.Drawing.Point(675, 49);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(176, 26);
            this.txtItemName.TabIndex = 1;
            // 
            // labelCreationDate
            // 
            this.labelCreationDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCreationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCreationDate.Location = new System.Drawing.Point(558, 48);
            this.labelCreationDate.Name = "labelCreationDate";
            this.labelCreationDate.Size = new System.Drawing.Size(91, 28);
            this.labelCreationDate.TabIndex = 0;
            this.labelCreationDate.Text = "تاريخ الادخال :";
            this.labelCreationDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelCreationDate.Click += new System.EventHandler(this.label4_Click);
            // 
            // labelBarcode
            // 
            this.labelBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.labelBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBarcode.Location = new System.Drawing.Point(558, 83);
            this.labelBarcode.Name = "labelBarcode";
            this.labelBarcode.Size = new System.Drawing.Size(91, 28);
            this.labelBarcode.TabIndex = 0;
            this.labelBarcode.Text = "الباركود :";
            this.labelBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelBarcode.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtItemSalesPrice
            // 
            this.txtItemSalesPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemSalesPrice.Location = new System.Drawing.Point(675, 84);
            this.txtItemSalesPrice.Name = "txtItemSalesPrice";
            this.txtItemSalesPrice.Size = new System.Drawing.Size(176, 26);
            this.txtItemSalesPrice.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(857, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "رقم المنتج :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(558, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "اسم السلعة :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtSearchByName
            // 
            this.txtSearchByName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchByName.Location = new System.Drawing.Point(184, 165);
            this.txtSearchByName.Name = "txtSearchByName";
            this.txtSearchByName.Size = new System.Drawing.Size(368, 26);
            this.txtSearchByName.TabIndex = 3;
            this.txtSearchByName.TextChanged += new System.EventHandler(this.txtSearchByName_TextChanged);
            this.txtSearchByName.DoubleClick += new System.EventHandler(this.txtSearchByName_TextChanged);
            // 
            // txtBarcode
            // 
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Location = new System.Drawing.Point(184, 84);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(368, 26);
            this.txtBarcode.TabIndex = 3;
            // 
            // dtpCreationDate
            // 
            this.dtpCreationDate.CustomFormat = "dd/mm/yyyy";
            this.dtpCreationDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCreationDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreationDate.Location = new System.Drawing.Point(184, 49);
            this.dtpCreationDate.Name = "dtpCreationDate";
            this.dtpCreationDate.RightToLeftLayout = true;
            this.dtpCreationDate.Size = new System.Drawing.Size(368, 26);
            this.dtpCreationDate.TabIndex = 4;
            // 
            // txtSearchID
            // 
            this.txtSearchID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchID.Location = new System.Drawing.Point(675, 165);
            this.txtSearchID.Name = "txtSearchID";
            this.txtSearchID.Size = new System.Drawing.Size(176, 26);
            this.txtSearchID.TabIndex = 3;
            this.txtSearchID.TextChanged += new System.EventHandler(this.txtSearchID_TextChanged);
            this.txtSearchID.DoubleClick += new System.EventHandler(this.txtSearchID_TextChanged);
            // 
            // dgvItemsList
            // 
            this.dgvItemsList.AllowUserToAddRows = false;
            this.dgvItemsList.AllowUserToDeleteRows = false;
            this.dgvItemsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItemsList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItemsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItemsList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmItemID,
            this.clmBarcode,
            this.clmItemName,
            this.clmItemSalesPrice,
            this.clmItemCostPrice,
            this.clmCreationDate});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvItemsList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItemsList.Location = new System.Drawing.Point(0, 336);
            this.dgvItemsList.Name = "dgvItemsList";
            this.dgvItemsList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItemsList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvItemsList.RowHeadersWidth = 62;
            this.dgvItemsList.RowTemplate.Height = 28;
            this.dgvItemsList.Size = new System.Drawing.Size(980, 221);
            this.dgvItemsList.TabIndex = 3;
            this.dgvItemsList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemsList_CellContentClick);
            this.dgvItemsList.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemsList_CellContentClick);
            this.dgvItemsList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItemsList_CellContentClick);
            // 
            // clmItemID
            // 
            this.clmItemID.DataPropertyName = "ItemID";
            this.clmItemID.HeaderText = "رقم المنتج ";
            this.clmItemID.MinimumWidth = 8;
            this.clmItemID.Name = "clmItemID";
            this.clmItemID.ReadOnly = true;
            this.clmItemID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // clmBarcode
            // 
            this.clmBarcode.DataPropertyName = "Barcode";
            this.clmBarcode.HeaderText = "الباركود";
            this.clmBarcode.MinimumWidth = 8;
            this.clmBarcode.Name = "clmBarcode";
            this.clmBarcode.ReadOnly = true;
            // 
            // clmItemName
            // 
            this.clmItemName.DataPropertyName = "ItemName";
            this.clmItemName.HeaderText = "اسم السلعة";
            this.clmItemName.MinimumWidth = 8;
            this.clmItemName.Name = "clmItemName";
            this.clmItemName.ReadOnly = true;
            // 
            // clmItemSalesPrice
            // 
            this.clmItemSalesPrice.DataPropertyName = "ItemSalesPrice";
            this.clmItemSalesPrice.HeaderText = "سعر بيع السلعة";
            this.clmItemSalesPrice.MinimumWidth = 8;
            this.clmItemSalesPrice.Name = "clmItemSalesPrice";
            this.clmItemSalesPrice.ReadOnly = true;
            // 
            // clmItemCostPrice
            // 
            this.clmItemCostPrice.DataPropertyName = "ItemCostPrice";
            this.clmItemCostPrice.HeaderText = "كلفة السلعة";
            this.clmItemCostPrice.MinimumWidth = 8;
            this.clmItemCostPrice.Name = "clmItemCostPrice";
            this.clmItemCostPrice.ReadOnly = true;
            // 
            // clmCreationDate
            // 
            this.clmCreationDate.DataPropertyName = "CreationDate";
            this.clmCreationDate.HeaderText = "تاريخ الأدخال";
            this.clmCreationDate.MinimumWidth = 8;
            this.clmCreationDate.Name = "clmCreationDate";
            this.clmCreationDate.ReadOnly = true;
            // 
            // frmItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 558);
            this.Controls.Add(this.dgvItemsList);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmItems";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmItems";
            this.Load += new System.EventHandler(this.frmItems_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtnNew;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripButton tsbtnExit;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelItemID;
        private System.Windows.Forms.Label labelItemName;
        private System.Windows.Forms.Label labelItemSalesPrice;
        private System.Windows.Forms.Label labelItemCostPrice;
        private System.Windows.Forms.Label labelCreationDate;
        private System.Windows.Forms.TextBox txtItemID;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtItemSalesPrice;
        private System.Windows.Forms.TextBox txtItemCostPrice;
        private System.Windows.Forms.Label labelBarcode;
        private System.Windows.Forms.TextBox txtSearchByName;
        private System.Windows.Forms.DataGridView dgvItemsList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearchID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.DateTimePicker dtpCreationDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmItemSalesPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmItemCostPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCreationDate;
    }
}