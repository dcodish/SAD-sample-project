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

            // מסך הכניסה, אחריו כל מסך בית עם המסכים שבתפריט שלו, ולבסוף מסכים שלא מופיעים באף תפריט
            HashSet<string> done = new HashSet<string>();
            foreach (Type t in screens)
            {
                if (done.Contains(t.Name)) continue;
                done.Add(t.Name);
                Shoot(form, folder, report, t.Name, () => Create(t));
                if (Order(t) != 1) continue;
                foreach (MenuEntry entry in mainForm.currentMenu.ToList())
                {
                    if (done.Contains(t.Name + "/" + entry.Text)) continue;
                    done.Add(t.Name + "/" + entry.Text);
                    Shoot(form, folder, report, null, () =>
                    {
                        UserControl screen = entry.Create();
                        if (screen != null) done.Add(screen.GetType().Name);
                        return screen;
                    });
                }
            }
            File.WriteAllLines(Path.Combine(folder, "report.txt"), report);
            form.Close();
        }

        private static void Shoot(mainForm form, string folder, List<string> report, string name, Func<UserControl> create)
        {
            Theme.Messages.Clear();
            try
            {
                UserControl screen = create();
                if (screen == null)
                {
                    if (name != null) report.Add("SKIPPED " + name + ": no data for its constructor");
                    return;
                }
                name = screen.GetType().Name;
                mainForm.showPanel(screen);
                Application.DoEvents();
                form.saveImage(Path.Combine(folder, (++count).ToString("00") + "-" + name + ".png"));
                report.Add("OK      " + count.ToString("00") + " " + name);

                // במסך עם לשוניות: תמונה נוספת לכל לשונית
                foreach (TabControl tabs in Tabs(screen).ToList())
                    for (int i = 1; i < tabs.TabCount; i++)
                    {
                        tabs.SelectedIndex = i;
                        Application.DoEvents();
                        form.saveImage(Path.Combine(folder, count.ToString("00") + "-" + name + "-tab" + (i + 1) + ".png"));
                        report.Add("OK         " + name + ", tab " + tabs.TabPages[i].Text);
                    }
            }
            catch (Exception ex)
            {
                report.Add("ERROR   " + name + ": " + (ex.InnerException ?? ex));
            }
            foreach (string m in Theme.Messages) report.Add("        message: " + m);
        }

        private static IEnumerable<TabControl> Tabs(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TabControl) yield return (TabControl)c;
                foreach (TabControl inner in Tabs(c)) yield return inner;
            }
        }

        private static int count;

        private static int Order(Type t)
        {
            if (t.Name.Contains("Login")) return 0;
            if (t.Name.Contains("Home") || t.Name == "CRUDPanel") return 1;
            return t.Name.Contains("Dev") || t.Name.Contains("AllPanels") ? 3 : 2;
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
