using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Example_Project
{
    /// <summary>
    /// הטופס הראשי: חלון יחיד שמחליף תוכן בתוכו.
    /// כל המסכים במערכת הם UserControl שנטענים לתוך panelMain.
    /// תפריט הניווט יושב ב-panelNav ונשאר קבוע בזמן שהמסכים מתחלפים.
    /// </summary>
    public partial class mainForm : Form
    {
        //הפניה סטטית לטופס הראשי, כדי שכל מסך יוכל לנווט
        private static mainForm instance;
        //מסך הבית של המשתמש המחובר
        private static Func<UserControl> home;
        //התפריט שמוצג עכשיו
        public static List<MenuEntry> currentMenu = new List<MenuEntry>();

        public mainForm()
        {
            InitializeComponent();
            instance = this;
            this.Text = Theme.SystemName;
            //הצגת מסך הכניסה בהפעלה
            showPanel(new LoginPanel());
        }

        /// <summary>
        /// החלפת המסך הנוכחי במסך חדש.
        /// זו הדרך היחידה לנווט בין מסכים במערכת.
        /// כאן כל מסך מקבל מ-Theme את העיצוב ואת הכיווניות, ולכן אין צורך להגדיר אותם במסך עצמו.
        ///
        /// שימוש: mainForm.showPanel(new MyPanel());
        /// </summary>
        public static void showPanel(UserControl panel)
        {
            Theme.Apply(panel);
            //ניקוי המסך הקודם ושחרור המשאבים שלו
            Theme.ClearControls(instance.panelMain);
            //הוספת המסך החדש
            panel.Dock = DockStyle.Fill;
            instance.panelMain.Controls.Add(panel);
            Theme.ClearSelections(panel);
        }

        /// <summary>
        /// הצגת התפריט של המשתמש המחובר, וקביעת מסך הבית שלו.
        /// </summary>
        public static void showMenu(List<MenuEntry> menu, string userName, Func<UserControl> homePanel)
        {
            home = homePanel;
            currentMenu = menu;
            Theme.BuildMenu(instance.panelNav, menu, userName, () => showPanel(new LoginPanel()));
        }

        //הסתרת התפריט. נקרא ממסך הכניסה
        public static void hideMenu()
        {
            instance.panelNav.Visible = false;
        }

        //חזרה למסך הבית של המשתמש המחובר
        public static void showHome()
        {
            showPanel(home());
        }

        //שמירת תמונה של החלון (בשימוש של ScreenShots)
        public void saveImage(string path)
        {
            using (Bitmap image = new Bitmap(panelHost.Width, panelHost.Height))
            {
                panelHost.DrawToBitmap(image, new Rectangle(Point.Empty, panelHost.Size));
                image.Save(path);
            }
        }
    }
}
