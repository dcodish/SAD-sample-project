namespace Example_Project
{
    partial class WatchOrdersPanel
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
            this.label1 = new System.Windows.Forms.Label();
            this.label_hint = new System.Windows.Forms.Label();
            this.panel_list = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.flow_buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel_list.SuspendLayout();
            this.flow_buttons.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.AutoSize = false;
            this.label1.Size = new System.Drawing.Size(906, 58);
            this.label1.Tag = "title";
            this.label1.Text = "ההזמנות שלי";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            //
            // label_hint
            //
            this.label_hint.AutoSize = false;
            this.label_hint.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_hint.Size = new System.Drawing.Size(906, 30);
            this.label_hint.Tag = "muted";
            this.label_hint.Text = "לחיצה על הזמנה פותחת את הפרטים שלה";
            this.label_hint.Name = "label_hint";
            this.label_hint.TabIndex = 1;
            //
            // panel_list
            //
            this.panel_list.Controls.Add(this.dataGridView1);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Padding = new System.Windows.Forms.Padding(1);
            this.panel_list.Tag = "card";
            this.panel_list.Name = "panel_list";
            this.panel_list.TabIndex = 2;
            //
            // dataGridView1
            //
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.TabIndex = 3;
            //
            // flow_buttons
            //
            this.flow_buttons.Controls.Add(this.back);
            this.flow_buttons.AutoSize = true;
            this.flow_buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flow_buttons.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flow_buttons.Name = "flow_buttons";
            this.flow_buttons.TabIndex = 4;
            //
            // back
            //
            this.back.AutoSize = true;
            this.back.Text = "יציאה";
            this.back.Click += new System.EventHandler(this.back_Click);
            this.back.Name = "back";
            this.back.TabIndex = 5;
            //
            // WatchOrdersPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.flow_buttons);
            this.Controls.Add(this.label_hint);
            this.Controls.Add(this.label1);
            this.Name = "WatchOrdersPanel";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(954, 700);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel_list.ResumeLayout(false);
            this.panel_list.PerformLayout();
            this.flow_buttons.ResumeLayout(false);
            this.flow_buttons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_hint;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.FlowLayoutPanel flow_buttons;
        private System.Windows.Forms.Button back;
    }
}
