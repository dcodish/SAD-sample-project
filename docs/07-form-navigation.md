# ניווט בין מסכים: Panel Navigation

מדריך זה מסביר כיצד עובד הניווט בין מסכים בפרויקט.

## 1. העיקרון: חלון אחד, תוכן מתחלף

במקום לפתוח חלונות חדשים לכל מסך, יש לנו **חלון ראשי אחד** (`mainForm`) עם **Panel** שמחליף את התוכן שבתוכו.

```
┌─────────────────────────────────┐
│  mainForm (חלון יחיד)           │
│  ┌───────────────────────────┐  │
│  │                           │  │
│  │   panelMain               │  │
│  │                           │  │
│  │   כאן נטען תוכן מתחלף:   │  │
│  │   LoginPanel              │  │
│  │   CRUDPanel               │  │
│  │   CreateWorkerPanel       │  │
│  │   ...                     │  │
│  │                           │  │
│  └───────────────────────────┘  │
└─────────────────────────────────┘
```

## 2. איך זה עובד

### mainForm: המעטפת
```csharp
public partial class mainForm : Form
{
    private static mainForm instance;

    public mainForm()
    {
        InitializeComponent();
        instance = this;
        showPanel(new LoginPanel());  // מסך ראשון
    }

    // זו הדרך היחידה לנווט בין מסכים!
    public static void showPanel(UserControl panel)
    {
        Theme.Apply(panel);                   // עיצוב ועברית, לכל מסך
        instance.panelMain.Controls.Clear();  // ניקוי המסך הקודם
        panel.Dock = DockStyle.Fill;          // מילוי כל השטח
        instance.panelMain.Controls.Add(panel);
    }
}
```

### כל מסך: UserControl
```csharp
public partial class CRUDPanel : UserControl  // לא Form!
{
    // ...
}
```

## 3. ניווט: שורה אחת

כדי לעבור למסך אחר, שורה אחת:

```csharp
mainForm.showPanel(new CRUDPanel(emp));       // מעבר למסך הבית של המנהל שהתחבר
mainForm.showPanel(new LoginPanel());         // חזרה למסך כניסה
mainForm.showPanel(new CreateWorkerPanel());  // מעבר ליצירת עובד
mainForm.showHome();                          // חזרה למסך הבית של המשתמש המחובר
```

### דוגמה: תפריט של תפקיד
מסך הבית מגדיר רשימה אחת, וממנה נבנים גם האריחים במסך וגם התפריט הקבוע (ראו `CRUDPanel.cs`):
```csharp
List<MenuEntry> menu = new List<MenuEntry>();
menu.Add(new MenuEntry("ניהול עובדים", () => new WorkerPanel()));
menu.Add(new MenuEntry("ניהול מוצרים", null));   // מסך שעוד לא נבנה

Theme.FillTiles(flow_tiles, menu);
mainForm.showMenu(menu, user.getName(), () => new CRUDPanel(user));   // user: העובד שהתחבר, מתקבל בבנאי של מסך הבית
```

### דוגמה: חזרה אחרי פעולה
```csharp
private void Add_button_Click(object sender, EventArgs e)
{
    Worker W = new Worker(..., true);         // ביצוע הפעולה
    mainForm.showHome();                      // חזרה למסך הבית
}
```

## 4. UserControl vs Form: מה ההבדל?

| | Form | UserControl |
|---|------|-------------|
| **מה זה** | חלון עצמאי | פאנל תוכן |
| **יצירה ב-VS** | Add > Windows Form | Add > User Control |
| **Designer** | זהה! אותו drag & drop | זהה! |
| **סרגל כותרת** | יש (title bar, X) | אין |
| **שימוש** | `mainForm` בלבד | כל שאר המסכים |

> **בפרויקט שלנו:** רק `mainForm` הוא Form. כל שאר המסכים הם UserControl.

## 5. זרימת הניווט בדוגמה

```
LoginPanel
  │
  ├── כניסה כמנהל (1111) ──→ CRUDPanel
  │                            ├── ניהול עובדים ──→ WorkerPanel ──→ חזרה ל-CRUDPanel
  │                            ├── יצירת עובד ──→ CreateWorkerPanel ──→ חזרה ל-CRUDPanel
  │                            ├── עדכון/מחיקה ──→ UpdateDeletePanel ──→ חזרה ל-CRUDPanel
  │                            ├── הזמנת משלוח ──→ CreateDeliveryOrderPanel ──→ חזרה ל-CRUDPanel
  │                            ├── הזמנת איסוף ──→ CreatePickupOrderPanel ──→ חזרה ל-CRUDPanel
  │                            └── יציאה ──→ LoginPanel
  │
  ├── כניסה כעובד ──→ WatchOrdersPanel ──→ חזרה ל-LoginPanel
  │
```

## 6. איך להוסיף מסך חדש

1. Right Click על הפרויקט > **Add > User Control**
2. תנו שם שמסתיים ב-`Panel` (למשל `CustomerListPanel`)
3. עצבו את המסך ב-Designer בעזרת `TableLayoutPanel`, ‏`FlowLayoutPanel` ו-`Dock`, כמו ב-`WorkerPanel`. צבעים, גופנים וכיווניות מגיעים מ-`Theme`, לא מהמסך
4. הוסיפו כפתור חזרה שמנווט בחזרה:
```csharp
private void back_Click(object sender, EventArgs e)
{
    mainForm.showHome();  // או למסך שממנו הגעתם
}
```
5. הוסיפו שורה לתפריט במסך הבית של התפקיד:
```csharp
menu.Add(new MenuEntry("לקוחות", () => new CustomerListPanel()));
```

## 7. העברת נתונים בין מסכים

אם מסך צריך לקבל נתונים (למשל: מסך הזמנות צריך לדעת איזה עובד), העבירו דרך הבנאי:

```csharp
// ניווט עם העברת נתונים
mainForm.showPanel(new WatchOrdersPanel(emp));  // מעבירים את העובד

// במסך המקבל
public partial class WatchOrdersPanel : UserControl
{
    Worker w;
    public WatchOrdersPanel(Worker w)  // מקבלים בבנאי
    {
        InitializeComponent();
        this.w = w;
    }
}
```

## 8. סיכום: חוקי הניווט

1. **לנווט למסך** → `mainForm.showPanel(new MyPanel())`
2. **לחזור** → `mainForm.showPanel(new PreviousPanel())`
3. **להעביר נתונים** → דרך הבנאי של ה-Panel
4. **להוסיף מסך** → Add > User Control, שם שמסתיים ב-Panel
5. **לעולם לא** → `Show()`, `Hide()`, `Close()`, `ShowDialog()`
