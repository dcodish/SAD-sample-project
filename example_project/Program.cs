using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Example_Project
{
    static class Program
    {
        // =====================================================================
        // רשימות בזיכרון
        // רשימה סטטית לכל ישות (Entity) במערכת.
        // הרשימות נטענות מבסיס הנתונים בהפעלת התוכנית.
        //
        // שימו לב: אין רשימה נפרדת ל-DeliveryOrder ול-PickupOrder!
        // הם יורשים מ-Order ולכן נכנסים לרשימת Orders (פולימורפיזם).
        //
        // כשמוסיפים ישות חדשה:
        //   1. הוסיפו רשימה כאן
        //   2. כתבו מתודת init סטטית במחלקת ה-Entity (ראו Worker.init_workers)
        //   3. קראו לה מ-initLists בסדר הנכון
        // =====================================================================

        public static List<Worker> Workers;
        public static List<Product> Products;
        public static List<Order> Orders;
        public static List<OrderItem> OrderItems;  // מחלקת קישור (Association Class)

        // =====================================================================
        // אתחול כל הרשימות
        //
        // סדר הטעינה חשוב!
        //   1. קודם: ישויות בסיסיות (שאחרים מפנים אליהן)
        //   2. אחר כך: ישויות שמכילות Foreign Key
        //   3. אחרון: מחלקות קישור (שמפנות לשני צדדים)
        //
        // דוגמה: Worker ו-Product חייבים להיטען לפני Order,
        //         ו-Order חייב להיטען לפני OrderItem.
        // =====================================================================

        public static void initLists()
        {
            Worker.initWorkers();        // 1. עובדים (בסיסי)
            Product.initProducts();      // 2. מוצרים (בסיסי)
            Order.initOrders();          // 3. הזמנות (מפנות לעובדים)
            OrderItem.initOrderItems();  // 4. פריטי הזמנה (מפנות להזמנות ולמוצרים)
        }

        // =====================================================================
        // פעולות שהזמן מפעיל (תזכורות, תפוגה, בדיקות יומיות)
        //
        // בפרויקט הזה אין שירות שרץ ברקע. הפעולות רצות פעם אחת, כשהאפליקציה נפתחת,
        // ומטפלות בכל מה שהגיע זמנו, גם אם האפליקציה הייתה סגורה כמה ימים.
        // כל פעולה היא מתודה סטטית במחלקת הישות, שמחזירה בכמה רשומות היא טיפלה.
        // היא לא מטפלת פעמיים באותה רשומה, ולכן אפשר להריץ אותה בכל פתיחה.
        //
        // בפרויקט הדוגמה אין תרחיש כזה. כך מוסיפים:
        //   addResult(results, "מנויים שפג תוקפם", Subscription.expireSubscriptions());
        // =====================================================================

        public static void runTimeActions()
        {
            List<string> results = new List<string>();
            //כל שמירה מציגה הודעה. כאן ההודעות נאספות, ובסוף מוצגת הודעה אחת
            Theme.Messages = new List<string>();

            //כאן קוראים לפעולות, שורה לכל פעולה

            results.AddRange(Theme.Messages.FindAll(m => m.StartsWith("שגיאה")));
            Theme.Messages = null;
            if (results.Count > 0)
                Theme.Info("פעולות שבוצעו עם פתיחת המערכת:" + Environment.NewLine + string.Join(Environment.NewLine, results));
        }

        private static void addResult(List<string> results, string title, int count)
        {
            if (count > 0) results.Add(title + ": " + count);
        }

        // =====================================================================
        // נקודת ההתחלה של התוכנית
        // =====================================================================

        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            Theme.InitHebrew();

            // שגיאה שלא טופלה מוצגת בעברית, והפרטים המלאים נשמרים בקובץ error.log ליד קובץ ההרצה
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => reportError(e.Exception);

            // מצב צילום מסכים לבדיקה: ראו ScreenShots.cs
            bool screens = args.Length == 2 && args[0] == "--screens";
            // מצב בדיקה דרך המסכים: ראו ScreenTests.cs
            bool test = args.Length == 2 && args[0] == "--test";
            if (screens || test) Theme.Messages = new List<string>();

            try
            {
                initLists();
                if (screens) ScreenShots.Run(args[1]);
                else if (test) Environment.ExitCode = ScreenTests.Run(args[1]) ? 0 : 1;
                else
                {
                    runTimeActions();
                    Application.Run(new mainForm());
                }
            }
            catch (Exception ex)
            {
                reportError(ex);
                Environment.ExitCode = 1;
            }
        }

        private static void reportError(Exception ex)
        {
            string before = Theme.Messages == null ? "" : string.Join(Environment.NewLine, Theme.Messages) + Environment.NewLine;
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "error.log");
            System.IO.File.AppendAllText(path, DateTime.Now + Environment.NewLine + before + ex + Environment.NewLine + Environment.NewLine);
            using (System.IO.StreamWriter log = new System.IO.StreamWriter(Console.OpenStandardError(), new System.Text.UTF8Encoding(false)))
                log.WriteLine(before + ex);
            Theme.Error("אירעה שגיאה: " + ex.Message + Environment.NewLine + "הפרטים המלאים נשמרו בקובץ error.log");
        }
    }
}
