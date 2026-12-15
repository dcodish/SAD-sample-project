namespace Example_Project
{
    partial class CRUDPanel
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
            this.flow_tiles = new System.Windows.Forms.FlowLayoutPanel();
            this.flow_tiles.SuspendLayout();
            this.SuspendLayout();
            //
            // label_title
            //
            this.label_title.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_title.AutoSize = false;
            this.label_title.Size = new System.Drawing.Size(906, 58);
            this.label_title.Tag = "title";
            this.label_title.Text = "ניהול המערכת";
            this.label_title.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.label_title.Name = "label_title";
            this.label_title.TabIndex = 0;
            //
            // flow_tiles
            //
            this.flow_tiles.AutoScroll = true;
            this.flow_tiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow_tiles.Name = "flow_tiles";
            this.flow_tiles.TabIndex = 1;
            //
            // CRUDPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.flow_tiles);
            this.Controls.Add(this.label_title);
            this.Name = "CRUDPanel";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(954, 700);
            this.flow_tiles.ResumeLayout(false);
            this.flow_tiles.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label_title;
        private System.Windows.Forms.FlowLayoutPanel flow_tiles;
    }
}
