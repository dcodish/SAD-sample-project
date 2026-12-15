namespace Example_Project
{
    partial class CreateWorkerPanel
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
            this.label3 = new System.Windows.Forms.Label();
            this.panel_card = new System.Windows.Forms.Panel();
            this.table_fields = new System.Windows.Forms.TableLayoutPanel();
            this.ID_label = new System.Windows.Forms.Label();
            this.ID_textBox = new System.Windows.Forms.TextBox();
            this.Name_label1 = new System.Windows.Forms.Label();
            this.Name_textBox = new System.Windows.Forms.TextBox();
            this.Job_label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.flow_buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.Add_button = new System.Windows.Forms.Button();
            this.button_back = new System.Windows.Forms.Button();
            this.panel_card.SuspendLayout();
            this.table_fields.SuspendLayout();
            this.flow_buttons.SuspendLayout();
            this.SuspendLayout();
            //
            // label3
            //
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.AutoSize = false;
            this.label3.Size = new System.Drawing.Size(906, 58);
            this.label3.Tag = "title";
            this.label3.Text = "עובד חדש";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label3.Name = "label3";
            this.label3.TabIndex = 0;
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
            this.table_fields.Controls.Add(this.ID_label, 0, 0);
            this.table_fields.Controls.Add(this.ID_textBox, 1, 0);
            this.table_fields.Controls.Add(this.Name_label1, 0, 1);
            this.table_fields.Controls.Add(this.Name_textBox, 1, 1);
            this.table_fields.Controls.Add(this.Job_label2, 0, 2);
            this.table_fields.Controls.Add(this.comboBox1, 1, 2);
            this.table_fields.Dock = System.Windows.Forms.DockStyle.Top;
            this.table_fields.RowCount = 3;
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.Name = "table_fields";
            this.table_fields.TabIndex = 2;
            //
            // ID_label
            //
            this.ID_label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ID_label.AutoSize = true;
            this.ID_label.Text = "תעודת זהות";
            this.ID_label.Name = "ID_label";
            this.ID_label.TabIndex = 3;
            //
            // ID_textBox
            //
            this.ID_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.ID_textBox.MaxLength = 20;
            this.ID_textBox.Name = "ID_textBox";
            this.ID_textBox.TabIndex = 4;
            //
            // Name_label1
            //
            this.Name_label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.Name_label1.AutoSize = true;
            this.Name_label1.Text = "שם מלא";
            this.Name_label1.Name = "Name_label1";
            this.Name_label1.TabIndex = 5;
            //
            // Name_textBox
            //
            this.Name_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Name_textBox.MaxLength = 20;
            this.Name_textBox.Name = "Name_textBox";
            this.Name_textBox.TabIndex = 6;
            //
            // Job_label2
            //
            this.Job_label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.Job_label2.AutoSize = true;
            this.Job_label2.Text = "תפקיד";
            this.Job_label2.Name = "Job_label2";
            this.Job_label2.TabIndex = 7;
            //
            // comboBox1
            //
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.TabIndex = 8;
            //
            // flow_buttons
            //
            this.flow_buttons.Controls.Add(this.Add_button);
            this.flow_buttons.Controls.Add(this.button_back);
            this.flow_buttons.AutoSize = true;
            this.flow_buttons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flow_buttons.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.flow_buttons.Name = "flow_buttons";
            this.flow_buttons.TabIndex = 9;
            //
            // Add_button
            //
            this.Add_button.AutoSize = true;
            this.Add_button.Tag = "primary";
            this.Add_button.Text = "הוספה למערכת";
            this.Add_button.Click += new System.EventHandler(this.Add_button_Click);
            this.Add_button.Name = "Add_button";
            this.Add_button.TabIndex = 10;
            //
            // button_back
            //
            this.button_back.AutoSize = true;
            this.button_back.Text = "חזרה";
            this.button_back.Click += new System.EventHandler(this.button_back_Click);
            this.button_back.Name = "button_back";
            this.button_back.TabIndex = 11;
            //
            // CreateWorkerPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_card);
            this.Controls.Add(this.label3);
            this.Name = "CreateWorkerPanel";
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

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel_card;
        private System.Windows.Forms.TableLayoutPanel table_fields;
        private System.Windows.Forms.Label ID_label;
        private System.Windows.Forms.TextBox ID_textBox;
        private System.Windows.Forms.Label Name_label1;
        private System.Windows.Forms.TextBox Name_textBox;
        private System.Windows.Forms.Label Job_label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.FlowLayoutPanel flow_buttons;
        private System.Windows.Forms.Button Add_button;
        private System.Windows.Forms.Button button_back;
    }
}
