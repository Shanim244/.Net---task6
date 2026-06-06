namespace Task6Part2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dvgItem = new DataGridView();
            tbAboveThePrice = new TextBox();
            btnCencelFil = new Button();
            btnFilter = new Button();
            groupBox1 = new GroupBox();
            btnDelete = new Button();
            tbCode = new TextBox();
            groupBox2 = new GroupBox();
            btnInsert = new Button();
            tbPrice = new TextBox();
            tbDescription = new TextBox();
            tbName = new TextBox();
            btnUpdateDataBase = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgItem).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dvgItem
            // 
            dvgItem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgItem.Location = new Point(26, 33);
            dvgItem.Name = "dvgItem";
            dvgItem.RowHeadersWidth = 51;
            dvgItem.Size = new Size(867, 289);
            dvgItem.TabIndex = 0;
            dvgItem.CellContentClick += dvgItem_CellContentClick;
            // 
            // tbAboveThePrice
            // 
            tbAboveThePrice.Location = new Point(953, 54);
            tbAboveThePrice.Name = "tbAboveThePrice";
            tbAboveThePrice.Size = new Size(208, 27);
            tbAboveThePrice.TabIndex = 1;
            tbAboveThePrice.Text = "Above the price for filtering";
            // 
            // btnCencelFil
            // 
            btnCencelFil.Location = new Point(923, 105);
            btnCencelFil.Name = "btnCencelFil";
            btnCencelFil.Size = new Size(133, 98);
            btnCencelFil.TabIndex = 2;
            btnCencelFil.Text = "cancel filter";
            btnCencelFil.UseVisualStyleBackColor = true;
            btnCencelFil.Click += btnCencelFil_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(1081, 105);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(130, 98);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(tbCode);
            groupBox1.Location = new Point(26, 339);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(351, 127);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Delete Item";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(25, 69);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(288, 37);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // tbCode
            // 
            tbCode.Location = new Point(83, 36);
            tbCode.Name = "tbCode";
            tbCode.Size = new Size(125, 27);
            tbCode.TabIndex = 0;
            tbCode.Text = "Code";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnInsert);
            groupBox2.Controls.Add(tbPrice);
            groupBox2.Controls.Add(tbDescription);
            groupBox2.Controls.Add(tbName);
            groupBox2.Location = new Point(436, 339);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(468, 127);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Insert Item";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(121, 77);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(222, 29);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(332, 35);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(125, 27);
            tbPrice.TabIndex = 2;
            tbPrice.Text = "Price";
            tbPrice.TextChanged += tbPrice_TextChanged;
            // 
            // tbDescription
            // 
            tbDescription.Location = new Point(171, 35);
            tbDescription.Name = "tbDescription";
            tbDescription.Size = new Size(125, 27);
            tbDescription.TabIndex = 1;
            tbDescription.Text = "Description";
            // 
            // tbName
            // 
            tbName.Location = new Point(6, 36);
            tbName.Name = "tbName";
            tbName.Size = new Size(125, 27);
            tbName.TabIndex = 0;
            tbName.Text = "Name";
            // 
            // btnUpdateDataBase
            // 
            btnUpdateDataBase.Location = new Point(953, 292);
            btnUpdateDataBase.Name = "btnUpdateDataBase";
            btnUpdateDataBase.Size = new Size(258, 86);
            btnUpdateDataBase.TabIndex = 6;
            btnUpdateDataBase.Text = "Update Data Base";
            btnUpdateDataBase.UseVisualStyleBackColor = true;
            btnUpdateDataBase.Click += btnUpdateDataBase_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 506);
            Controls.Add(btnUpdateDataBase);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnFilter);
            Controls.Add(btnCencelFil);
            Controls.Add(tbAboveThePrice);
            Controls.Add(dvgItem);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dvgItem).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dvgItem;
        private TextBox tbAboveThePrice;
        private Button btnCencelFil;
        private Button btnFilter;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnDelete;
        private TextBox tbCode;
        private Button btnInsert;
        private TextBox tbPrice;
        private TextBox tbDescription;
        private TextBox tbName;
        private Button btnUpdateDataBase;
    }
}
