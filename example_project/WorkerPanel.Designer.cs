namespace Example_Project
{
    partial class WorkerPanel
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
            this.panel_details = new System.Windows.Forms.Panel();
            this.label_details = new System.Windows.Forms.Label();
            this.table_fields = new System.Windows.Forms.TableLayoutPanel();
            this.label_id = new System.Windows.Forms.Label();
            this.textBox_id = new System.Windows.Forms.TextBox();
            this.label_name = new System.Windows.Forms.Label();
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.label_job = new System.Windows.Forms.Label();
            this.comboBox_job = new System.Windows.Forms.ComboBox();
            this.flow_buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.button_save = new System.Windows.Forms.Button();
            this.button_delete = new System.Windows.Forms.Button();
            this.button_clear = new System.Windows.Forms.Button();
            this.button_back = new System.Windows.Forms.Button();
            this.panel_gap = new System.Windows.Forms.Panel();
            this.panel_list = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.column_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.column_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.column_job = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.panel_details.SuspendLayout();
            this.table_fields.SuspendLayout();
            this.flow_buttons.SuspendLayout();
            this.panel_gap.SuspendLayout();
            this.panel_list.SuspendLayout();
            this.SuspendLayout();
            //
            // label_title
            //
            this.label_title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_title.AutoSize = false;
            this.label_title.Size = new System.Drawing.Size(906, 58);
            this.label_title.Tag = "title";
            this.label_title.Text = "ניהול עובדים";
            this.label_title.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label_title.Name = "label_title";
            this.label_title.TabIndex = 0;
            //
            // panel_details
            //
            this.panel_details.Controls.Add(this.flow_buttons);
            this.panel_details.Controls.Add(this.table_fields);
            this.panel_details.Controls.Add(this.label_details);
            this.panel_details.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_details.Padding = new System.Windows.Forms.Padding(20);
            this.panel_details.Size = new System.Drawing.Size(350, 594);
            this.panel_details.Tag = "card";
            this.panel_details.Name = "panel_details";
            this.panel_details.TabIndex = 1;
            //
            // label_details
            //
            this.label_details.AutoSize = false;
            this.label_details.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_details.Size = new System.Drawing.Size(310, 42);
            this.label_details.Tag = "subtitle";
            this.label_details.Text = "עובד חדש";
            this.label_details.Name = "label_details";
            this.label_details.TabIndex = 2;
            //
            // table_fields
            //
            this.table_fields.AutoSize = true;
            this.table_fields.ColumnCount = 2;
            this.table_fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.table_fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table_fields.Controls.Add(this.label_id, 0, 0);
            this.table_fields.Controls.Add(this.textBox_id, 1, 0);
            this.table_fields.Controls.Add(this.label_name, 0, 1);
            this.table_fields.Controls.Add(this.textBox_name, 1, 1);
            this.table_fields.Controls.Add(this.label_job, 0, 2);
            this.table_fields.Controls.Add(this.comboBox_job, 1, 2);
            this.table_fields.Dock = System.Windows.Forms.DockStyle.Top;
            this.table_fields.RowCount = 3;
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.table_fields.Name = "table_fields";
            this.table_fields.TabIndex = 3;
            //
            // label_id
            //
            this.label_id.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_id.AutoSize = true;
            this.label_id.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
            this.label_id.Text = "תעודת זהות";
            this.label_id.Name = "label_id";
            this.label_id.TabIndex = 4;
            //
            // textBox_id
            //
            this.textBox_id.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_id.MaxLength = 20;
            this.textBox_id.Name = "textBox_id";
            this.textBox_id.TabIndex = 5;
            //
            // label_name
            //
            this.label_name.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_name.AutoSize = true;
            this.label_name.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
            this.label_name.Text = "שם מלא";
            this.label_name.Name = "label_name";
            this.label_name.TabIndex = 6;
            //
            // textBox_name
            //
            this.textBox_name.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox_name.MaxLength = 20;
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.TabIndex = 7;
            //
            // label_job
            //
            this.label_job.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label_job.AutoSize = true;
            this.label_job.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
            this.label_job.Text = "תפקיד";
            this.label_job.Name = "label_job";
            this.label_job.TabIndex = 8;
            //
            // comboBox_job
            //
            this.comboBox_job.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox_job.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_job.FormattingEnabled = true;
            this.comboBox_job.Name = "comboBox_job";
            this.comboBox_job.TabIndex = 9;
            //
            // flow_buttons
            //
            this.flow_buttons.Controls.Add(this.button_save);
            this.flow_buttons.Controls.Add(this.button_delete);
            this.flow_buttons.Controls.Add(this.button_clear);
            this.flow_buttons.Controls.Add(this.button_back);
            this.flow_buttons.AutoSize = true;
            this.flow_buttons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flow_buttons.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.flow_buttons.Name = "flow_buttons";
            this.flow_buttons.TabIndex = 10;
            //
            // button_save
            //
            this.button_save.AutoSize = true;
            this.button_save.Tag = "primary";
            this.button_save.Text = "שמירה";
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            this.button_save.Name = "button_save";
            this.button_save.TabIndex = 11;
            //
            // button_delete
            //
            this.button_delete.AutoSize = true;
            this.button_delete.Tag = "danger";
            this.button_delete.Text = "מחיקה";
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            this.button_delete.Name = "button_delete";
            this.button_delete.TabIndex = 12;
            //
            // button_clear
            //
            this.button_clear.AutoSize = true;
            this.button_clear.Text = "עובד חדש";
            this.button_clear.Click += new System.EventHandler(this.button_clear_Click);
            this.button_clear.Name = "button_clear";
            this.button_clear.TabIndex = 13;
            //
            // button_back
            //
            this.button_back.AutoSize = true;
            this.button_back.Text = "חזרה";
            this.button_back.Click += new System.EventHandler(this.button_back_Click);
            this.button_back.Name = "button_back";
            this.button_back.TabIndex = 14;
            //
            // panel_gap
            //
            this.panel_gap.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_gap.Size = new System.Drawing.Size(20, 594);
            this.panel_gap.Name = "panel_gap";
            this.panel_gap.TabIndex = 15;
            //
            // panel_list
            //
            this.panel_list.Controls.Add(this.grid);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Padding = new System.Windows.Forms.Padding(1);
            this.panel_list.Tag = "card";
            this.panel_list.Name = "panel_list";
            this.panel_list.TabIndex = 16;
            //
            // grid
            //
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.column_id, this.column_name, this.column_job });
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.ReadOnly = true;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.grid.Name = "grid";
            this.grid.TabIndex = 17;
            //
            // column_id
            //
            this.column_id.HeaderText = "תעודת זהות";
            this.column_id.ReadOnly = true;
            this.column_id.Name = "column_id";
            //
            // column_name
            //
            this.column_name.HeaderText = "שם מלא";
            this.column_name.ReadOnly = true;
            this.column_name.Name = "column_name";
            //
            // column_job
            //
            this.column_job.HeaderText = "תפקיד";
            this.column_job.ReadOnly = true;
            this.column_job.Name = "column_job";
            //
            // WorkerPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.panel_gap);
            this.Controls.Add(this.panel_details);
            this.Controls.Add(this.label_title);
            this.Name = "WorkerPanel";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.Size = new System.Drawing.Size(954, 700);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.panel_details.ResumeLayout(false);
            this.panel_details.PerformLayout();
            this.table_fields.ResumeLayout(false);
            this.table_fields.PerformLayout();
            this.flow_buttons.ResumeLayout(false);
            this.flow_buttons.PerformLayout();
            this.panel_gap.ResumeLayout(false);
            this.panel_gap.PerformLayout();
            this.panel_list.ResumeLayout(false);
            this.panel_list.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_title;
        private System.Windows.Forms.Panel panel_details;
        private System.Windows.Forms.Label label_details;
        private System.Windows.Forms.TableLayoutPanel table_fields;
        private System.Windows.Forms.Label label_id;
        private System.Windows.Forms.TextBox textBox_id;
        private System.Windows.Forms.Label label_name;
        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.Label label_job;
        private System.Windows.Forms.ComboBox comboBox_job;
        private System.Windows.Forms.FlowLayoutPanel flow_buttons;
        private System.Windows.Forms.Button button_save;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_clear;
        private System.Windows.Forms.Button button_back;
        private System.Windows.Forms.Panel panel_gap;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_job;
    }
}
