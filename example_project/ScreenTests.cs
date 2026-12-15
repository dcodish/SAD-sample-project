using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Example_Project
{
    /// <summary>
    /// בדיקת המערכת דרך המסכים: הכלי נכנס כמו משתמש, פותח מסכים, ממלא שדות ולוחץ על כפתורים,
    /// ובודק מה מוצג ומה נשמר בבסיס הנתונים.
    /// הפעלה: dotnet run --project example_project -- --test docs/design/tests
    ///
    /// כל בדיקה רצה בתוך Transaction אחת שמתבטלת בסופה, ולכן בסיס הנתונים נשאר כמו שהיה (ראו SQL_CON.beginTest).
    /// הודעות לא קופצות למסך אלא נאספות, והבדיקה קוראת אותן.
    ///
    /// הקובץ בנוי משני חלקים: הבדיקות של המערכת הזו, ואחריהן כלי העזר, שמתאימים לכל מערכת.
    /// </summary>
    static class ScreenTests
    {
        // =====================================================================
        // חלק א: הבדיקות של המערכת הזו
        // התוצאה הצפויה נלקחת מהמסמכים ומנתוני הדמה, ולא מהקוד
        // =====================================================================
        private static void AllTests()
        {
            Test("כניסה עם סיסמה שגויה", () =>
            {
                Login("1111", "9999");
                Check("הכניסה נדחתה", "מסך הכניסה", "LoginPanel", Screen().GetType().Name);
                CheckContains("מוצגת הודעה", "מסך הכניסה", "סיסמה שגויה", Message());
            });

            Test("מנהל: פתיחת כל המסכים", () => { Login("1111", "1234"); OpenAllScreens(); });

            Test("עובד: פתיחת כל המסכים", () => { Login("123", "1234"); OpenAllScreens(); });

            Test("עובד רואה רק את ההזמנות שלו", () =>
            {
                Login("123", "1234");
                DataGridView grid = Find<DataGridView>("dataGridView1");
                Check("מספר השורות במסך", "כל עובד רואה רק את שלו", Db("SELECT COUNT(*) FROM Orders WHERE workerId = '123'"), grid.Rows.Count);
                Check("שורות של עובדים אחרים", "כל עובד רואה רק את שלו", 0,
                      grid.Rows.Cast<DataGridViewRow>().Count(r => r.Cells["תעודת זהות"].Value.ToString() != "123"));
            });

            Test("ניהול עובדים: הוספה, עדכון ומחיקה", () =>
            {
                Login("1111", "1234");
                Open("ניהול עובדים");
                Set("textBox_id", "999");
                Set("textBox_name", "נועה Levi 2");
                Click("button_save");
                Check("העובדת נשמרה בבסיס הנתונים", "ניהול עובדים", "נועה Levi 2", Db("SELECT workerName FROM Workers WHERE workerId = '999'"));
                Check("הודעה אחת בשמירה", "ניהול עובדים", 1, Theme.Messages.Count);

                SelectRow("grid", "נועה Levi 2");
                Set("textBox_name", "נועה לוי");
                Click("button_save");
                Check("השם עודכן בבסיס הנתונים", "ניהול עובדים", "נועה לוי", Db("SELECT workerName FROM Workers WHERE workerId = '999'"));

                SelectRow("grid", "נועה לוי");
                Click("button_delete", false);
                Check("ביטול בשאלת האישור לא מוחק", "ניהול עובדים", 1, Db("SELECT COUNT(*) FROM Workers WHERE workerId = '999'"));
                Click("button_delete", true);
                Check("העובדת נמחקה מבסיס הנתונים", "ניהול עובדים", 0, Db("SELECT COUNT(*) FROM Workers WHERE workerId = '999'"));
                Check("העובדת נמחקה מהרשימה במסך", "ניהול עובדים", false, HasRow("grid", "נועה לוי"));
            });

            Test("ניהול עובדים: שמירה בלי שם", () =>
            {
                Login("1111", "1234");
                Open("ניהול עובדים");
                object before = Db("SELECT COUNT(*) FROM Workers");
                Set("textBox_id", "998");
                Click("button_save");
                CheckContains("מוצגת הודעה", "שם הוא שדה חובה", "יש להזין שם", Message());
                Check("לא נוספה שורה", "שם הוא שדה חובה", before, Db("SELECT COUNT(*) FROM Workers"));
            });

            Test("מחיקת עובד שבסיס הנתונים מסרב לה", () =>
            {
                Login("1111", "1234");
                Open("ניהול עובדים");
                //הזמנה עם פריט לא נמחקת יחד עם העובד, ולכן גם העובד לא נמחק
                object before = Db("SELECT COUNT(*) FROM Workers");
                SelectRow("grid", "123");
                Click("button_delete", true);
                Check("הרשימה במסך תואמת לבסיס הנתונים", "ניהול עובדים", Db("SELECT COUNT(*) FROM Workers"), Find<DataGridView>("grid").Rows.Count);
            });
        }

        //כניסה דרך מסך הכניסה. אם שמות השדות במסך שלכם אחרים, עדכנו אותם כאן
        private static void Login(string user, string password)
        {
            mainForm.showPanel(new LoginPanel());
            Set("id", user);
            Set("password", password);
            Click("enter");
        }

        // =====================================================================
        // חלק ב: כלי העזר. אין צורך לשנות אותם
        // =====================================================================
        private static mainForm form;
        private static string folder;
        private static string current;
        private static bool testFailed;
        private static int tests, failedTests, checks, pictures, notBuilt;
        private static StringBuilder rows = new StringBuilder();

        /// <summary>מריץ את כל הבדיקות וכותב report.md. מחזיר true אם כולן עברו.</summary>
        public static bool Run(string outputFolder)
        {
            folder = outputFolder;
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.png")) File.Delete(old);

            form = new mainForm();
            form.WindowState = FormWindowState.Normal;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-5000, -5000);
            form.ShowInTaskbar = false;
            form.Show();

            AllTests();

            string summary = "בדיקות: " + tests + ", עברו: " + (tests - failedTests) + ", נכשלו: " + failedTests + " (סך הכול " + checks + " השוואות)" +
                (notBuilt > 0 ? ". מסכים שעוד לא נבנו: " + notBuilt : "");
            File.WriteAllText(Path.Combine(folder, "report.md"),
                "# דוח בדיקת המסכים" + Environment.NewLine + Environment.NewLine + summary + Environment.NewLine + Environment.NewLine +
                "| בדיקה | מה נבדק | מקור | צפוי | בפועל | תוצאה |" + Environment.NewLine + "|---|---|---|---|---|---|" + Environment.NewLine + rows,
                new UTF8Encoding(true));
            form.Close();
            return failedTests == 0;
        }

        /// <summary>בדיקה אחת. השינויים שלה בבסיס הנתונים מתבטלים בסופה, גם אם נכשלה.</summary>
        private static void Test(string name, Action body)
        {
            current = name;
            testFailed = false;
            tests++;
            Theme.Messages.Clear();
            SQL_CON.beginTest();
            try
            {
                Program.initLists();
                body();
            }
            catch (Exception ex)
            {
                Row("הבדיקה נעצרה", "", "", (ex.InnerException ?? ex).Message, false);
            }
            finally
            {
                if (testFailed)
                {
                    failedTests++;
                    form.saveImage(Path.Combine(folder, "failed-" + (++pictures).ToString("00") + ".png"));
                }
                SQL_CON.endTest();
                Program.initLists();
            }
        }

        private static void Check(string what, string source, object expected, object actual)
        {
            string e = Plain(expected), a = Plain(actual);
            Row(what, source, e, a, e == a);
        }

        private static void CheckContains(string what, string source, string expected, string actual)
        {
            Row(what, source, expected, actual, Plain(actual).Contains(Plain(expected)));
        }

        private static void Row(string what, string source, string expected, string actual, bool ok)
        {
            checks++;
            if (!ok) testFailed = true;
            string[] cells = { current, what, source, expected, actual, ok ? "עבר" : "**נכשל**" };
            rows.AppendLine("| " + string.Join(" | ", cells.Select(c => c.Replace("|", "/").Replace("\r", "").Replace("\n", " "))) + " |");
        }

        //המסך שמוצג עכשיו
        private static UserControl Screen()
        {
            return Application.OpenForms.OfType<mainForm>().First().Controls.Find("panelMain", true)[0].Controls.OfType<UserControl>().First();
        }

        //כל ההודעות שהוצגו מאז הלחיצה האחרונה. שאלת אישור אינה הודעה: היא מופיעה גם כשהפעולה מצליחה
        private static string Message() { return string.Join(" / ", Theme.Messages.Where(m => !m.StartsWith("אישור: "))); }

        private static T Find<T>(string name) where T : Control
        {
            T c = Screen().Controls.Find(name, true).OfType<T>().FirstOrDefault();
            if (c == null) throw new Exception("במסך " + Screen().GetType().Name + " אין פקד בשם " + name);
            ShowTabOf(c);
            return c;
        }

        //אם הפקד נמצא בלשונית אחרת, עוברים אליה, כמו שהמשתמש היה עושה
        private static void ShowTabOf(Control c)
        {
            if (c.Parent != null) ShowTabOf(c.Parent);
            TabPage page = c as TabPage;
            if (page == null) return;
            ((TabControl)page.Parent).SelectedTab = page;
            Application.DoEvents();
        }

        //פתיחת מסך מהתפריט של המשתמש המחובר
        private static void Open(string menuText)
        {
            MenuEntry entry = mainForm.currentMenu.FirstOrDefault(m => m.Text == menuText);
            if (entry == null) throw new Exception("בתפריט אין פריט בשם " + menuText);
            Theme.Messages.Clear();
            entry.Go();
            Application.DoEvents();
        }

        /// <summary>פותח כל מסך בתפריט של המשתמש המחובר, ובוחר כל שורה בכל טבלה שבו.</summary>
        private static void OpenAllScreens()
        {
            foreach (MenuEntry entry in mainForm.currentMenu.ToList())
            {
                string result = "נפתח";
                if (!entry.IsBuilt)
                {
                    notBuilt++;
                    rows.AppendLine("| " + current + " | המסך " + entry.Text + " | תפריט | נפתח | עוד לא נבנה | חסר |");
                    continue;
                }
                try
                {
                    Open(entry.Text);
                    foreach (DataGridView grid in All(Screen()).OfType<DataGridView>().ToList())
                    {
                        ShowTabOf(grid);
                        for (int i = 0; i < Math.Min(grid.Rows.Count, 20); i++) Select(grid, i);
                    }
                    if (Message() != "") result = Message();
                }
                catch (Exception ex) { result = "שגיאה: " + (ex.InnerException ?? ex).Message; }
                Check("המסך " + entry.Text, "תפריט", "נפתח", result);
                mainForm.showHome();
            }
        }

        private static IEnumerable<Control> All(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (Control inner in All(c)) yield return inner;
            }
        }

        //מילוי שדה. נכשל אם המשתמש לא היה יכול למלא אותו
        private static void Set(string name, object value)
        {
            Control c = Find<Control>(name);
            TextBoxBase text = c as TextBoxBase;
            if (!c.Visible || !c.Enabled || (text != null && text.ReadOnly)) throw new Exception("המשתמש לא יכול לשנות את השדה " + name);
            if (c is ComboBox)
            {
                ComboBox combo = (ComboBox)c;
                int i = combo.Items.Cast<object>().ToList().FindIndex(x => combo.GetItemText(x) == value.ToString());
                if (i < 0) throw new Exception("ברשימה " + name + " אין ערך " + value);
                combo.SelectedIndex = i;
            }
            else if (c is NumericUpDown) ((NumericUpDown)c).Value = Convert.ToDecimal(value);
            else if (c is DateTimePicker) ((DateTimePicker)c).Value = Convert.ToDateTime(value);
            else if (c is CheckBox) ((CheckBox)c).Checked = (bool)value;
            else c.Text = value.ToString();
        }

        //לחיצה על כפתור. answer היא התשובה לשאלת אישור, אם תופיע
        private static void Click(string name, bool answer = true)
        {
            Button b = Find<Button>(name);
            if (!b.Visible || !b.Enabled) throw new Exception("המשתמש לא יכול ללחוץ על הכפתור " + name);
            Theme.Messages.Clear();
            Theme.TestAnswer = answer;
            b.PerformClick();
            Application.DoEvents();
        }

        private static int RowOf(string gridName, string text)
        {
            return Find<DataGridView>(gridName).Rows.Cast<DataGridViewRow>().ToList()
                .FindIndex(r => r.Cells.Cast<DataGridViewCell>().Any(c => Plain(c.FormattedValue) == text));
        }

        //טקסט בלי סימני הכיווניות הנסתרים ש-Theme מוסיף למספרים ולטלפונים
        private static string Plain(object value)
        {
            return new string(Convert.ToString(value).Where(c => char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.Format).ToArray());
        }

        private static bool HasRow(string gridName, string text) { return RowOf(gridName, text) >= 0; }

        //בחירת השורה הראשונה שבאחד התאים שלה מופיע הטקסט
        private static void SelectRow(string gridName, string text)
        {
            int i = RowOf(gridName, text);
            if (i < 0) throw new Exception("בטבלה " + gridName + " אין שורה עם " + text);
            Select(Find<DataGridView>(gridName), i);
        }

        private static void Select(DataGridView grid, int row)
        {
            grid.Focus();
            grid.ClearSelection();
            grid.CurrentCell = grid.Rows[row].Cells.Cast<DataGridViewCell>().First(c => c.Visible);
            grid.Rows[row].Selected = true;
            Application.DoEvents();
        }

        //ערך אחד מבסיס הנתונים עצמו, ולא מהרשימות בזיכרון
        private static object Db(string sql)
        {
            SqlDataReader reader = new SQL_CON().execute_query(new SqlCommand(sql));
            if (reader == null) throw new Exception("השאילתה נכשלה: " + sql);
            using (reader) return reader.Read() ? reader.GetValue(0) : null;
        }
    }
}
