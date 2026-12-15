namespace Example_Project
{
    partial class CreatePickupOrderPanel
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
            this.panel_card = new System.Windows.Forms.Panel();
            this.table_fields = new System.Windows.Forms.TableLayoutPanel();
            this.label_worker = new System.Windows.Forms.Label();
            this.comboBox_worker = new System.Windows.Forms.ComboBox();
            this.label_orderId = new System.Windows.Forms.Label();
            this.textBox_orderId = new System.Windows.Forms.TextBox();
            this.label_orderDate = new System.Windows.Forms.Label();
            this.dateTimePicker_orderDate = new System.Windows.Forms.DateTimePicker();
            this.label_totalPrice = new System.Windows.Forms.Label();
            this.textBox_totalPrice = new System.Windows.Forms.TextBox();
            this.label_pickupTime = new System.Windows.Forms.Label();
            this.dateTimePicker_pickupTime = new System.Windows.Forms.DateTimePicker();
            this.label_branch = new System.Windows.Forms.Label();
            this.textBox_branch = new System.Windows.Forms.TextBox();
            this.flow_buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.Add_button = new System.Windows.Forms.Button();
            this.button_back = new System.Windows.Forms.Button();
            this.panel_card.SuspendLayout();
            this.table_fields.SuspendLayout();
            this.flow_buttons.SuspendLayout();
            this.SuspendLayout();
            //
            // label_title
            //
            this.label_title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_title.AutoSize = false;
            this.label_title.Size = new System.Drawing.Size(906, 58);
            this.label_title.Tag = "title";
            this.label_title.Text = "הזמנת איסוף חדשה";
            this.label_title.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label_title.Name = "label_title";
            this.label_title.TabIndex = 0;
            //
            // panel_card
            //
            this.panel_card.Controls.Add(this.flow_buttons);
            this.panel_card.Controls.Add(this.table_fields);
            this.panel_card.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_card.Padding = new System.Windows.Forms.Padding(24);
            this.panel_card.Size = new System.Drawing.Size(560, 594);
            this.panel_card.Tag = "card";
            this.panel_card.Name = "panel_card";
            this.panel_card.TabIndex = 1;
            //
            // table_fields
            //
            this.table_fields.AutoSize = true;
            this.table_fields.ColumnCount = 2;
            this.table_fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.table_fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table_fields.Controls.Add(this.label_worker, 0, 0);
            this.table_fields.Controls.Add(this.comboBox_worker, 1, 0);
            this.table_fields.Controls.Add(this.label_orderId, 0, 1);
            this.table_fields.Controls.Add(this.textBox_orderId, 1, 1);
            this.table_fields.Controls.Add(this.label_orderDate, 0, 2);
            this.table_fields.Controls.Add(this.dateTimePicker_orderDate, 1, 2);
            this.table_fields.Controls.Add(this.label_totalPrice, 0, 3);
            this.table_fields.Controls.Add(this.textBox_totalPrice, 1, 3);
            this.table_fields.Controls.Add(this.label_pickupTime, 0, 4);
            this.table_fields.Controls.Add(this.dateTimePicker_pickupTime, 1, 4);
            this.table_fields.Controls.Add(this.label_branch, 0, 5);
            this.table_fields.Controls.Add(this.textBox_branch, 1, 5);
            this.table_fields.Dock = System.Windows.Forms.DockStyle.Top;
            this.table_fields.RowCount = 6;
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.Name = "table_fields";
            this.table_fields.TabIndex = 2;
            //
            // label_worker
            //
            this.label_worker.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_worker.AutoSize = true;
            this.label_worker.Text = "עובד";
            this.label_worker.Name = "label_worker";
            this.label_worker.TabIndex = 3;
            //
            // comboBox_worker
            //
            this.comboBox_worker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox_worker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_worker.FormattingEnabled = true;
            this.comboBox_worker.Name = "comboBox_worker";
            this.comboBox_worker.TabIndex = 4;
            //
            // label_orderId
            //
            this.label_orderId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_orderId.AutoSize = true;
            this.label_orderId.Text = "מספר הזמנה";
            this.label_orderId.Name = "label_orderId";
            this.label_orderId.TabIndex = 5;
            //
            // textBox_orderId
            //
            this.textBox_orderId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_orderId.Name = "textBox_orderId";
            this.textBox_orderId.TabIndex = 6;
            //
            // label_orderDate
            //
            this.label_orderDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_orderDate.AutoSize = true;
            this.label_orderDate.Text = "תאריך הזמנה";
            this.label_orderDate.Name = "label_orderDate";
            this.label_orderDate.TabIndex = 7;
            //
            // dateTimePicker_orderDate
            //
            this.dateTimePicker_orderDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_orderDate.Name = "dateTimePicker_orderDate";
            this.dateTimePicker_orderDate.TabIndex = 8;
            //
            // label_totalPrice
            //
            this.label_totalPrice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_totalPrice.AutoSize = true;
            this.label_totalPrice.Text = "מחיר כולל";
            this.label_totalPrice.Name = "label_totalPrice";
            this.label_totalPrice.TabIndex = 9;
            //
            // textBox_totalPrice
            //
            this.textBox_totalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_totalPrice.Name = "textBox_totalPrice";
            this.textBox_totalPrice.TabIndex = 10;
            //
            // label_pickupTime
            //
            this.label_pickupTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_pickupTime.AutoSize = true;
            this.label_pickupTime.Text = "מועד איסוף";
            this.label_pickupTime.Name = "label_pickupTime";
            this.label_pickupTime.TabIndex = 11;
            //
            // dateTimePicker_pickupTime
            //
            this.dateTimePicker_pickupTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker_pickupTime.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dateTimePicker_pickupTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_pickupTime.Name = "dateTimePicker_pickupTime";
            this.dateTimePicker_pickupTime.TabIndex = 12;
            //
            // label_branch
            //
            this.label_branch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_branch.AutoSize = true;
            this.label_branch.Text = "סניף";
            this.label_branch.Name = "label_branch";
            this.label_branch.TabIndex = 13;
            //
            // textBox_branch
            //
            this.textBox_branch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_branch.MaxLength = 50;
            this.textBox_branch.Name = "textBox_branch";
            this.textBox_branch.TabIndex = 14;
            //
            // flow_buttons
            //
            this.flow_buttons.Controls.Add(this.Add_button);
            this.flow_buttons.Controls.Add(this.button_back);
            this.flow_buttons.AutoSize = true;
            this.flow_buttons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flow_buttons.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flow_buttons.Name = "flow_buttons";
            this.flow_buttons.TabIndex = 15;
            //
            // Add_button
            //
            this.Add_button.AutoSize = true;
            this.Add_button.Tag = "primary";
            this.Add_button.Text = "הוספת הזמנה";
            this.Add_button.Click += new System.EventHandler(this.Add_button_Click);
            this.Add_button.Name = "Add_button";
            this.Add_button.TabIndex = 16;
            //
            // button_back
            //
            this.button_back.AutoSize = true;
            this.button_back.Text = "חזרה";
            this.button_back.Click += new System.EventHandler(this.button_back_Click);
            this.button_back.Name = "button_back";
            this.button_back.TabIndex = 17;
            //
            // CreatePickupOrderPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_card);
            this.Controls.Add(this.label_title);
            this.Name = "CreatePickupOrderPanel";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(954, 700);
            this.panel_card.ResumeLayout(false);
            this.panel_card.PerformLayout();
            this.table_fields.ResumeLayout(false);
            this.table_fields.PerformLayout();
            this.flow_buttons.ResumeLayout(false);
            this.flow_buttons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_title;
        private System.Windows.Forms.Panel panel_card;
        private System.Windows.Forms.TableLayoutPanel table_fields;
        private System.Windows.Forms.Label label_worker;
        private System.Windows.Forms.ComboBox comboBox_worker;
        private System.Windows.Forms.Label label_orderId;
        private System.Windows.Forms.TextBox textBox_orderId;
        private System.Windows.Forms.Label label_orderDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_orderDate;
        private System.Windows.Forms.Label label_totalPrice;
        private System.Windows.Forms.TextBox textBox_totalPrice;
        private System.Windows.Forms.Label label_pickupTime;
        private System.Windows.Forms.DateTimePicker dateTimePicker_pickupTime;
        private System.Windows.Forms.Label label_branch;
        private System.Windows.Forms.TextBox textBox_branch;
        private System.Windows.Forms.FlowLayoutPanel flow_buttons;
        private System.Windows.Forms.Button Add_button;
        private System.Windows.Forms.Button button_back;
    }
}
