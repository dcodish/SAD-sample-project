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
        //מסך הבית מקבל ממסך הכניסה את המשתמש המחובר, ומעביר אותו הלאה לכל מסך שמציג רק את הנתונים שלו
        public CRUDPanel(Worker user)
        {
            InitializeComponent();

            List<MenuEntry> menu = new List<MenuEntry>();
            menu.Add(new MenuEntry("ניהול עובדים", () => new WorkerPanel()));
            menu.Add(new MenuEntry("יצירת עובד חדש", () => new CreateWorkerPanel()));
            menu.Add(new MenuEntry("עדכון או מחיקת עובד", () => new UpdateDeletePanel()));
            menu.Add(new MenuEntry("הזמנת משלוח חדשה", () => new CreateDeliveryOrderPanel()));
            menu.Add(new MenuEntry("הזמנת איסוף חדשה", () => new CreatePickupOrderPanel()));

            Theme.FillTiles(flow_tiles, menu);
            mainForm.showMenu(menu, user.getName(), () => new CRUDPanel(user));
        }
    }
}
