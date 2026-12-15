using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Example_Project
{
    /// <summary>
    /// מסך הבית של המנהל. רשימת הפריטים מוגדרת פעם אחת,
    /// וממנה נבנים גם האריחים במסך הזה וגם תפריט הניווט.
    /// </summary>
    public partial class CRUDPanel : UserControl
    {
        //שם המשתמש המחובר, לתצוגה בתפריט. נקבע במסך הכניסה
        public static string userName = "";

        public CRUDPanel()
        {
            InitializeComponent();

            List<MenuEntry> menu = new List<MenuEntry>();
            menu.Add(new MenuEntry("ניהול עובדים", () => new WorkerPanel()));
            menu.Add(new MenuEntry("יצירת עובד חדש", () => new CreateWorkerPanel()));
            menu.Add(new MenuEntry("עדכון או מחיקת עובד", () => new UpdateDeletePanel()));
            menu.Add(new MenuEntry("הזמנת משלוח חדשה", () => new CreateDeliveryOrderPanel()));
            menu.Add(new MenuEntry("הזמנת איסוף חדשה", () => new CreatePickupOrderPanel()));

            Theme.FillTiles(flow_tiles, menu);
            mainForm.showMenu(menu, userName, () => new CRUDPanel());
        }
    }
}
