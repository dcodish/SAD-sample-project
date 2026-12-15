using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Example_Project
{
    /// <summary>
    /// כלי בדיקה לפיתוח: מצלם את כל המסכים לקובצי PNG, כדי שאפשר יהיה לראות איך הם נראים בלי לעבור עליהם ביד.
    /// הפעלה: dotnet run --project example_project -- --screens docs/design/screens
    /// הכלי רק פותח מסכים. הוא לא לוחץ על כפתורים ולא משנה נתונים.
    /// </summary>
    static class ScreenShots
    {
        public static void Run(string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png")) File.Delete(old);
            List<string> report = new List<string>();

            mainForm form = new mainForm();
            form.WindowState = FormWindowState.Normal;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-5000, -5000);
            form.ShowInTaskbar = false;
            form.Show();

            List<Type> screens = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsSubclassOf(typeof(UserControl)) && !t.IsAbstract)
                .OrderBy(Order).ThenBy(t => t.Name).ToList();

            int n = 0;
            foreach (Type t in screens)
            {
                n++;
                Theme.Messages.Clear();
                try
                {
                    UserControl screen = Create(t);
                    if (screen == null)
                    {
                        report.Add("SKIPPED " + t.Name + ": no data for its constructor");
                        continue;
                    }
                    mainForm.showPanel(screen);
                    Application.DoEvents();
                    form.saveImage(Path.Combine(folder, n.ToString("00") + "-" + t.Name + ".png"));
                    report.Add("OK      " + t.Name);
                }
                catch (Exception ex)
                {
                    report.Add("ERROR   " + t.Name + ": " + (ex.InnerException ?? ex));
                }
                foreach (string m in Theme.Messages) report.Add("        message: " + m);
            }
            File.WriteAllLines(Path.Combine(folder, "report.txt"), report);
            form.Close();
        }

        // כניסה ראשונה, אחריה מסכי הבית (הם בונים את התפריט), ואז כל השאר
        private static int Order(Type t)
        {
            if (t.Name.Contains("Login")) return 0;
            return t.Name.Contains("Home") || t.Name == "CRUDPanel" ? 1 : 2;
        }

        // מסך שמקבל אובייקט בבנאי מקבל את הראשון שמתאים מהרשימות של Program
        private static UserControl Create(Type t)
        {
            foreach (ConstructorInfo ctor in t.GetConstructors().OrderBy(c => c.GetParameters().Length))
            {
                object[] args = ctor.GetParameters().Select(p => FirstOf(p.ParameterType)).ToArray();
                if (args.All(a => a != null)) return (UserControl)ctor.Invoke(args);
            }
            return null;
        }

        private static object FirstOf(Type type)
        {
            foreach (FieldInfo f in typeof(Program).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                IEnumerable list = f.GetValue(null) as IEnumerable;
                if (list == null) continue;
                foreach (object o in list)
                    if (type.IsInstanceOfType(o)) return o;
            }
            return null;
        }
    }
}
