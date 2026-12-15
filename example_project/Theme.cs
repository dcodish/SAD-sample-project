using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Example_Project
{
    public enum NavStyle { Side, Top, Tiles }          // תפריט צד / תפריט עליון / אריחים במסך הבית בלבד
    public enum LoginStyle { Split, Banner }           // מסך כניסה מחולק / פס עליון
    public enum ButtonLook { Solid, Soft, Outline }    // כפתור מלא / גוון בהיר / מסגרת
    public enum TableLook { Striped, Lines, Header }   // שורות מתחלפות / קווים / כותרת צבעונית
    public enum Density { Comfortable, Compact }       // מרווח / צפוף

    /// <summary>
    /// העיצוב של כל המערכת, במקום אחד.
    /// mainForm.showPanel קורא ל-Theme.Apply על כל מסך, ולכן אף מסך לא קובע לעצמו צבעים, גופנים או כיווניות.
    ///
    /// איך מסמנים תפקיד של פקד: במאפיין Tag (אפשר גם מתוך ה-Designer):
    ///   Label:   "title" כותרת המסך, "subtitle" כותרת משנה, "muted" טקסט משני
    ///   Panel:   "card" משטח תוכן עם מסגרת, "brand" אזור המותג במסך הכניסה
    ///   Button:  "primary" הפעולה הראשית, "danger" מחיקה. כפתור בלי Tag הוא משני
    ///   TextBox: "ltr" שדה שנכתב משמאל לימין (מייל, טלפון, קישור)
    /// </summary>
    public static class Theme
    {
        // === DESIGN CHOICES START ===
        public static readonly string SystemName = "ניהול הזמנות";
        public static readonly string Tagline = "כל ההזמנות, המשלוחים והעובדים במקום אחד";
        public static readonly string LogoFile = "";
        public static readonly Color Primary = Hex("#1F4E79");
        public static readonly Color Accent = Hex("#E08E45");
        public static readonly Color Background = Hex("#F3F6FA");
        public static readonly Color Surface = Hex("#FFFFFF");
        public static readonly Color Ink = Hex("#1F2933");
        public static readonly string FontName = "Segoe UI";
        public static readonly NavStyle Navigation = NavStyle.Side;
        public static readonly LoginStyle Login = LoginStyle.Split;
        public static readonly ButtonLook Buttons = ButtonLook.Solid;
        public static readonly TableLook Tables = TableLook.Striped;
        public static readonly Density Spacing = Density.Comfortable;
        // === DESIGN CHOICES END ===

        // צבעים שנגזרים מהבחירות, כדי שהטקסט תמיד יהיה קריא
        public static readonly Color Danger = Hex("#B3261E");
        public static readonly Color OnPrimary = TextOn(Primary);
        public static readonly Color Border = Mix(Ink, Surface, 0.18);
        public static readonly Color Muted = Mix(Ink, Surface, 0.68);

        private static bool Compact { get { return Spacing == Density.Compact; } }
        private static float BaseSize { get { return Compact ? 9.75F : 10.75F; } }

        // =====================================================================
        // אתחול: תאריכים ומספרים בפורמט ישראלי. נקרא פעם אחת בתחילת Main
        // =====================================================================
        public static void InitHebrew()
        {
            CultureInfo he = new CultureInfo("he-IL");
            he.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            he.DateTimeFormat.ShortTimePattern = "HH:mm";
            he.NumberFormat.NegativeSign = "-";
            CultureInfo.CurrentCulture = he;
            CultureInfo.CurrentUICulture = he;
            CultureInfo.DefaultThreadCurrentCulture = he;
            CultureInfo.DefaultThreadCurrentUICulture = he;
        }

        // =====================================================================
        // החלת העיצוב על מסך שלם
        // =====================================================================
        public static void Apply(UserControl screen)
        {
            screen.RightToLeft = RightToLeft.Yes;
            screen.BackColor = Background;
            screen.ForeColor = Ink;
            screen.Font = MakeFont(BaseSize, FontStyle.Regular);
            foreach (Control c in screen.Controls)
                Style(c, Background);
        }

        private static void Style(Control c, Color behind)
        {
            string role = c.Tag as string ?? "";

            if (c is Button) { StyleButton((Button)c, role); return; }
            if (c is DataGridView) { StyleGrid((DataGridView)c); return; }
            if (c is TextBoxBase || c is ComboBox || c is DateTimePicker || c is NumericUpDown || c is ListControl)
            {
                StyleInput(c, role);
                return;
            }

            if (c is Label || c is CheckBox) SpaceInTable(c);
            if (c is Label) StyleLabel((Label)c, role, behind);
            else if (role == "brand") StyleBrand(c);
            else if (role == "card")
            {
                c.BackColor = Surface;
                c.Paint += PaintBorder;
                c.Resize += Redraw;
            }
            else
            {
                c.BackColor = behind;
                c.ForeColor = Ink;
                c.Font = MakeFont(BaseSize, FontStyle.Regular);
                if (c is TabControl) StyleTabs((TabControl)c);
            }

            foreach (Control child in c.Controls)
                Style(child, c is TabControl ? behind : c.BackColor);    // ל-TabControl אין צבע רקע משלו
        }

        // לשוניות: הראשונה מימין, והלשונית שנבחרה בצבע הראשי
        private static void StyleTabs(TabControl tabs)
        {
            tabs.RightToLeft = RightToLeft.Yes;
            tabs.RightToLeftLayout = true;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            int width = Px(tabs, 90);
            foreach (TabPage page in tabs.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                width = Math.Max(width, TextRenderer.MeasureText(page.Text, tabs.Font).Width + Px(tabs, 28));
            }
            tabs.ItemSize = new Size(width, Px(tabs, Compact ? 28 : 34));
            tabs.DrawItem += (sender, e) =>
            {
                bool chosen = e.Index == tabs.SelectedIndex;
                using (SolidBrush back = new SolidBrush(chosen ? Primary : Surface))
                    e.Graphics.FillRectangle(back, e.Bounds);
                // TextRenderer ולא DrawString: בפקד שהפריסה שלו הפוכה DrawString מצייר כתב ראי
                TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, e.Bounds, chosen ? OnPrimary : Ink,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.RightToLeft);
            };
        }

        private static void StyleLabel(Label l, string role, Color behind)
        {
            bool onBrand = behind == Primary;
            Color strong = onBrand ? OnPrimary : ReadableOn(Primary, behind);
            l.BackColor = behind;
            l.Font = MakeFont(BaseSize, FontStyle.Regular);
            l.ForeColor = onBrand ? OnPrimary : Ink;
            if (role == "title") { l.Font = MakeFont(Compact ? 17F : 20F, FontStyle.Bold); l.ForeColor = strong; }
            if (role == "subtitle") { l.Font = MakeFont(BaseSize + 2F, FontStyle.Bold); l.ForeColor = strong; }
            if (role == "muted") l.ForeColor = onBrand ? Mix(OnPrimary, Primary, 0.85) : Muted;
        }

        // בטבלת שדות, שורה שיש בה רק טקסט או תיבת סימון מקבלת את הגובה של שורה עם שדה קלט
        private static void SpaceInTable(Control c)
        {
            TableLayoutPanel t = c.Parent as TableLayoutPanel;
            if (t == null || !t.AutoSize) return;
            int gap = Px(c, Compact ? 6 : 10);
            c.Margin = new Padding(c.Margin.Left, gap, c.Margin.Right, gap);
        }

        private static void StyleInput(Control c, string role)
        {
            c.Font = MakeFont(BaseSize, FontStyle.Regular);
            int gap = Px(c, Compact ? 3 : 6);
            c.Margin = new Padding(3, gap, 3, gap);

            if (c is TextBox)
            {
                TextBox t = (TextBox)c;
                t.BorderStyle = BorderStyle.FixedSingle;
                t.BackColor = Surface;
                t.ForeColor = Ink;
                // מייל, טלפון, סיסמה וקישור נכתבים משמאל לימין גם בתוך מסך עברי
                if (role == "ltr" || Regex.IsMatch(t.Name, "mail|phone|mobile|password|url|website", RegexOptions.IgnoreCase))
                {
                    t.RightToLeft = RightToLeft.No;
                    t.TextAlign = HorizontalAlignment.Right;
                }
            }
            if (c is ComboBox)
            {
                ComboBox cb = (ComboBox)c;
                cb.BackColor = Surface;
                cb.ForeColor = Ink;
                cb.MinimumSize = new Size(0, cb.Font.Height + Px(cb, 8));
            }
            if (c is DateTimePicker)
            {
                DateTimePicker d = (DateTimePicker)c;
                d.RightToLeftLayout = true;
                if (d.Format != DateTimePickerFormat.Custom)
                {
                    d.CustomFormat = d.Format == DateTimePickerFormat.Time ? "HH:mm" : "dd/MM/yyyy";
                    d.Format = DateTimePickerFormat.Custom;
                }
            }
        }

        // =====================================================================
        // כפתורים
        // =====================================================================
        private static void StyleButton(Button b, string role)
        {
            if (role == "tile") { StyleTile(b); return; }
            if (role == "" && b.Text.Contains("מחק")) role = "danger";
            Color main = role == "danger" ? Danger : Primary;

            b.Font = MakeFont(BaseSize, FontStyle.Bold);
            b.Margin = new Padding(Px(b, 4));
            b.MinimumSize = new Size(Px(b, 96), Px(b, Compact ? 32 : 40));
            b.FlatAppearance.BorderSize = 1;

            if (role != "primary" && role != "danger")      // כפתור משני
                PaintButton(b, Surface, Ink, Border, Mix(Ink, Surface, 0.07));
            else if (Buttons == ButtonLook.Solid)
                PaintButton(b, main, TextOn(main), main, Mix(main, Color.Black, 0.85));
            else if (Buttons == ButtonLook.Soft)
                PaintButton(b, Mix(main, Surface, 0.28), ReadableOn(main, Mix(main, Surface, 0.28)), Mix(main, Surface, 0.28), Mix(main, Surface, 0.42));
            else
                PaintButton(b, Surface, ReadableOn(main, Surface), main, Mix(main, Surface, 0.12));
        }

        private static void PaintButton(Button b, Color back, Color fore, Color border, Color hover)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.ForeColor = fore;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = hover;

            //כפתור שאי אפשר ללחוץ עליו כרגע (Enabled = false) מוצג באפור
            EventHandler paint = (sender, e) =>
            {
                b.BackColor = b.Enabled ? back : Mix(Ink, Surface, 0.08);
                b.FlatAppearance.BorderColor = b.Enabled ? border : Border;
            };
            paint(b, EventArgs.Empty);
            b.EnabledChanged += paint;
        }

        private static void StyleTile(Button b)
        {
            b.Size = new Size(Px(b, Compact ? 200 : 230), Px(b, Compact ? 78 : 104));
            b.Margin = new Padding(Px(b, 8));
            b.Padding = new Padding(Px(b, 14), 0, Px(b, 14), 0);
            b.Font = MakeFont(BaseSize + 1.5F, FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleLeft;       // במסך RTL זהו הצד הימני
            b.FlatAppearance.BorderSize = 1;
            PaintButton(b, Surface, ReadableOn(Primary, Surface), Border, Mix(Primary, Surface, 0.12));
            b.Paint += PaintTileStripe;
        }

        private static void PaintTileStripe(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            int w = Px(c, 6);
            using (SolidBrush brush = new SolidBrush(Accent))
                e.Graphics.FillRectangle(brush, c.Width - w, 0, w, c.Height);
        }

        // =====================================================================
        // טבלאות
        // =====================================================================
        private static void StyleGrid(DataGridView g)
        {
            g.RightToLeft = RightToLeft.Yes;                 // העמודה הראשונה מימין
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            DataGridViewCellStyle cell = g.DefaultCellStyle;
            cell.Font = MakeFont(BaseSize, FontStyle.Regular);
            cell.BackColor = Surface;
            cell.ForeColor = Ink;
            cell.SelectionBackColor = Mix(Primary, Surface, 0.22);
            cell.SelectionForeColor = Ink;
            cell.Alignment = DataGridViewContentAlignment.MiddleLeft;   // במסך RTL זהו הצד הימני
            cell.Padding = new Padding(6, 0, 6, 0);

            Color headBack = Surface;
            if (Tables == TableLook.Striped) headBack = Mix(Primary, Surface, 0.14);
            if (Tables == TableLook.Header) headBack = Primary;
            DataGridViewCellStyle head = g.ColumnHeadersDefaultCellStyle;
            head.Font = MakeFont(BaseSize, FontStyle.Bold);
            head.BackColor = headBack;
            head.ForeColor = ReadableOn(Primary == headBack ? OnPrimary : Primary, headBack);
            head.SelectionBackColor = headBack;
            head.SelectionForeColor = head.ForeColor;
            head.Alignment = DataGridViewContentAlignment.MiddleLeft;
            head.Padding = new Padding(6, 0, 6, 0);
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = Px(g, Compact ? 32 : 42);

            if (Tables == TableLook.Striped)
                g.AlternatingRowsDefaultCellStyle.BackColor = Mix(Primary, Surface, 0.05);

            int height = Px(g, Compact ? 28 : 38);
            g.RowTemplate.Height = height;
            foreach (DataGridViewRow r in g.Rows)
                r.Height = height;

            g.CellFormatting -= FormatCell;
            g.CellFormatting += FormatCell;
        }

        // רוחב כל עמודה לפי התוכן שלה, כדי שגם טבלה עם הרבה עמודות תיקרא. מי שקבע FillWeight בעצמו, הקביעה שלו נשמרת
        private static void FitColumns(DataGridView g)
        {
            List<DataGridViewColumn> columns = g.Columns.Cast<DataGridViewColumn>().Where(col => col.Visible).ToList();
            if (columns.Any(col => col.FillWeight != 100F)) return;
            foreach (DataGridViewColumn col in columns)
            {
                int width = TextRenderer.MeasureText(col.HeaderText, g.ColumnHeadersDefaultCellStyle.Font).Width;
                foreach (DataGridViewRow r in g.Rows.Cast<DataGridViewRow>().Take(100))
                    width = Math.Max(width, TextRenderer.MeasureText(Convert.ToString(r.Cells[col.Index].FormattedValue), g.DefaultCellStyle.Font).Width);
                col.FillWeight = Math.Min(width + Px(g, 24), Px(g, 320));
                col.MinimumWidth = Math.Min(width + Px(g, 24), Px(g, 200));   // אין מקום לכל העמודות? נפתח פס גלילה, והטקסט לא נחתך
            }
        }

        /// <summary>טבלה נפתחת בלי שורה מסומנת, ועם עמודות ברוחב שמתאים לתוכן. נקרא מ-showPanel אחרי שהמסך הוצג.</summary>
        public static void ClearSelections(Control root)
        {
            if (root is DataGridView)
            {
                FitColumns((DataGridView)root);
                ((DataGridView)root).ClearSelection();
            }
            foreach (Control c in root.Controls) ClearSelections(c);
        }

        // תאריך בלי שעה מוצג כתאריך בלבד, וטקסט בלי עברית (טלפון, מייל, קוד) שומר על הסדר שלו בתוך שורה עברית
        private static void FormatCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value is DateTime)
            {
                DateTime d = (DateTime)e.Value;
                e.Value = d.ToString(d.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }
            else if (e.Value is string && !HasHebrew((string)e.Value))
            {
                e.Value = Ltr((string)e.Value);
                e.FormattingApplied = true;
            }
        }

        private static bool HasHebrew(string s) { return s.Any(ch => ch >= '֐' && ch <= '׿'); }

        /// <summary>
        /// עוטף טקסט שנכתב משמאל לימין, כדי שלא יתהפך כשמשרשרים אותו למשפט בעברית:
        /// label.Text = "טלפון: " + Theme.Ltr(customer.getPhone());
        /// </summary>
        public static string Ltr(string s) { return "‪" + s + "‬"; }

        // =====================================================================
        // אזור המותג במסך הכניסה
        // =====================================================================
        private static void StyleBrand(Control c)
        {
            c.BackColor = Primary;
            if (Login == LoginStyle.Split)
            {
                c.Dock = DockStyle.Right;
                c.Width = Px(c, 420);
            }
            else
            {
                c.Dock = DockStyle.Top;
                c.Height = Px(c, 200);
            }
        }

        /// <summary>הלוגו של המערכת, או null אם לא הוגדר. הקובץ נשמר ליד קובץ ההרצה.</summary>
        public static Image LoadLogo()
        {
            if (LogoFile == "") return null;
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, LogoFile);
            return System.IO.File.Exists(path) ? Image.FromFile(path) : null;
        }

        // =====================================================================
        // תפריט הניווט ואריחי מסך הבית. שניהם נבנים מאותה רשימה של MenuEntry
        // =====================================================================
        public static void FillTiles(FlowLayoutPanel flow, List<MenuEntry> menu)
        {
            ClearControls(flow);
            foreach (MenuEntry entry in menu)
            {
                MenuEntry target = entry;
                Button b = new Button();
                b.Text = target.Text;
                b.Tag = "tile";
                b.Click += (s, e) => target.Go();
                flow.Controls.Add(b);
            }
        }

        /// <summary>
        /// מרוקן מיכל ומשחרר את הפקדים שהיו בו. Controls.Clear לבדו לא משחרר אותם, ואחרי הרבה מעברים
        /// בין מסכים נגמרים ל-Windows המשאבים (Error creating window handle).
        /// השחרור נדחה לסוף הפעולה הנוכחית, כי הכפתור שנלחץ נמצא בדרך כלל במסך שמתחלף.
        /// </summary>
        public static void ClearControls(Control container)
        {
            Control[] old = container.Controls.Cast<Control>().ToArray();
            container.Controls.Clear();
            if (old.Length == 0) return;
            Action release = () => { foreach (Control c in old) c.Dispose(); };
            if (container.IsHandleCreated) container.BeginInvoke(release);
            else release();
        }

        public static void BuildMenu(Panel nav, List<MenuEntry> menu, string userName, Action logout)
        {
            bool side = Navigation == NavStyle.Side;
            int itemWidth = Px(nav, 200);

            ClearControls(nav);
            nav.RightToLeft = RightToLeft.Yes;
            nav.BackColor = Primary;
            nav.Dock = side ? DockStyle.Right : DockStyle.Top;
            if (side) nav.Width = Px(nav, 226);
            nav.Visible = true;

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Fill;
            flow.BackColor = Primary;
            flow.AutoScroll = side;
            flow.FlowDirection = side ? FlowDirection.TopDown : FlowDirection.LeftToRight;
            flow.WrapContents = !side;
            flow.Padding = new Padding(Px(nav, 10));

            flow.Controls.Add(NavLabel(SystemName, BaseSize + 4F, FontStyle.Bold, OnPrimary, side, itemWidth, 4));
            if (userName != "")
                flow.Controls.Add(NavLabel("שלום, " + userName, BaseSize, FontStyle.Regular, Mix(OnPrimary, Primary, 0.85), side, itemWidth, 14));

            if (Navigation == NavStyle.Tiles)
                flow.Controls.Add(NavButton("מסך הבית", side, itemWidth, () => mainForm.showHome()));
            else
                foreach (MenuEntry entry in menu)
                {
                    MenuEntry target = entry;
                    flow.Controls.Add(NavButton(target.Text, side, itemWidth, () => target.Go()));
                }
            flow.Controls.Add(NavButton("יציאה", side, itemWidth, logout));
            nav.Controls.Add(flow);

            if (!side)
            {
                // תפריט עליון: הגובה גדל אם הכפתורים יורדים שורה
                flow.Layout += (s, e) =>
                {
                    int bottom = 0;
                    foreach (Control c in flow.Controls) bottom = Math.Max(bottom, c.Bottom);
                    nav.Height = bottom + Px(nav, 10);
                };
                flow.PerformLayout();
            }
        }

        private static Label NavLabel(string text, float size, FontStyle style, Color color, bool side, int width, int below)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = MakeFont(size, style);
            l.ForeColor = color;
            l.AutoSize = true;
            if (side)
            {
                l.MaximumSize = new Size(width, 0);
                l.Margin = new Padding(Px(l, 6), Px(l, 4), Px(l, 6), Px(l, below));
            }
            else
            {
                l.Anchor = AnchorStyles.None;
                l.Margin = new Padding(Px(l, 6), 0, Px(l, 6), 0);
            }
            return l;
        }

        private static Button NavButton(string text, bool side, int width, Action action)
        {
            Button b = new Button();
            b.Text = text;
            b.Font = MakeFont(BaseSize + 0.5F, FontStyle.Regular);
            b.FlatAppearance.BorderSize = 0;
            b.Margin = new Padding(0, 1, 0, 1);
            int height = Px(b, Compact ? 32 : 40);
            if (side)
            {
                b.Size = new Size(width, height);
                b.TextAlign = ContentAlignment.MiddleLeft;       // במסך RTL זהו הצד הימני
            }
            else
            {
                b.AutoSize = true;
                b.MinimumSize = new Size(0, height);
            }
            PaintButton(b, Primary, OnPrimary, Primary, Mix(OnPrimary, Primary, 0.16));
            b.Click += (s, e) => action();
            return b;
        }

        // =====================================================================
        // הודעות למשתמש. MessageBox רגיל מציג עברית משמאל לימין, ולכן תמיד משתמשים במתודות האלה
        // =====================================================================
        private const MessageBoxOptions Rtl = MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign;

        // כשהרשימה אינה null, ההודעות נאספות אליה ולא קופצות למסך (בשימוש של ScreenShots, של ScreenTests ושל Program.runTimeActions)
        public static List<string> Messages = null;
        //התשובה לשאלות אישור כשההודעות נאספות (בשימוש של ScreenTests)
        public static bool TestAnswer = false;

        //טקסט ריק לא מוצג: כך מסומן שההודעה כבר הוצגה (SQL_CON.AlreadyShown)
        public static void Info(string text) { if (!string.IsNullOrEmpty(text)) ShowMessage(text, "הודעה", MessageBoxIcon.Information); }
        public static void Error(string text) { if (!string.IsNullOrEmpty(text)) ShowMessage(text, "שגיאה", MessageBoxIcon.Warning); }

        /// <summary>שאלת כן/לא. מחזירה true רק אם המשתמש אישר. חובה לפני מחיקה.</summary>
        public static bool Confirm(string text)
        {
            if (Messages != null) { Messages.Add("אישור: " + text); return TestAnswer; }
            return MessageBox.Show(text, "אישור", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                   MessageBoxDefaultButton.Button2, Rtl) == DialogResult.Yes;
        }

        private static void ShowMessage(string text, string title, MessageBoxIcon icon)
        {
            if (Messages != null) { Messages.Add(title + ": " + text); return; }
            MessageBox.Show(text, title, MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1, Rtl);
        }

        // =====================================================================
        // כלי עזר לצבעים, לגופן ולגודל
        // =====================================================================
        private static Color Hex(string hex) { return ColorTranslator.FromHtml(hex); }

        // amount הוא החלק של a בתערובת, בין 0 ל-1
        private static Color Mix(Color a, Color b, double amount)
        {
            return Color.FromArgb(
                (int)Math.Round(a.R * amount + b.R * (1 - amount)),
                (int)Math.Round(a.G * amount + b.G * (1 - amount)),
                (int)Math.Round(a.B * amount + b.B * (1 - amount)));
        }

        private static double Luminance(Color c)
        {
            double[] v = new double[] { c.R / 255.0, c.G / 255.0, c.B / 255.0 };
            for (int i = 0; i < 3; i++)
                v[i] = v[i] <= 0.03928 ? v[i] / 12.92 : Math.Pow((v[i] + 0.055) / 1.055, 2.4);
            return 0.2126 * v[0] + 0.7152 * v[1] + 0.0722 * v[2];
        }

        private static double Contrast(Color a, Color b)
        {
            double x = Luminance(a), y = Luminance(b);
            return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
        }

        // לבן או כהה: מה שקריא יותר על הרקע
        private static Color TextOn(Color back)
        {
            Color dark = Hex("#1A1A1A");
            return Contrast(Color.White, back) >= 4.5 || Contrast(Color.White, back) >= Contrast(dark, back) ? Color.White : dark;
        }

        // הצבע עצמו אם הוא קריא על הרקע, אחרת גרסה כהה או בהירה יותר שלו
        private static Color ReadableOn(Color c, Color back)
        {
            Color target = TextOn(back);
            for (int keep = 10; keep > 0; keep--)
            {
                Color candidate = Mix(c, target, keep / 10.0);
                if (Contrast(candidate, back) >= 4.5) return candidate;
            }
            return target;
        }

        // גופן שלא מותקן במחשב מוחלף ב-Segoe UI, שקיים בכל Windows
        private static Font MakeFont(float size, FontStyle style)
        {
            bool installed = FontFamily.Families.Any(f => f.Name == FontName);
            return new Font(installed ? FontName : "Segoe UI", size, style);
        }

        private static int Px(Control c, int pixels) { return pixels * c.DeviceDpi / 96; }

        private static void PaintBorder(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            using (Pen pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width - 1, c.Height - 1);
        }

        private static void Redraw(object sender, EventArgs e) { ((Control)sender).Invalidate(); }
    }
}
