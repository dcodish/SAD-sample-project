using System;
using System.Windows.Forms;

namespace Example_Project
{
    /// <summary>
    /// פריט אחד בתפריט של תפקיד: הטקסט שמוצג, והמסך שנפתח.
    /// new MenuEntry("ניהול עובדים", () => new WorkerPanel())
    /// מסך שעוד לא נבנה: new MenuEntry("ניהול מוצרים", null)
    /// </summary>
    public class MenuEntry
    {
        public string Text;
        private Func<UserControl> open;

        public MenuEntry(string text, Func<UserControl> open)
        {
            this.Text = text;
            this.open = open;
        }

        public bool IsBuilt { get { return open != null; } }

        //המסך שהפריט פותח, או null אם עוד לא נבנה
        public UserControl Create()
        {
            return open == null ? null : open();
        }

        public void Go()
        {
            if (open == null)
                Theme.Info("המסך \"" + Text + "\" עוד לא נבנה");
            else
                mainForm.showPanel(open());
        }
    }
}
