namespace Example_Project
{
    partial class LoginPanel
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
            this.panel_form = new System.Windows.Forms.Panel();
            this.table_center = new System.Windows.Forms.TableLayoutPanel();
            this.panel_card = new System.Windows.Forms.Panel();
            this.label_heading = new System.Windows.Forms.Label();
            this.label_user = new System.Windows.Forms.Label();
            this.id = new System.Windows.Forms.TextBox();
            this.label_password = new System.Windows.Forms.Label();
            this.password = new System.Windows.Forms.TextBox();
            this.panel_gap = new System.Windows.Forms.Panel();
            this.enter = new System.Windows.Forms.Button();
            this.panel_brand = new System.Windows.Forms.Panel();
            this.label_tagline = new System.Windows.Forms.Label();
            this.label_system = new System.Windows.Forms.Label();
            this.picture_logo = new System.Windows.Forms.PictureBox();
            this.panel_form.SuspendLayout();
            this.table_center.SuspendLayout();
            this.panel_card.SuspendLayout();
            this.panel_gap.SuspendLayout();
            this.panel_brand.SuspendLayout();
            this.SuspendLayout();
            //
            // panel_form
            //
            this.panel_form.Controls.Add(this.table_center);
            this.panel_form.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_form.Name = "panel_form";
            this.panel_form.TabIndex = 0;
            //
            // table_center
            //
            this.table_center.ColumnCount = 3;
            this.table_center.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_center.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.table_center.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_center.Controls.Add(this.panel_card, 1, 1);
            this.table_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table_center.RowCount = 3;
            this.table_center.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_center.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 326F));
            this.table_center.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table_center.Name = "table_center";
            this.table_center.TabIndex = 1;
            //
            // panel_card
            //
            this.panel_card.Controls.Add(this.enter);
            this.panel_card.Controls.Add(this.panel_gap);
            this.panel_card.Controls.Add(this.password);
            this.panel_card.Controls.Add(this.label_password);
            this.panel_card.Controls.Add(this.id);
            this.panel_card.Controls.Add(this.label_user);
            this.panel_card.Controls.Add(this.label_heading);
            this.panel_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_card.Padding = new System.Windows.Forms.Padding(28);
            this.panel_card.Tag = "card";
            this.panel_card.Name = "panel_card";
            this.panel_card.TabIndex = 2;
            //
            // label_heading
            //
            this.label_heading.AutoSize = false;
            this.label_heading.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_heading.Size = new System.Drawing.Size(324, 56);
            this.label_heading.Tag = "subtitle";
            this.label_heading.Text = "כניסה למערכת";
            this.label_heading.Name = "label_heading";
            this.label_heading.TabIndex = 3;
            //
            // label_user
            //
            this.label_user.AutoSize = false;
            this.label_user.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_user.Size = new System.Drawing.Size(324, 28);
            this.label_user.Text = "שם משתמש";
            this.label_user.Name = "label_user";
            this.label_user.TabIndex = 4;
            //
            // id
            //
            this.id.Dock = System.Windows.Forms.DockStyle.Top;
            this.id.Size = new System.Drawing.Size(324, 30);
            this.id.Name = "id";
            this.id.TabIndex = 5;
            //
            // label_password
            //
            this.label_password.AutoSize = false;
            this.label_password.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_password.Padding = new System.Windows.Forms.Padding(0, 0, 0, 7);
            this.label_password.Size = new System.Drawing.Size(324, 50);
            this.label_password.Text = "סיסמה";
            this.label_password.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label_password.Name = "label_password";
            this.label_password.TabIndex = 6;
            //
            // password
            //
            this.password.Dock = System.Windows.Forms.DockStyle.Top;
            this.password.Size = new System.Drawing.Size(324, 30);
            this.password.UseSystemPasswordChar = true;
            this.password.Name = "password";
            this.password.TabIndex = 7;
            //
            // panel_gap
            //
            this.panel_gap.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_gap.Size = new System.Drawing.Size(324, 24);
            this.panel_gap.Name = "panel_gap";
            this.panel_gap.TabIndex = 8;
            //
            // enter
            //
            this.enter.Dock = System.Windows.Forms.DockStyle.Top;
            this.enter.Size = new System.Drawing.Size(324, 44);
            this.enter.Tag = "primary";
            this.enter.Text = "כניסה";
            this.enter.Click += new System.EventHandler(this.enter_Click);
            this.enter.Name = "enter";
            this.enter.TabIndex = 9;
            //
            // panel_brand
            //
            this.panel_brand.Controls.Add(this.label_tagline);
            this.panel_brand.Controls.Add(this.label_system);
            this.panel_brand.Controls.Add(this.picture_logo);
            this.panel_brand.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_brand.Padding = new System.Windows.Forms.Padding(36);
            this.panel_brand.Size = new System.Drawing.Size(420, 700);
            this.panel_brand.Tag = "brand";
            this.panel_brand.Name = "panel_brand";
            this.panel_brand.TabIndex = 10;
            //
            // label_tagline
            //
            this.label_tagline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_tagline.Tag = "muted";
            this.label_tagline.Text = "תיאור המערכת";
            this.label_tagline.Name = "label_tagline";
            this.label_tagline.TabIndex = 11;
            //
            // label_system
            //
            this.label_system.Dock = System.Windows.Forms.DockStyle.Top;
            this.label_system.AutoSize = false;
            this.label_system.Size = new System.Drawing.Size(348, 64);
            this.label_system.Tag = "title";
            this.label_system.Text = "שם המערכת";
            this.label_system.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label_system.Name = "label_system";
            this.label_system.TabIndex = 12;
            //
            // picture_logo
            //
            this.picture_logo.Dock = System.Windows.Forms.DockStyle.Top;
            this.picture_logo.Size = new System.Drawing.Size(348, 110);
            this.picture_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture_logo.Visible = false;
            this.picture_logo.Name = "picture_logo";
            this.picture_logo.TabIndex = 13;
            //
            // LoginPanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panel_form);
            this.Controls.Add(this.panel_brand);
            this.Name = "LoginPanel";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(954, 700);
            this.panel_form.ResumeLayout(false);
            this.panel_form.PerformLayout();
            this.table_center.ResumeLayout(false);
            this.table_center.PerformLayout();
            this.panel_card.ResumeLayout(false);
            this.panel_card.PerformLayout();
            this.panel_gap.ResumeLayout(false);
            this.panel_gap.PerformLayout();
            this.panel_brand.ResumeLayout(false);
            this.panel_brand.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panel_form;
        private System.Windows.Forms.TableLayoutPanel table_center;
        private System.Windows.Forms.Panel panel_card;
        private System.Windows.Forms.Label label_heading;
        private System.Windows.Forms.Label label_user;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.Label label_password;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.Panel panel_gap;
        private System.Windows.Forms.Button enter;
        private System.Windows.Forms.Panel panel_brand;
        private System.Windows.Forms.Label label_tagline;
        private System.Windows.Forms.Label label_system;
        private System.Windows.Forms.PictureBox picture_logo;
    }
}
