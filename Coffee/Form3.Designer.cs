namespace Coffee
{
    partial class Form3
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_clear1 = new System.Windows.Forms.Button();
            this.btn_neworder = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lvOrders = new System.Windows.Forms.ListView();
            this.lvitem = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvcateg = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvsize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvamount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblTotal = new System.Windows.Forms.Label();
            this.txt_summary = new System.Windows.Forms.RichTextBox();
            this.lblOrderCount = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AntiqueWhite;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblOrderCount);
            this.panel2.Controls.Add(this.txt_summary);
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.btn_clear1);
            this.panel2.Controls.Add(this.btn_neworder);
            this.panel2.Controls.Add(this.lvOrders);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(1, 76);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(489, 740);
            this.panel2.TabIndex = 12;
            // 
            // btn_clear1
            // 
            this.btn_clear1.BackColor = System.Drawing.Color.DarkRed;
            this.btn_clear1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_clear1.FlatAppearance.BorderSize = 2;
            this.btn_clear1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_clear1.Font = new System.Drawing.Font("Franklin Gothic Medium", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_clear1.ForeColor = System.Drawing.Color.White;
            this.btn_clear1.Location = new System.Drawing.Point(300, 691);
            this.btn_clear1.Name = "btn_clear1";
            this.btn_clear1.Size = new System.Drawing.Size(120, 31);
            this.btn_clear1.TabIndex = 10;
            this.btn_clear1.Text = "Exit";
            this.btn_clear1.UseVisualStyleBackColor = false;
            this.btn_clear1.Click += new System.EventHandler(this.btn_clear1_Click);
            // 
            // btn_neworder
            // 
            this.btn_neworder.BackColor = System.Drawing.Color.Green;
            this.btn_neworder.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_neworder.FlatAppearance.BorderSize = 2;
            this.btn_neworder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_neworder.Font = new System.Drawing.Font("Franklin Gothic Medium", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_neworder.ForeColor = System.Drawing.Color.White;
            this.btn_neworder.Location = new System.Drawing.Point(45, 691);
            this.btn_neworder.Name = "btn_neworder";
            this.btn_neworder.Size = new System.Drawing.Size(173, 31);
            this.btn_neworder.TabIndex = 9;
            this.btn_neworder.Text = "New Order";
            this.btn_neworder.UseVisualStyleBackColor = false;
            this.btn_neworder.Click += new System.EventHandler(this.btn_neworder_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SaddleBrown;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-2, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(492, 76);
            this.panel1.TabIndex = 11;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::Coffee.Properties.Resources.list;
            this.pictureBox1.Location = new System.Drawing.Point(24, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Medium", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(71, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order Summary Receipt";
            // 
            // lvOrders
            // 
            this.lvOrders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvitem,
            this.lvcateg,
            this.lvsize,
            this.lvamount});
            this.lvOrders.FullRowSelect = true;
            this.lvOrders.GridLines = true;
            this.lvOrders.HideSelection = false;
            this.lvOrders.Location = new System.Drawing.Point(-1, 149);
            this.lvOrders.Name = "lvOrders";
            this.lvOrders.Size = new System.Drawing.Size(488, 511);
            this.lvOrders.TabIndex = 12;
            this.lvOrders.UseCompatibleStateImageBehavior = false;
            this.lvOrders.View = System.Windows.Forms.View.Details;
            // 
            // lvitem
            // 
            this.lvitem.Text = "Item";
            this.lvitem.Width = 231;
            // 
            // lvcateg
            // 
            this.lvcateg.Text = "Category";
            this.lvcateg.Width = 98;
            // 
            // lvsize
            // 
            this.lvsize.Text = "Size";
            // 
            // lvamount
            // 
            this.lvamount.Text = "Amount";
            this.lvamount.Width = 304;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTotal.Location = new System.Drawing.Point(-1, 663);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(489, 19);
            this.lblTotal.TabIndex = 15;
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_summary
            // 
            this.txt_summary.Location = new System.Drawing.Point(-3, -1);
            this.txt_summary.Name = "txt_summary";
            this.txt_summary.ReadOnly = true;
            this.txt_summary.Size = new System.Drawing.Size(492, 151);
            this.txt_summary.TabIndex = 16;
            this.txt_summary.Text = "";
            // 
            // lblOrderCount
            // 
            this.lblOrderCount.BackColor = System.Drawing.Color.Moccasin;
            this.lblOrderCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOrderCount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderCount.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblOrderCount.Location = new System.Drawing.Point(-1, 644);
            this.lblOrderCount.Name = "lblOrderCount";
            this.lblOrderCount.Size = new System.Drawing.Size(489, 19);
            this.lblOrderCount.TabIndex = 17;
            this.lblOrderCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 811);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.closing);
            this.Load += new System.EventHandler(this.Form3_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_clear1;
        private System.Windows.Forms.Button btn_neworder;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView lvOrders;
        private System.Windows.Forms.ColumnHeader lvitem;
        private System.Windows.Forms.ColumnHeader lvcateg;
        private System.Windows.Forms.ColumnHeader lvsize;
        private System.Windows.Forms.ColumnHeader lvamount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.RichTextBox txt_summary;
        private System.Windows.Forms.Label lblOrderCount;
    }
}