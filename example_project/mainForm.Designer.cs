namespace Example_Project
{
    partial class mainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHost = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelNav = new System.Windows.Forms.Panel();
            this.panelHost.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHost
            //
            this.panelHost.Controls.Add(this.panelMain);
            this.panelHost.Controls.Add(this.panelNav);
            this.panelHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHost.Location = new System.Drawing.Point(0, 0);
            this.panelHost.Name = "panelHost";
            this.panelHost.Size = new System.Drawing.Size(1180, 700);
            this.panelHost.TabIndex = 0;
            //
            // panelMain
            //
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(954, 700);
            this.panelMain.TabIndex = 0;
            //
            // panelNav
            //
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelNav.Location = new System.Drawing.Point(954, 0);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(226, 700);
            this.panelNav.TabIndex = 1;
            this.panelNav.Visible = false;
            //
            // mainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 700);
            this.Controls.Add(this.panelHost);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "mainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Example Project";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelHost.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHost;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelNav;
    }
}
