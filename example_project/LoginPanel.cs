using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Example_Project
{
    public partial class LoginPanel : UserControl
    {
        public LoginPanel()
        {
            InitializeComponent();
            label_system.Text = Theme.SystemName;
            label_tagline.Text = Theme.Tagline;
            picture_logo.Image = Theme.LoadLogo();
            picture_logo.Visible = picture_logo.Image != null;
            mainForm.hideMenu();
        }

        private void enter_Click(object sender, EventArgs e)
        {
            Worker emp = Worker.seekWorker(id.Text);
            if (emp == null)
            {
                Theme.Error("עובד לא נמצא");
                return;
            }
            if (!password.Text.Equals("1234"))
            {
                Theme.Error("סיסמה שגויה");
                return;
            }

            //ceo id - 1111
            if (id.Text.Equals("1111"))
            {
                CRUDPanel.userName = emp.getName();
                mainForm.showPanel(new CRUDPanel());
            }
            else
            {
                // לעובד רגיל יש מסך אחד, ולכן הוא גם מסך הבית שלו
                List<MenuEntry> menu = new List<MenuEntry>();
                menu.Add(new MenuEntry("ההזמנות שלי", () => new WatchOrdersPanel(emp)));
                mainForm.showMenu(menu, emp.getName(), () => new WatchOrdersPanel(emp));
                mainForm.showHome();
            }
        }
    }
}
