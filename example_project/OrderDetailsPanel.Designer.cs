namespace Example_Project
{
    partial class OrderDetailsPanel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.label_title = new System.Windows.Forms.Label();
            this.panel_info = new System.Windows.Forms.Panel();
            this.table_info = new System.Windows.Forms.TableLayoutPanel();
            this.label_orderId = new System.Windows.Forms.Label();
            this.label_orderDate = new System.Windows.Forms.Label();
            this.label_totalPrice = new System.Windows.Forms.Label();
            this.label_worker = new System.Windows.Forms.Label();
            this.label_orderType = new System.Windows.Forms.Label();
            this.label_itemsTitle = new System.Windows.Forms.Label();
            this.panel_list = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.flow_buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel_info.SuspendLayout();
            this.table_info.SuspendLayout();
            this.panel_list.SuspendLayout();
            this.flow_buttons.SuspendLayout();
            this.SuspendLayout();
            //
            // label_title
            //
            this.label_title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_title.AutoSize = false;
            this.label_title.Size = new System.Drawing.Size(906, 58);
            this.label_title.Tag = "title";
            this.label_title.Text = "פרטי הזמנה";
            this.label_title.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label_title.Name = "label_title";
            this.label_title.TabIndex = 0;
            //
            // panel_info
            //
            this.panel_info.Controls.Add(this.table_info);
            this.panel_info.AutoSize = true;
            this.panel_info.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_info.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.panel_info.Tag = "card";
            this.panel_info.Name = "panel_info";
            this.panel_info.TabIndex = 1;
            //
            // table_info
            //
            this.table_info.AutoSize = true;
            this.table_info.ColumnCount = 2;
            this.table_info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_info.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_info.Controls.Add(this.label_orderId, 0, 0);
            this.table_info.Controls.Add(this.label_orderDate, 1, 0);
            this.table_info.Controls.Add(this.label_totalPrice, 0, 1);
            this.table_info.Controls.Add(this.label_worker, 1, 1);
            this.table_info.Controls.Add(this.label_orderType, 0, 2);
            this.table_info.Dock = System.Windows.Forms.DockStyle.Top;
            this.table_info.RowCount = 3;
            this.table_info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_info.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_info.Name = "table_info";
            this.table_info.TabIndex = 2;
            //
            // label_orderId
            //
            this.label_orderId.AutoSize = true;
            this.label_orderId.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.label_orderId.Text = "מספר הזמנה:";
            this.label_orderId.Name = "label_orderId";
            this.label_orderId.TabIndex = 3;
            //
            // label_orderDate
            //
            this.label_orderDate.AutoSize = true;
            this.label_orderDate.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.label_orderDate.Text = "תאריך:";
            this.label_orderDate.Name = "label_orderDate";
            this.label_orderDate.TabIndex = 4;
            //
            // label_totalPrice
            //
            this.label_totalPrice.AutoSize = true;
            this.label_totalPrice.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.label_totalPrice.Text = "סה\"כ:";
            this.label_totalPrice.Name = "label_totalPrice";
            this.label_totalPrice.TabIndex = 5;
            //
            // label_worker
            //
            this.label_worker.AutoSize = true;
            this.label_worker.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.label_worker.Text = "עובד:";
            this.label_worker.Name = "label_worker";
            this.label_worker.TabIndex = 6;
            //
            // label_orderType
            //
            this.label_orderType.AutoSize = true;
            this.label_orderType.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.label_orderType.Text = "סוג:";
            this.label_orderType.Name = "label_orderType";
            this.label_orderType.TabIndex = 7;
            //
            // label_itemsTitle
            //
            this.label_itemsTitle.AutoSize = false;
            this.label_itemsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_itemsTitle.Size = new System.Drawing.Size(906, 50);
            this.label_itemsTitle.Tag = "subtitle";
            this.label_itemsTitle.Text = "פריטים בהזמנה";
            this.label_itemsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label_itemsTitle.Name = "label_itemsTitle";
            this.label_itemsTitle.TabIndex = 8;
            //
            // panel_list
            //
            this.panel_list.Controls.Add(this.dataGridView1);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Padding = new System.Windows.Forms.Padding(1);
            this.panel_list.Tag = "card";
            this.panel_list.Name = "panel_list";
            this.panel_list.TabIndex = 9;
            //
            // dataGridView1
            //
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.TabIndex = 10;
            //
            // flow_buttons
            //
            this.flow_buttons.Controls.Add(this.back);
            this.flow_buttons.AutoSize = true;
            this.flow_buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flow_buttons.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flow_buttons.Name = "flow_buttons";
            this.flow_buttons.TabIndex = 11;
            //
            // back
            //
            this.back.AutoSize = true;
            this.back.Text = "חזרה";
            this.back.Click += new System.EventHandler(this.back_Click);
            this.back.Name = "back";
            this.back.TabIndex = 12;
            //
            // OrderDetailsPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.flow_buttons);
            this.Controls.Add(this.label_itemsTitle);
            this.Controls.Add(this.panel_info);
            this.Controls.Add(this.label_title);
            this.Name = "OrderDetailsPanel";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(954, 700);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel_info.ResumeLayout(false);
            this.panel_info.PerformLayout();
            this.table_info.ResumeLayout(false);
            this.table_info.PerformLayout();
            this.panel_list.ResumeLayout(false);
            this.panel_list.PerformLayout();
            this.flow_buttons.ResumeLayout(false);
            this.flow_buttons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_title;
        private System.Windows.Forms.Panel panel_info;
        private System.Windows.Forms.TableLayoutPanel table_info;
        private System.Windows.Forms.Label label_orderId;
        private System.Windows.Forms.Label label_orderDate;
        private System.Windows.Forms.Label label_totalPrice;
        private System.Windows.Forms.Label label_worker;
        private System.Windows.Forms.Label label_orderType;
        private System.Windows.Forms.Label label_itemsTitle;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.FlowLayoutPanel flow_buttons;
        private System.Windows.Forms.Button back;
    }
}
