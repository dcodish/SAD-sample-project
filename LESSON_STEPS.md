---
title: "שלבי השיעור"
subtitle: "מניתוח לפיתוח: המדריך המלא"
course: "ניתוח ועיצוב מערכות מידע, אוניברסיטת בן-גוריון, הנדסת תעשייה וניהול"
author: "מרצה: דוד קודיש"
lang: he
dir: rtl
---

המדריך המלא של השיעור: כל שלב, כל Prompt, וההסבר למה כל דבר נעשה כפי שהוא נעשה.

---

## מה אנחנו עושים היום

**המטרה:** לקחת את הניתוח והעיצוב שהקבוצה שלכם כבר עשתה, ולהפוך אותם למערכת שרצה.
בסוף השיעור יהיו לכם בסיס נתונים עם הטבלאות שלכם, אפליקציית WinForms שנפתחת,
מסך התחברות אמיתי, ומסכים עובדים.

### הרעיון שמאחורי השיעור

השיעור הזה הוא לא "איך לתכנת מהר יותר". הוא על **חלוקת העבודה הנכונה בין אדם לסוכן AI**:

| מה שרק אתם יכולים לעשות | מה שהסוכן עושה טוב יותר מכם |
|---|---|
| להחליט מה המערכת צריכה לעשות | לתרגם החלטה שכבר התקבלה לקוד |
| לזהות שהניתוח שלכם סותר את עצמו | לכתוב 40 Stored Procedures בלי טעות הקלדה |
| לדעת מה נכון לתחום העסקי שלכם | לייצר 10 מסכים באותה תבנית |
| **לבדוק שמה שנוצר תואם למה שהתכוונתם** | להריץ, לתקן שגיאות, ולנסות שוב |

הטור השמאלי הוא מה שהופך את השיעור למהיר. **הטור הימני הוא מה שהופך אותו לנכון.**
אם תדלגו על הבדיקות, תקבלו מערכת שמתקמפלת ורצה, ועושה את הדבר הלא נכון, בשקט.

### הקשת של השיעור: ארבעה מעברים

1. **מ-PDF ל-Markdown** (שלב 2): הניתוח שלכם עובר לפורמט ש-Claude קורא היטב.
2. **מ-Markdown להקשר** (שלב 3): נבנה `CLAUDE.md`, מסמך אחד שמתאר את הפרויקט שלכם,
   ו-Claude קורא אותו אוטומטית בכל שיחה. **זה הקובץ החשוב ביותר בפרויקט.**
3. **מהקשר לבסיס נתונים** (שלבים 4–4.5): דיאגרמת המחלקות הופכת לטבלאות אמיתיות עם נתונים.
4. **מבסיס נתונים לאפליקציה** (שלבים 5–6): הטבלאות הופכות למחלקות C# ולמסכים שרצים.

כל מעבר מסתמך על הקודם. שגיאה בשלב 3 מתגלגלת לשלבים 4, 5 ו-6, ולכן שלב הבדיקה
בכל שלב הוא לא המלצה, הוא חלק מהעבודה.

### שלושה עקרונות שחוזרים לאורך כל השיעור

- **נשארים ב-Claude Code.** לא קופצים בין SSMS, טרמינל ודפדפן. גם ה-SQL רץ מתוך Claude.
- **הקבצים הם מקור האמת.** כל שינוי סכמה נכנס לקובץ `.sql` ששמור ב-git.
  בסיס הנתונים הוא תוצר נגזר: אם הוא נמחק, מריצים מחדש את הסקריפטים.
- **בודקים את מה ש-Claude מייצר.** הוא מהיר אבל לא זהיר.

### איך לקרוא את המסמך הזה

- **הקטעים בכחול הם Prompts להעתקה**: הדביקו אותם ב-Claude Code כמו שהם (יש כפתור "העתק").
  הם באנגלית בכוונה: כך הם נוסחו ונבדקו.
- **הטקסט סביבם בעברית מסביר מה קורה ולמה.** אל תדלגו עליו:
  ההסבר הוא מה שמאפשר לכם לזהות מתי Claude טעה.
- כל שלב מסתיים ב**נקודת Commit**: ה-Prompt שם עושה commit **ו-push** יחד.
  אל תעצרו אחרי commit: עד ל-push, חברי הקבוצה לא רואים כלום. ראו את הסעיף
  "שלוש פעולות git" למטה.

---

## פתיחת Session חדש באמצע השיעור

לאורך השיעור תפתחו כמה שיחות חדשות: כשחלון ההקשר מתמלא, או אחרי הפסקה.
**שיחה חדשה מתחילה בלי זיכרון של מה שדיברתם עליו** (הקבצים כמובן נשארים).

**משלב 3 והלאה** זה כמעט לא מורגש: Claude קורא אוטומטית את `CLAUDE.md` ומתמצא מיד.

**לפני שלב 3**, או כשאתם רוצים למקד את Claude מהר, הדביקו את ה-Prompt הקצר הבא
בתחילת השיחה החדשה:

> I'm continuing a university course project, building a C# WinForms order-management-style system from our own analysis documents, driven entirely from Claude Code.
>
> Orient yourself before doing anything: read `CLAUDE.md` at the project root if it exists, list what's in `docs/`, and check whether `scripts/` and a `.sln` already exist. The folder `cloned/` is the course's sample project. Read `cloned/PATTERNS.md` for the architecture conventions we follow, but do not copy its domain content.
>
> Then tell me in a few lines where the project currently stands and what you think the next step is, and wait for me to confirm before changing anything.

זה חוסך לכם הסברים חוזרים, ומונע מ-Claude לנחש.

---

## דרישות קדם: התקנה לפני השיעור

**כל התקנות התוכנה מרוכזות ב-[`PREREQS`](./PREREQS.md).** בצעו אותן לפני השיעור, לא במהלכו.

בקצרה, מה שצריך להיות מותקן: Visual Studio Community (2022 או 2026, שתיהן עובדות),‏ .NET SDK בגרסה 8 ומעלה יחד עם ‏.NET 8 Windows Desktop Runtime,‏ SSMS (כל גרסה עדכנית),‏ Git (כולם: בשלב 1 משכפלים איתו את פרויקט הדוגמה),‏ VSCode, תוסף Claude Code (מחובר עם מנוי Pro/Max פעיל), ‏`uv`, ובסיס נתונים שהוקם עבור הקבוצה ב-Azure SQL (המסלול המומלץ וברירת המחדל בקורס). שלבי ההתקנה המלאים, האימות ופתרון התקלות נמצאים ב-`PREREQS`.

**🍎 על Mac:** האפליקציה היא Windows Forms ולא רצה על macOS. עובדים בתוך Windows במכונה וירטואלית, וכל ההוראות כאן (כולל VSCode ו-Claude Code) מתבצעות בתוכה. ההקמה, והמקשים המקבילים (`fn+F5` להרצה, `Control` במקום `Ctrl`), בסעיף "משתמשי Mac" ב-`PREREQS`.

השיעור מניח שכל מה שב-`PREREQS` עובד על המחשב שלכם. אם לא, תקנו את זה קודם.

### ניהול טוקנים: קראו את זה לפני שאתם מתחילים

רוב הסטודנטים עובדים עם מנוי **Pro** ב-20$. הוא מספיק לשיעור בהחלט, אבל רק אם
לא מבזבזים. שתי ההחלטות שמשפיעות הכי הרבה הן **באיזה מודל אתם משתמשים** ו**כמה
ארוכה השיחה**.

#### באיזה מודל להשתמש

| מודל | מתי | איך |
|---|---|---|
| **Sonnet** | **ברירת המחדל שלכם לכל השיעור.** מתאים לרוב עבודת הקוד ועולה משמעותית פחות מ-Opus | `/model sonnet` |
| **Haiku** | לשלבים מכניים: הרצת SQL, יצירת קוד תבניתי, הרצת סקריפטים, יצירת מסכים חוזרים (שלב 6) | `/model haiku` |
| **Opus** | **הימנעו במנוי Pro.** הוא שורף את המכסה הכי מהר, ואין בו צורך למה שאנחנו עושים | לא רלוונטי |

**בקצרה: התחילו ב-Sonnet, רדו ל-Haiku בשלבים המכניים, אל תשתמשו ב-Opus.**
השלבים שדורשים שיקול דעת אמיתי (2, 3, ומסך הכניסה ב-5.5 ב׳): השאירו ב-Sonnet.

#### מה שורף מכסה יותר מהמודל: שיחה ארוכה

בכל הודעה ש-Claude שולח, **הוא שולח את כל השיחה מחדש**. שאלה קצרה בשיחה שפתוחה
כבר שלוש שעות עולה כמו כל ההיסטוריה הזו. זה הגורם מספר אחת לבזבוז.

- **הריצו `/clear` בין שלבים.** זה **חינם לגמרי** ומאפס את ההקשר. Claude יקרא מחדש
  את `CLAUDE.md` וימשיך לעבוד. הקבצים שלכם לא נוגעים.
- **אל תשאירו שיחה אחת פתוחה כל השיעור.** שלב חדש = `/clear`.
- `/compact` **אינו** חינם: הוא עצמו בקשה גדולה. אם אתם רק עוברים לנושא אחר,
  `/clear` עדיף.
- **`/usage`** מראה כמה נשאר לכם מהמכסה ומה בזבז אותה.

#### שתי הודעות שונות שקל לבלבל ביניהן

- **"Context low" / התראת auto-compact**: **זו לא מגבלת מנוי.** ההקשר של השיחה
  התמלא. הפתרון: `/clear` והמשך עבודה.
- **"You've hit your session limit" / "weekly limit"**: זו כן מגבלת המנוי, והיא
  **משותפת לכל המודלים**. מעבר ל-Haiku *לא* יחזיר לכם גישה; צריך לחכות לאיפוס
  (ההודעה אומרת מתי).
- **"You've hit your Opus limit"**: מגבלה ספציפית למודל אחד. **כאן** מעבר ל-Sonnet
  או Haiku *כן* מחזיר אתכם לעבודה מיד.

> **⚠️ אם הקבוצה חולקת חשבון Claude אחד, שימו לב.** המכסה היא של החשבון, לא של
> המחשב. ארבעה חברי קבוצה שעובדים במקביל על אותו חשבון **לא** מקבלים ארבע מכסות.
> הם מרוקנים מכסה אחת בערך פי ארבע מהר.
>
> לכן, בעבודה על חשבון משותף:
>
> - **עדיף שאדם אחד יריץ את Claude בכל רגע נתון**, ושהשאר יסתכלו, יבדקו את התוצרים
>   ויחליטו יחד. ממילא רוב שלבי השיעור הם החלטה משותפת של הקבוצה.
> - אם כן עובדים במקביל, **הקפידו במיוחד על `/clear`**, כי כל שיחה פתוחה שולחת את
>   ההיסטוריה שלה מחדש בכל הודעה.
> - **הריצו `/usage` מדי פעם** כדי לראות כמה נשאר לחשבון.

#### עוד על Sessions

**Session לא שומר את התקדמות השיחה.** כשסוגרים Session, Claude שוכח את השיחה, אבל
לא את הקבצים שלכם. ה-`CLAUDE.md` הוא מה ש-Claude קורא בתחילת כל Session חדש כדי
להבין את הפרויקט. בצעו commit בסוף כל שלב, כדי שה-Session הבא יתחיל נקי.

---

## שלוש פעולות git: commit, ‏push, ‏pull

בשיעור הקודם זו הייתה שאלת ההבנה הנפוצה ביותר, אז נסגור אותה כאן, לפני שמתחילים.
**אתם לא מקלידים פקודות git בטרמינל**: אתם מבקשים מ-Claude, והוא מריץ. אבל אתם
צריכים לדעת מה ביקשתם.

חשבו על זה כך: יש לכם **עותק על המחשב**, ויש **עותק משותף על GitHub**.

| פעולה | מה היא עושה | לאן | מתי |
|---|---|---|---|
| **`commit`** | שומרת צילום מצב של העבודה שלכם **על המחשב שלכם** | מקומי (GitHub עדיין לא יודע כלום) | בסוף כל שלב, ובכל פעם שמשהו עובד |
| **`push`** | **דוחפת** את ה-commits שלכם לעותק המשותף ב-GitHub | מקומי ‏←‏ GitHub | אחרי כל commit, כדי שהקבוצה תראה |
| **`pull`** | **מושכת** את מה שחברי הקבוצה העלו אל המחשב שלכם | GitHub ‏←‏ מקומי | **לפני** שאתם מתחילים לעבוד |

שלוש נקודות שמסבירות כמעט כל בלבול:

- **commit לבדו לא משתף כלום.** אפשר לעשות עשרה commits ושום חבר קבוצה לא יראה מהם
  כלום עד ה-push. commit הוא "שמור", push הוא "שלח".
- **pull לפני שמתחילים, לא אחרי.** אם תעבדו על עותק ישן ורק אז תמשכו, git יצטרך
  למזג שתי גרסאות של אותם קבצים, וזה בדיוק מה שמייצר קונפליקטים.
- **`push` שנדחה זה לא כישלון.** ההודעה `rejected (fetch first)` פירושה שחבר קבוצה
  העלה משהו אחריכם. מושכים (`pull`), פותרים אם צריך, ודוחפים שוב.

**בתחילת כל ישיבת עבודה (גם באמצע השיעור, אחרי הפסקה), הדביקו קודם כול את זה:**

> Before we start: pull the latest from our group repo with `git pull origin main`, then show me `git status` and the last few commits with `git log --oneline -5`. Tell me if anything came in from my teammates, and if the pull hit a conflict, stop and walk me through it.

**ובסוף כל שלב**, ה-Prompt שבנקודת ה-Commit של אותו שלב עושה commit **ו-push** יחד.
הדביקו אותו כמו שהוא, ואל תעצרו באמצע.

> **בקבוצה, ברירת המחדל בשיעור היא שחבר אחד מקליד.** במקרה כזה רק המחשב שלו עושה
> commit ו-push במהלך השיעור, ושאר החברים עושים `pull` פעם אחת בסוף. זה הרבה פחות
> כאב ראש מארבעה אנשים שדוחפים לאותו ענף באותו זמן. ראו את השקף "עבודה בקבוצה"
> ואת [`GIT_GROUP_WORKFLOW`](./GIT_GROUP_WORKFLOW.md).

---

## שלב 0: יצירת תיקיית הפרויקט

**מה השלב הזה עושה:** מכין את מקום העבודה. Claude Code קורא וכותב קבצים בתיקייה
**שפתחתם ב-VSCode**, לא בתיקייה שבה הקבצים "אמורים" להיות. אם תפתחו את התיקייה
הלא נכונה, כל שאר השיעור יעבוד על הקבצים הלא נכונים.

**בסיום השלב יהיה לכם:** תיקייה ריקה עם תת-תיקיית `docs`, פתוחה ב-VSCode.

**זמן צפוי:** 2 דקות.

**בצעו את זה לפני שאתם פותחים את VSCode.** דילוג על השלב הזה הוא טעות ההקמה הנפוצה ביותר.

1. **צרו תיקייה ריקה** במחשב, למשל `C:\projects\sad-groupname`. היא חייבת להיות
   **ריקה לחלוטין**. אל תשתמשו בתיקייה שכבר יש בה קבצים, ואל תשתמשו בתיקיית פרויקט
   הדוגמה המשוכפל.

> **איפה למקם את התיקייה (חשוב):**
>
> - **מומלץ:** נתיב קצר ופשוט ישירות על כונן `C:`, למשל `C:\projects\sad-groupname`.
>   אם התיקייה `C:\projects` לא קיימת, צרו אותה.
> - **הימנעו משולחן העבודה ומתיקיית Documents.** במחשבים רבים הן מסונכרנות ל-OneDrive,
>   וזה גורם לקבצים להינעל באמצע בנייה, ל-Visual Studio להתנהג מוזר, ולנתיבים להיות ארוכים מדי.
> - **הימנעו מאותיות עבריות בנתיב.** נתיב כמו `C:\משתמשים\פרויקטים\sad` שובר חלק מכלי
>   הפיתוח (MSBuild,‏ .NET, וכלי שורת פקודה). זה נכון גם לשם המשתמש שלכם ב-Windows:
>   אם הוא בעברית, זו סיבה נוספת לא לעבוד מתוך תיקיית הבית.
> - **הימנעו מרווחים בשם התיקייה.** השתמשו במקף במקום: `sad-groupname` ולא `sad groupname`.
>
> בקיצור: `C:\projects\sad-groupname`, באנגלית, בלי רווחים, בלי OneDrive.
2. **צרו בתוכה תת-תיקייה ריקה בשם `docs`**. השאירו אותה ריקה בינתיים.
3. **פתחו VSCode ‏←‏ File ‏←‏ Open Folder** ‏←‏ נווטו לתיקיית `sad-groupname` שלכם ופתחו אותה.

‏"workspace" ב-VSCode וב-Claude Code פירושו התיקייה שפתחתם. כשהמדריך הזה אומר "תיקיית הפרויקט שלכם" או "פתחו את Claude Code בתיקיית הפרויקט", הכוונה לתיקייה הריקה `sad-groupname`. Claude קורא קבצים מהתיקייה הזו. אם פתחתם את התיקייה הלא נכונה, הוא יקרא את הקבצים הלא נכונים.

---

## שלב 1: הקמת הפרויקט

**מה השלב הזה עושה:** מחבר את שלושת מקורות המידע ש-Claude יעבוד מולם לאורך השיעור:
המסמכים שלכם (`docs/`), פרויקט הדוגמה של הקורס (`cloned/`), ובסיס הנתונים (דרך ה-MCP).
עד עכשיו Claude ידע לכתוב קוד; מכאן והלאה הוא גם יכול **להריץ SQL בעצמו**.

**בסיום השלב יהיה לכם:** תיקיית פרויקט עם המסמכים והדוגמה, `.gitignore`, ו-Claude
שמצליח להריץ `SELECT @@VERSION` מול בסיס הנתונים שלכם.

**זמן צפוי:** 15–20 דקות. הגדרת ה-MCP היא החלק שהכי נוטה להשתבש, אל תיבהלו.

☁️ **במסלול Azure, קראו קודם את אזהרת הרשת בסעיף 5.** רשת האוניברסיטה חוסמת את הפורט ש-Azure SQL משתמש בו, וזה מתחזה לתקלת התקנה.

1. **ודאו שאתם בתיקייה שיצרתם בשלב 0**: היא פתוחה ב-VSCode והיא עדיין ריקה למעט תת-התיקייה `docs`. זו תיקיית העבודה שלכם: היא אינה פרויקט הדוגמה.
2. **הכניסו את קובץ ה-PDF של חלק ב׳ ל-`docs/`** (`PartB_GroupNN.pdf`). **רק אותו:** המסמך מצטבר וכולל את חלק א׳ המתוקן (דרישות, מילון נתונים, חוקים עסקיים, Use Cases) ואת תרשים המחלקות. אל תוסיפו את חלק א׳ בנפרד: הוא גרסה ישנה יותר של אותו תוכן.
3. **שכפלו את פרויקט הדוגמה של הקורס לתוך `cloned/`** על ידי בקשה מ-Claude Code:

   > Run this git command to clone the SAD sample project into a subfolder of this project: `git clone https://github.com/dcodish/SAD-sample-project.git cloned`

   (אל תריצו את פקודת git ישירות בטרמינל: ייתכן ש-git לא נמצא ב-PATH של הטרמינל, ותקבלו שגיאת "command not found". בקשה מ-Claude פותרת את זה אוטומטית.)

   קוד ה-C# לעיון נמצא אז ב-`cloned/example_project/`, והמוסכמות המשותפות ב-`cloned/PATTERNS.md`.

4. **הוסיפו `.gitignore`**. בקשו מ-Claude:

   > Create a `.gitignore` file at the root of this project with two entries: `cloned/` and `.mcp.json`

   ‏`cloned/` מונע מפרויקט הדוגמה להיכנס ל-repository של הקבוצה. `.mcp.json` מכיל פרטי גישה לבסיס הנתונים: לעולם אל תעלו אותו.

5. **התקינו את שרת ה-MSSQL MCP** כדי ש-Claude Code יוכל לתקשר עם בסיס הנתונים של הקבוצה ב-Azure SQL.

   דרישת קדם: בסיס הנתונים של הקבוצה חייב כבר להתקיים (הוקם ב-`PREREQS` חלק ג׳ לפני השיעור).

   **☁️ מסלול Azure:** ה-Prompt שלמטה מתאים לכם כמו שהוא. דרושים ארבעת ערכי החיבור:
   שרת, שם בסיס הנתונים, שם משתמש וסיסמה.

   > **⚠️ ☁️ אם אתם ברשת של האוניברסיטה, קראו את זה לפני שאתם מדביקים.**
   >
   > ‏Azure SQL מאזין **רק בפורט 1433**, ורשת הסטודנטים של האוניברסיטה חוסמת אותו
   > ליציאה. התוצאה מבלבלת: ההתקנה מצליחה, השרת עולה, הכלים מופיעים, וכל שאילתה
   > נתקעת בטיים-אאוט. זו הייתה התקלה הנפוצה ביותר בשיעור הקודם, וכמה קבוצות בזבזו
   > עליה זמן יקר בניסיון להחליף את שרת ה-MCP. **החלפת השרת לא תעזור: הבעיה היא הרשת.**
   >
   > **הפתרון: חברו את המחשב לשיתוף האינטרנט (hotspot) של הטלפון.** מספיק שהמחשב
   > שמריץ את Claude יהיה על ה-hotspot.
   >
   > ה-Prompt שלמטה בודק את זה בעצמו (סעיף 2) ועוצר אם הפורט חסום. לבדיקה ידנית:
   > `Test-NetConnection <servername>.database.windows.net -Port 1433`, ומחפשים
   > ‏`TcpTestSucceeded : True`. אם גם SSMS לא מתחבר מאותה רשת, זה סופית הרשת.
   >
   > **מסלול מקומי לא מושפע**: החיבור שלכם הוא ל-`localhost` ולא יוצא לאינטרנט.

   **💻 מסלול מקומי:** השתמשו ב-Prompt שלמטה, עם שני שינויים בלבד:
   בסעיף 2 בקשו מ-Claude **לאתר את ה-Instance בעצמו** (לא לשאול אתכם לשם),
   ובסעיף 3 החליפו את קטע ה-`env` בזה:

   ```json
   "env": {
     "MSSQL_SERVER": "localhost",
     "MSSQL_PORT": "14330",
     "MSSQL_DATABASE": "master",
     "MSSQL_WINDOWS_AUTH": "true",
     "MSSQL_ENCRYPT": "false"
   }
   ```

   שימו לב: `MSSQL_SERVER` הוא `localhost` בלבד (בלי `\SQLEXPRESS`, כי pymssql לא מפענח
   שמות Instance), הפורט נפרד, ואין `MSSQL_USER`/`MSSQL_PASSWORD` כי משתמשים באימות Windows.
   שאר השלבים, כולל תיקון שני הבאגים, זהים לחלוטין.

   **דף ה-Prompts (`PROMPTS_CHEATSHEET`) מכיל את שני ה-Prompts במלואם**, מוכנים להעתקה,
   אם אתם מעדיפים לא לערוך ידנית.

   פתחו את Claude Code בתיקיית הפרויקט והדביקו את ה-Prompt הבא:

   > Set up the MSSQL MCP server for this project so you can talk to our Azure SQL database. Follow every step.
   >
   > 1. **Install `uv` if missing.** Run `uvx --version`. If not found, run `winget install astral-sh.uv`. Note: after install, `uvx` will NOT be on this session's PATH (Windows only refreshes PATH for new processes). In step 3 you will write the **absolute path** to `uvx.exe` into `.mcp.json`. Find it with: run this. It checks every place uv installs to, because the location varies by uv version:
>    ```powershell
>    $uvx = (Get-Command uvx -EA SilentlyContinue).Source
>    if (-not $uvx) { $uvx = @("$env:USERPROFILE\.local\bin\uvx.exe","$env:LOCALAPPDATA\Microsoft\WinGet\Links\uvx.exe","$env:LOCALAPPDATA\Programs\uv\uvx.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1 }
>    if (-not $uvx) { $uvx = Get-ChildItem "$env:USERPROFILE\.local","$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Filter uvx.exe -Recurse -EA SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName }
>    $uvx
>    ```
>    Do not search only under `WinGet\Packages`; recent uv versions install to `%USERPROFILE%\.local\bin` and that search finds nothing.
   >
> **Use exactly this MCP server; do not substitute a different one.** The package is `microsoft_sql_server_mcp` version `0.1.0`, and it MUST run with `mcp==1.30.0`. Without that pin, uv resolves mcp 2.x and the server dies on startup with `AttributeError: 'Server' object has no attribute 'list_resources'`. Do NOT pin `pymssql`; let it resolve on its own, or you get `ModuleNotFoundError: pymssql._pymssql`. If this server still fails after you have followed every step, STOP and tell me. Don't silently swap in a different server mid-task. We have a separate prompt for finding a replacement, and I'll paste it.
>
   > 2. **Ask me for the Azure SQL connection details**: server name (ends in .database.windows.net), database name, SQL username, and SQL password. Don't guess.
   >
   >    Then, before you install anything else, **check that this network can actually reach that server**: run `Test-NetConnection <server>.database.windows.net -Port 1433`. If `TcpTestSucceeded` comes back False, STOP immediately and tell me this: my network is blocking outbound port 1433 (the university student network does), and no MSSQL MCP server of any kind will be able to connect until that changes. Tell me to connect this laptop to my phone's hotspot and then type **continue**. Do not carry on with the setup, and do not go looking for a different MCP server: this is a network problem, not a package problem.
   >
   > 3. **Create `.mcp.json` at the project root** with this shape (fill in the absolute uvx path and the connection details you just asked me for):
   >    ```json
   >    {
   >      "mcpServers": {
   >        "mssql": {
   >          "command": "<ABSOLUTE_PATH_TO_uvx.exe>",
   >          "args": ["--from", "microsoft_sql_server_mcp==0.1.0", "--with", "mcp==1.30.0", "mssql_mcp_server"],
   >          "env": {
   >            "MSSQL_SERVER": "<server>.database.windows.net",
   >            "MSSQL_PORT": "1433",
   >            "MSSQL_DATABASE": "<database>",
   >            "MSSQL_USER": "<username>",
   >            "MSSQL_PASSWORD": "<password>",
   >            "MSSQL_ENCRYPT": "true"
   >          }
   >        }
   >      }
   >    }
   >    ```
   >
   > 4. **Patch two known bugs in the cached package.** First, run the server once to trigger the install: `& "<uvx path>" --from "microsoft_sql_server_mcp==0.1.0" --with "mcp==1.30.0" mssql_mcp_server --help` (it will fail with a config error; that's fine, the install succeeded). Then locate the cached `server.py`:
   >    ```powershell
   >    Get-ChildItem -Path "$env:LOCALAPPDATA\uv\cache\archive-v0" -Filter "server.py" -Recurse | Where-Object { $_.FullName -like "*mssql_mcp_server*" } | Select-Object -ExpandProperty FullName
   >    ```
   >    Apply two edits:
   >    - **Bug A: wrong kwarg name.** Find the block that sets `config["encrypt"] = encrypt_str.lower() == "true"` and replace it with:
   >      ```python
   >      if encrypt_str.lower() == "true":
   >          config["encryption"] = "request"
   >      ```
   >    - **Bug B: DDL fails inside an implicit transaction.** The file has **three** `conn = pymssql.connect(**config)` lines. After **each** of them insert `conn.autocommit(True)` **at exactly the same indentation as the `conn = ...` line it follows** (they sit at 8 spaces, inside a `try:`). Getting the indentation wrong gives an `IndentationError` and the server will not start at all. Afterwards, verify the file still parses.
   >
   > 5. **Add `.mcp.json` to `.gitignore`**: it contains your database credentials.
   >
   > 6. **Tell me to restart Claude Code**, then stop and wait.
   >
   > 7. After the restart I will type **continue** in this same chat. When I do: list your available MCP tools, confirm `mssql.execute_sql` is present, run `SELECT @@VERSION` and `SELECT DB_NAME()`, and show me the results. If the tools are missing, check that `.mcp.json` is at the project root and that its JSON is valid.

   **עכשיו מפעילים מחדש את Claude Code** (סגירה ופתיחה של VSCode).

   ‏VSCode פותח מחדש את השיחה האחרונה, כך שכל ההקשר נשמר. פשוט כתבו בה:

   > continue

   ‏Claude ימשיך מהנקודה שבה עצר ויאמת את החיבור.

   > **אם השיחה לא נפתחה מחדש** (למשל פתחתם תיקייה אחרת), הדביקו במקום זאת:
   > *"I just set up the MSSQL MCP server in `.mcp.json` and restarted. List your MCP tools, confirm `mssql.execute_sql` is present, then run `SELECT @@VERSION` and `SELECT DB_NAME()`."*

   אם משהו נכשל בדרך, טבלת פתרון התקלות ב-[`MCP_SETUP`](./MCP_SETUP.md) מכסה את הבעיות הנפוצות.

   **ואם עברתם על כל השלבים והשרת עדיין לא עולה** (ובדיקת פורט 1433 חזרה תקינה),
   אל תתחילו לחפש שרתים אחרים בעצמכם. יש Prompt מוכן שנותן ל-Claude למצוא ולהתקין
   חלופה, עם קריטריון קבלה ברור: הוא חייב להוכיח שהוא מריץ `CREATE TABLE`
   ו-`CREATE PROCEDURE` לפני שממשיכים, כי רוב שרתי ה-MSSQL MCP יודעים רק לקרוא
   ולעדכן נתונים, ובשלב 4 זה חסר תועלת. ה-Prompt נמצא ב-`PROMPTS_CHEATSHEET`
   (סעיף "אם ה-MCP לא עולה") ובאפשרות 2 ב-[`MCP_SETUP`](./MCP_SETUP.md).

   **ואם גם זה לא עבד, אתם לא תקועים.** ממשיכים דרך SSMS: Claude כותב את ה-SQL לקובץ,
   אתם מריצים אותו ומדביקים לו את השגיאות. כל שאר השיעור זהה. ראו אפשרות 4 ב-`MCP_SETUP`.

**נקודת Commit:** ברגע ששלב 1 הושלם, הדביקו את זה (הוא עושה commit **ו-push** יחד):

> Initialize a git repository here if there isn't one, and make the first commit with `.gitignore` and everything created so far. Then push it to our group repo on GitHub: check whether a remote named `origin` is already set with `git remote -v`, and if it isn't, ask me for our repo URL and add it with `git remote add origin <url>`. Then run `git push -u origin main`. Before you push, confirm out loud that `.mcp.json` is listed in `.gitignore` and is NOT among the files being committed; it has our database password in it. Finish by showing me `git log --oneline` and `git status`.

‏Claude יבצע את הכול ויעצור אם ה-push נדחה. אם עוד לא הקמתם repository לקבוצה,
עשו את זה עכשיו לפי [`GIT_GROUP_WORKFLOW`](./GIT_GROUP_WORKFLOW.md): זה שלוש דקות,
וזה מה שמאפשר לשאר הקבוצה לעבוד על אותו קוד.

**התחילו Session חדש לפני השלב הבא.** שלב 1 מייצר הרבה פלט של התקנות ותיקוני באגים, הקשר שלא תצטרכו שוב.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> **שימו לב:** `CLAUDE.md` עדיין לא קיים בשלב הזה, ולכן השיחה החדשה מתחילה בלי הקשר.
> הדביקו בה את ה-Prompt מהסעיף **"פתיחת Session חדש באמצע השיעור"** בתחילת המסמך.

בסיום שלב 1 התיקייה שלכם נראית כך:
```
sad-<group>/
├── .gitignore
├── .mcp.json                  ← gitignored, has DB connection
├── docs/
│   └── PartB_GroupNN.pdf      ← includes the corrected Part A
└── cloned/                    ← cloned sample, git-ignored
    ├── PATTERNS.md            ← shared architecture conventions (you'll inherit these)
    ├── CLAUDE.md              ← sample-specific notes (read for reference)
    └── example_project/       ← the actual C# reference code
```

שני הקבצים המרכזיים בתוך פרויקט הדוגמה המשוכפל:

- **`PATTERNS.md`**: תבנית הישות, ניווט בין מסכים, מוסכמות שפה, "התחברות אינה Use Case" ועוד. כל פרויקט סטודנטים יורש את הקובץ הזה כלשונו.
- **`CLAUDE.md`**: מהו פרויקט ניהול ההזמנות לדוגמה, מפת המסמכים שלו והישויות שלו. קראו לצורך התמצאות; **אל תעתיקו** אותו: ה-`CLAUDE.md` שלכם מתאר את *התחום שלכם*.

---

## שלב 2: חילוץ הניתוח שלכם ל-Markdown מובנה

**מה השלב הזה עושה ולמה:** Claude עובד הרבה יותר טוב כשהניתוח שלכם נמצא ב-markdown מובנה מאשר בקובצי PDF. השלב הזה ממיר את המסמכים שלכם לפורמט ש-Claude יקרא לאורך כל שאר הפרויקט. הוא גם מאלץ אתכם לבדוק את הניתוח שלכם ולאתר פערים וסתירות: עדיף לגלות בעיות עכשיו מאשר אחרי שכתבתם קוד לפיהן.

**לפני שמתחילים:** שלב 2.0 למטה בודק בשלוש דקות שה-PDF תקין. בלעדיו השלב הזה יכול לקחת שעה וחצי. את שלושת ה-Prompts של החילוץ מריצים בכיתה, לפני שלב 3.

**מה יש לכם בשלב הזה:** מסמך אחד, חלק ב׳, שכולל הכול: חלק א׳ המתוקן (סעיפים 1 עד 6: ניתוח ארגוני, BPMN, מילון נתונים, דרישות, חוקים עסקיים, סיפורי משתמש, Use Cases ומטריצה) ותרשים המחלקות (סעיף 7). **תרשימי מצבים עדיין אין, וזה תקין**: הם חלק מחלק ג׳, ומוסיפים אותם בשלב 7.0.

**המסמך מתאר את המערכת כולה**: כל הישויות, כל החוקים וכל התרחישים. מחלצים את הכול, לא מדגם. החילוץ גם חושף מקומות שבהם הניתוח שלכם מעורפל, סותר את עצמו או חסר.

**שפה:** המסמך בעברית, ותרשים המחלקות באנגלית. זה תקין. אין צורך לתרגם דבר, וה-Prompts אומרים זאת ל-Claude. אם הוא שואל בכל זאת אם לתרגם, התשובה היא לא.

### מבנה היעד

אלה הקבצים ש-Claude ייצור:

```
docs/
├── 00-requirements.md             ← Proposed system, functional requirements, NFRs.
├── 00a-data-dictionary.md         ← Every entity and its fields.
├── 00b-business-rules.md          ← Every business rule (BR-n).
├── 00c-user-stories.md            ← User stories and acceptance criteria. (third prompt)
├── 00e-use-cases.md               ← Actors, all use cases, full specs, FR-to-UC matrix.
├── design/
│   └── class-diagram.md           ← Classes, attributes, enumerations, relationships.
└── org-analysis/                  ← Goals and background. (third prompt)
    ├── 01-organization.md
    ├── 02-interviews.md
    ├── 03-problems.md
    └── 04-business-processes.md
```

הקבצים נשארים בשפה של המסמך שלכם. בפרויקט הדוגמה חלק מהם באנגלית, ואין צורך לחקות את זה.

השאירו את ה-PDF ב-`docs/`: הוא נשאר המסמך המקורי, והוא מכיל את התרשימים ואת המסכים.

> **על הדיאגרמות:** תרשימי ה-Use Case ותרשים המחלקות נמצאים כתמונות בתוך ה-PDF של חלק ב׳,
> ו-Claude יודע לקרוא תמונות. **אתם לא אמורים להעלות שום קובץ נוסף.**
>
> **תרשימי מצבים עדיין אין, וזה תקין:** הם חלק מחלק ג׳. כשיהיו מוכנים (אחד או שניים), מוסיפים
> אותם בשלב 7.0.
>
> אם Claude מדווח שהוא לא מצליח לקרוא תרשים (רזולוציה נמוכה, חיתוך, סריקה מטושטשת), הוא אמור
> **לעצור ולבקש**, ולא לנחש. תנו לו את אותו תרשים בדרך אחרת: קובץ ה-`.xmi` שהגשתם, ייצוא
> **PNG/SVG/HTML**, או קובץ ה-**Visual Paradigm**.
>
> **מה שאסור:** לתת ל-Claude "להשלים" תרשים שהוא לא הצליח לקרוא. ישות מומצאת בשלב הזה
> מתגלגלת ל-`CLAUDE.md`, משם לסכמת בסיס הנתונים, ומשם לקוד.

### שלב 2.0: בדקו את ה-PDF לפני שמחלצים (3 דקות)

**אל תדלגו.** בשיעור הראשון קבוצה אחת בילתה **שעה וחצי** בשלב 2 במקום 20 דקות, ובדרך
שרפה חלק גדול ממכסת הטוקנים שלה. הסיבה לא הייתה הניתוח שלהם אלא הקובץ: ל-PDF שלהם
לא הייתה **שכבת טקסט**.

שני קובצי PDF יכולים להיראות זהים לחלוטין על המסך ולהתנהג הפוך לגמרי:

| | איך נוצר | מה Claude עושה איתו |
|---|---|---|
| **PDF עם שכבת טקסט** | ייצוא מ-Word, מ-Google Docs או מ-Visual Paradigm | קורא את הטקסט ישירות (שניות) |
| **PDF שהוא תמונות בלבד** | סריקה, צילום מהטלפון, "הדפסה" לתמונה | **מסתכל על כל עמוד כתמונה**, אחד-אחד (דקות לעמוד, והרבה טוקנים) |

**הבדיקה הידנית, עשר שניות:** פתחו את ה-PDF ונסו לסמן שורת טקסט עם העכבר, או חפשו
בו מילה ב-`Ctrl+F`. אם אי אפשר, זה PDF של תמונות.

**הבדיקה האמיתית: תנו ל-Claude להריץ אותה.** הדביקו:

> Before extracting anything, check the PDFs we're about to work from. Run this from the project root:
>
> `uv run --with pymupdf cloned/scripts/check_pdfs.py docs`
>
> (If `uv` isn't found on PATH, use the absolute path: it sits next to the `uvx.exe` whose path is recorded as `command` in our `.mcp.json`: same folder, `uv.exe`.)
>
> Show me the table it prints, then tell me two things:
>
> 1. Whether any PDF came back as `NO TEXT LAYER` or `MOSTLY IMAGES`. If any did, STOP there; do not start extracting. Tell me which file, and that I need to re-export it from the original Word or Visual Paradigm file before we continue.
> 2. Where each part of our document starts. It is one long document (often 150 to 200 pages) with numbered sections: 1 current state, 2 BPMN, 3 requirements (3.1 data dictionary, 3.2 functional, 3.3 business rules, 3.4 non-functional), 4 user stories, 5 use cases, 6 traceability matrix, 7 class diagram. Start from the table of contents, confirm the page numbers by searching the `.txt` for the headings, do not read it end to end, and save the result as `docs/_extracted/section-map.md`: section, first page, last page. Add the list of pages the script flagged as having little or no text. Those are mostly screens, scans and diagrams; do not open them now.
>
> The script also wrote a `.txt` of each PDF's text into `docs/_extracted/`. Read the first 20 lines of one of them and tell me whether the Hebrew looks intact: words spelled normally, not letter-by-letter garbage. Numbers and parentheses landing in odd places inside a Hebrew line is normal and fine.

**מה הסקריפט עושה:** סופר לכל PDF כמה עמודים יש בו וכמה מהם מכילים טקסט אמיתי,
מוציא את הטקסט לקובץ `.txt` אחד לכל PDF תחת `docs/_extracted/`, ומצביע על העמודים
שאין בהם טקסט (תרשימים, מסכים וסריקות). אחר כך Claude רושם ב-`section-map.md` באיזה עמוד
מתחיל כל סעיף, כדי שכל Prompt בהמשך יקרא רק את העמודים שהוא צריך. הסקריפט מגיע עם פרויקט הדוגמה
ששכפלתם בשלב 1, ולכן הוא כבר אצלכם ב-`cloned/scripts/check_pdfs.py`.

**אם קובץ נכשל בבדיקה**, יש שלוש דרכים לתקן, לפי סדר העדיפות:

1. **ייצאו מחדש מהמקור.** ‏Word: ‏File ‏←‏ **Save As** ‏←‏ `PDF`. ‏Visual Paradigm: ‏Project ‏←‏ Export ‏←‏ PDF. (‏`Print` ‏←‏ "Microsoft Print to PDF" לפעמים מייצר עמודי תמונה. העדיפו Save As.)
2. **תנו ל-Claude את ה-`.docx` עצמו.** העתיקו את קובץ ה-Word ל-`docs/`: ‏Claude קורא אותו ישירות, וזה אפילו עדיף על PDF.
3. **רק אם אין מקור**, המשיכו עם ה-PDF כמו שהוא, אבל דעו שהשלב ייקח הרבה יותר זמן.

> **הדיאגרמות הן חריג מכוון.** תרשים המחלקות ותרשימי ה-UC הם תמונות בתוך ה-PDF, וזה בסדר
> גמור: הם מעט עמודים, ו-Claude פותח רק אותם. מה שחייב להיות טקסט אמיתי הוא גוף המסמך:
> הדרישות, מילון הנתונים, החוקים העסקיים ומפרטי ה-UC.

**נקודת Commit:** אין. קובצי `docs/_extracted/` הם קובצי עבודה בלבד. אפשר למחוק אותם
בסוף שלב 2. אם אתם רוצים שלא ייכנסו ל-git, בקשו מ-Claude להוסיף שורה `docs/_extracted/`
ל-`.gitignore`.

### שלב 2.1: החילוץ, בשלושה חלקים

המסמך גדול (ברוב הקבוצות 130 עד 240 עמודים), ולכן החילוץ מחולק לשלושה Prompts. **הריצו `/clear` בין אחד לשני**: כל אחד קורא מהקבצים את מה שהוא צריך.

| Prompt | מה נוצר | מתי |
|---|---|---|
| **א׳** | דרישות, מילון נתונים, חוקים עסקיים, תרשים המחלקות | בכיתה, ראשון |
| **ב׳** | תרחישי ה-Use Case ומטריצת הקישור | בכיתה, לפני שלב 3 |
| **ג׳** | מטרות ורקע: ארגון, ראיונות, בעיות, תהליכים, סיפורי משתמש ותנאי הקבלה שלהם | בכיתה, לפני שלב 3 |

**למה גם הרקע?** הבעיות, המטרות והתהליכים אומרים ל-Claude מה המערכת צריכה להשיג, ותנאי הקבלה של סיפורי המשתמש אומרים מתי פעולה נחשבת תקינה. שלב 3 ושלב 5.4 קוראים אותם. **ממשיכים לשלב 3 רק אחרי שלושת ה-Prompts.**

#### Prompt א׳: מה שממנו בונים

> Extract the parts of our project document that the system will be built from into structured markdown files. The only source is our Part B document in `docs/` (`PartB_GroupNN.pdf`). It is cumulative: sections 1 to 6 are our corrected analysis (Part A) and section 7 is the class diagram. If an older Part A file is also in `docs/`, ignore it.
>
> Create these four files now. Use cases, user stories and the organization background come in later prompts.
>
> - `docs/00-requirements.md`: the proposed system and its scope (section 1.5), **all** functional requirements (3.2: each general requirement with its type, actor and MoSCoW priority, and all its detailed requirements), all non-functional requirements with their measures (3.4), and the open questions (3.5).
> - `docs/00a-data-dictionary.md`: the data dictionary (3.1). **Every entity**, who owns the data (our system or an external one), and its full field table: field, values/format, required, unique, notes.
> - `docs/00b-business-rules.md`: the business rules catalogue (3.3). **Every rule** with its ID, text, source, owner and the requirements that enforce it.
> - `docs/design/class-diagram.md`: section 7. **Look at the class diagram image and transcribe the model from it**: every class with its attributes and data types, every enumeration with its values, every relationship with the multiplicity on both ends, association classes, compositions and inheritance. Then, from the text of section 7: the explanations, the assumptions, and the table of entities that are not represented in the diagram. If the diagram is split into several diagrams by area, merge them into one model and list each class once. Methods are not required at this stage: transcribe them if they appear, and do not report them as missing.
>
> **How to read the source.** Step 2.0 extracted the text into `docs/_extracted/*.txt` (every page starts with `===== page N =====`) and listed where each section starts in `docs/_extracted/section-map.md`. Read only the page ranges you need from the `.txt`. Do not read the whole document and do not page through the PDF. If a `.docx` of the same document is in `docs/`, prefer it for tables. Where an extracted table or line is scrambled, open that one page in the PDF; the PDF is the source of truth. Punctuation that the text extraction moved or split (`FR-` and `10` on separate lines) should be put back in place; that is not a change of wording.
>
> **Finding the class diagram:** open the PDF pages of section 7 and look at them, even if step 2.0 did not flag them; some diagrams contain selectable text and are not flagged. If the names are too small to read, render the page larger with `uv run --with pymupdf cloned/scripts/check_pdfs.py docs/PartB_GroupNN.pdf --render PAGE --dpi 300` (`PAGE` is the PDF page number, or several separated by commas) and look at the PNG.
>
> Rules:
>
> - The document describes the **whole system**. Extract every item, never a sample or a subset.
> - Finish and save one file before starting the next, and write long files in parts, so that nothing is lost if we have to continue in a new session.
> - Keep our wording and our IDs (`FR-n` is a general requirement and `FR-n.m` a detailed one; `BR-n`, `NFR-n`). Do not paraphrase, renumber, summarize or invent.
> - **Language: our document is in Hebrew with some English (the class diagram, class names, IDs such as `FR-3`). That is intentional.** Hebrew text stays in Hebrew and English names stay in English, in every file. Do not translate, do not produce a second version in another language, and do not ask me about language.
> - **We do not have a state diagram yet, and that is expected**: it is part of Part C. Do not look for one, do not create a file for it, and do not list it as missing.
> - Do not redraw the diagram as ASCII art.
> - **If you genuinely cannot read the diagram**, stop on that file. Do not guess and do not fill it in from the dictionary. Tell me what you cannot read, and I will give you the same diagram as an `.xmi`, PNG/SVG or HTML export, or the Visual Paradigm file.
> - Do not ask me about scope or language; both are settled above. Ask only if something truly blocks you.
>
> At the end of `docs/design/class-diagram.md` add a table named "Dictionary vs. class diagram": the entity's name in the dictionary, the class name in the diagram, and every mismatch between them (a field that exists in only one of them, a different type, different enumeration values). Only list the mismatches; do not fix them.
>
> When you finish, report counts: entities and fields in the dictionary, general and detailed functional requirements, business rules, non-functional requirements, classes, enumerations, relationships. Check them against the document by searching the `.txt` for the IDs, and tell me about any ID that is in the document and not in your files.

#### Prompt ב׳: תרחישי ה-Use Case

הריצו `/clear`, ואז:

> Extract our use cases from section 5 of our Part B document in `docs/`, and the traceability matrix from section 6, into `docs/00e-use-cases.md`.
>
> The file contains:
>
> 1. The actors table (5.1).
> 2. A list of **all** the use cases in the use case diagrams (5.2), including the management ones (`Manage X`): name, actors, and every include, extend (with its extension point and condition) and actor generalization. Open the diagram pages in the PDF and look at them; do not rely on the text alone.
> 3. One section per specified use case (5.3), **all of them**: number, name, actors, pre-conditions, post-conditions, main flow, alternates, exceptions and scenarios. Keep our step numbering exactly (`2.1`, `3.1.2a`). A `Manage X` use case has a scenario for each operation (add, view, update, delete); keep them all. After each use case add a line `Implementation Notes: TODO`; do not invent implementation details.
> 4. For each use case, the PDF page numbers of its screens (5.4). Do not open or describe the screens now; we will need them when we build the UI.
> 5. The matrix (6) as a list: each `FR-n` and the use cases that cover it. Text extraction usually loses the check marks of a matrix, so read these pages as images in the PDF.
>
> **How to read the source.** Step 2.0 extracted the text into `docs/_extracted/*.txt` (every page starts with `===== page N =====`) and listed where each section starts in `docs/_extracted/section-map.md`. Read only the page ranges you need from the `.txt`. Do not read the whole document and do not page through the PDF. If a `.docx` of the same document is in `docs/`, prefer it for tables. Where an extracted table or line is scrambled, open that one page in the PDF; the PDF is the source of truth. Punctuation that the text extraction moved or split (`FR-` and `10` on separate lines) should be put back in place; that is not a change of wording.
>
> Rules:
>
> - There are many use cases, so work in batches of about five and write to the file after each batch. If we have to continue in a new session, continue from the last use case already in the file.
> - Keep our wording. Do not paraphrase, shorten or invent.
> - **Language: our document is in Hebrew with some English (the class diagram, class names, IDs such as `FR-3`). That is intentional.** Hebrew text stays in Hebrew and English names stay in English, in every file. Do not translate, do not produce a second version in another language, and do not ask me about language.
> - We do not have a state diagram yet, and that is expected. Do not look for one.
>
> When you finish, report how many use cases appear in the diagrams and how many have a full specification, and list any use case that appears in only one of the two, and any `FR-n` that no use case covers.

#### Prompt ג׳: המטרות והרקע

הריצו `/clear`, ואז:

> Extract the background sections of our Part B document in `docs/` into structured markdown files:
>
> - `docs/org-analysis/01-organization.md`: the organization and its current information systems (1.1).
> - `docs/org-analysis/02-interviews.md`: the research appendices (1.6): interviews, questionnaires, observations. For scanned pages and screenshots, record the page number and a one-line title; do not transcribe them.
> - `docs/org-analysis/03-problems.md`: the problems table (1.3) and the business problem statement (1.4).
> - `docs/org-analysis/04-business-processes.md`: the business processes (1.2), and for each BPMN diagram (2) its title, its page number and any text we wrote about it.
> - `docs/00c-user-stories.md`: all the user stories (4) with their acceptance criteria and priorities, and the two traceability tables.
>
> **How to read the source.** Step 2.0 extracted the text into `docs/_extracted/*.txt` (every page starts with `===== page N =====`) and listed where each section starts in `docs/_extracted/section-map.md`. Read only the page ranges you need from the `.txt`. Do not read the whole document and do not page through the PDF. If a `.docx` of the same document is in `docs/`, prefer it for tables. Where an extracted table or line is scrambled, open that one page in the PDF; the PDF is the source of truth. Punctuation that the text extraction moved or split (`FR-` and `10` on separate lines) should be put back in place; that is not a change of wording.
>
> Rules:
>
> - Keep our wording and our IDs. Do not paraphrase, summarize or invent.
> - **Language: our document is in Hebrew with some English (the class diagram, class names, IDs such as `FR-3`). That is intentional.** Hebrew text stays in Hebrew and English names stay in English, in every file. Do not translate, do not produce a second version in another language, and do not ask me about language.
>
> When you finish, report how many problems, processes and user stories you extracted.

### שלב 2.2: בדקו כל קובץ שחולץ. השלב הזה הוא חובה.

**אל תדלגו על זה ואל תעברו לשלב 3 עד שכל קובץ אומת.** כל שגיאה שתעברו עליה כאן תצטבר לתוך ה-`CLAUDE.md` שלכם, ומשם לתוך הקוד.

פתחו כל קובץ שנוצר זה לצד זה עם החלק המתאים ב-PDF ובדקו:

- **ספירות.** מספר הדרישות (`FR`), החוקים העסקיים (`BR`), הדרישות הלא-פונקציונליות (`NFR`), הישויות במילון, ה-Use Cases והמחלקות. Claude מדווח ספירות בסוף כל Prompt: השוו אותן למסמך.
- **מילון הנתונים.** לכל ישות יש את כל השדות שלה, והעמודות "חובה" ו"ייחודי" לא התחלפו ביניהן. סכמת בסיס הנתונים תיבנה מהן.
- **חוקים עסקיים.** כל `BR` קיים, עם המזהה המקורי שלו.
- **טבלאות.** שורות לא התמזגו, לא התפצלו ולא נשמטו. סדר העמודות נשמר. שורת הכותרת לא הפכה לשורת תוכן.
- **ניסוח.** בלי פרפראזות. הניסוח המקורי של הצוות שלכם נשמר.
- **שפה.** עברית נשארה בעברית, ושמות באנגלית נשארו באנגלית. בלי תרגום.
- **מבנה.** הכותרות תואמות להיררכיית החלקים ב-PDF. שום דבר לא מוספר מחדש ולא שינה רמה.
- **מפרטי Use Case.** תנאי קדם, תנאי סיום, זרימה ראשית, חלופות, חריגים וסנריואים: כולם קיימים לכל תרחיש. לכל `Manage X` יש סנריו להוספה, צפייה, עדכון ומחיקה.
- **תרשים המחלקות.** לכל מחלקה יש את התכונות והטיפוסים שלה, לכל קשר יש ריבוי בשני הצדדים, ומחלקות קשר מסומנות ככאלה. שיטות לא נדרשו בחלק ב׳, ואם אין, זה תקין.
- **טבלת אי-ההתאמות** בסוף `class-diagram.md` (מילון מול תרשים). כל שורה בה היא החלטה שלכם. הכריעו, ותקנו גם במסמך הפרויקט.
- **אין תוכן מומצא.** כל דבר ש-Claude כתב ואתם לא מזהים: חשוד. ודאו שהוא מגיע מה-PDF, או בקשו מ-Claude להסיר אותו.

כשאתם מוצאים בעיה, אל תערכו את הקובץ בעצמכם בשלב הזה. התעקשו מול Claude עם הנחיה ספציפית:

> In `docs/00b-business-rules.md` there are [N] rules. The PDF has [M]. Re-read section 3.3 and reconcile.

או, אם אינכם בטוחים:

> In `docs/00-requirements.md` you wrote NFR-7 as [text]. I don't recognize that wording. Re-read the requirements section of the PDF and check whether you paraphrased or invented it.

חזרו על התהליך עד שכל קובץ תואם למקור שלו. אז בצעו לו commit.

### שלב 2.3: מפרטי UC דו-שכבתיים

המפרטים במסמך שלכם התנהגותיים: מה השחקן עושה ומה המערכת עושה, בלי שמות מחלקות או Stored Procedures. ב-`00e-use-cases.md` הם נשארים כך, ואחרי כל תרחיש יש שורת `Implementation Notes: TODO`. ממלאים אותה בהמשך, כשמממשים את התרחיש, ומפרטים בה אילו מחלקות, מתודות ו-Stored Procedures מממשות כל צעד. אל תמלאו אותה עכשיו.

### שלב 2.4: דלגו על מה שלא מתאים

לחלק מהתוכן ב-PDF אין מקום ברור במבנה היעד (בחירת הקבוצה בקשר UC מותאם, צילומי מסך מרשתות חברתיות, טקסט "ערך מוסף" וכו׳). דלגו עליו או שלבו אותו בקובץ הקיים הקרוב ביותר. אל תמציאו מסמכים חדשים ברמה העליונה.

**נקודת Commit:** כששלב 2 הסתיים, בצעו commit לכל קובצי ה-markdown:

> Commit all files in `docs/` (extracted analysis and design in markdown form) with the commit message "Phase 2: extract analysis docs to markdown", then push to our group repo with `git push origin main`. If the push is rejected because a teammate pushed first, run `git pull origin main`, help me resolve any conflict, and push again. Tell me what you did at each step.

עכשיו לכל חברי הצוות יש את הגרסה העדכנית: הם צריכים `git pull` לפני שהם ממשיכים.

**התחילו Session חדש לפני השלב הבא.** שלב 2 קרא חלקים גדולים מהמסמך שלכם לתוך ההקשר. זה החלק הכבד ביותר בשיעור.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> **שימו לב:** `CLAUDE.md` עדיין לא קיים בשלב הזה, ולכן השיחה החדשה מתחילה בלי הקשר.
> הדביקו בה את ה-Prompt מהסעיף **"פתיחת Session חדש באמצע השיעור"** בתחילת המסמך.

---

## שלב 3: יצירת ה-CLAUDE.md של הפרויקט

**מה השלב הזה עושה:** מרכז את כל מה ש-Claude צריך לדעת על הפרויקט שלכם למסמך אחד
שהוא קורא **אוטומטית בכל שיחה חדשה**. זה מה שמאפשר לכם לפתוח Session חדש ולהמשיך
מאיפה שהפסקתם בלי להסביר הכול מחדש.

**בסיום השלב יהיה לכם:** קובץ `CLAUDE.md` שמתאר את התחום שלכם, הישויות, סדר הטעינה,
ה-Use Cases שבהיקף, וההחלטות שהקבוצה קיבלה.

**זמן צפוי:** 20–30 דקות, רובן בדיקה ותיקון, לא כתיבה.

> **זה השלב הכי חשוב בשיעור.** כל Prompt שתיתנו מכאן והלאה מוגבל למה שכתוב בקובץ הזה.
> שגיאה כאן לא מתגלה בקומפילציה: היא פשוט מייצרת קוד שעושה את הדבר הלא נכון.

הקובץ `CLAUDE.md` בשורש הפרויקט הוא הקובץ ש-Claude Code קורא אוטומטית בכל Session. זהו המסמך החשוב ביותר לקבלת תוצרים שימושיים מ-Claude. בנו אותו בקפידה.

### שלב 3.1: פתחו את Claude Code בתיקיית הפרויקט

פתחו את VSCode על תיקיית הפרויקט. התחילו Session חדש של Claude Code.

### שלב 3.2: הדביקו את ה-Prompt הבא

> I have my group's project documents in `docs/`, extracted to markdown: requirements (`00-requirements.md`), data dictionary (`00a-data-dictionary.md`), business rules (`00b-business-rules.md`), use cases (`00e-use-cases.md`), user stories with their acceptance criteria (`00c-user-stories.md`), the class diagram (`design/class-diagram.md`), and the organization, its problems and its processes (`org-analysis/`). If one of these is missing, stop and tell me. The original Part B PDF is there as backup: consult it only when the markdown is unclear.
>
> The folder `cloned/` is the SAD course's sample project. Read `cloned/PATTERNS.md` (shared architecture conventions for all SAD projects) and `cloned/CLAUDE.md` (the sample project, for context only; do not copy its domain content).
>
> Read our documents and produce a `CLAUDE.md` at the root of this folder for my project. Inline the architecture conventions from PATTERNS.md verbatim, then add my project's domain:
>
> - What the system is, the problems it has to solve and the objectives it has to achieve (from `org-analysis/` and the proposed system in `00-requirements.md`), and its actors. Keep it to a few lines: this is what you use to choose between two readings of a requirement.
> - The entities, with the name from the data dictionary next to the English class name from the class diagram, and the load order: an entity comes after every entity it refers to, including references that appear only in the data dictionary. The English names are the ones used in the code and the database.
> - The use cases in scope, each with its actor and the `FR-n` it covers. **The scope is the whole system**: everything except requirements marked `Won't`. Do not choose a subset.
> - Decisions our group has already made, and the mismatches listed in "Dictionary vs. class diagram" that we still have to settle.
> - A document map: which file in `docs/` to read for what. In particular: field formats, required and unique come from the data dictionary; every rule the code enforces comes from the business rules and is referred to by its `BR-n`; what counts as correct behavior comes from the use cases and the acceptance criteria. Do not copy the dictionary, the rules or the use case specs into `CLAUDE.md`: it is loaded in every session and must not grow with them.
> - Language: our documents are in Hebrew with some English names, and stay that way; never translate them. Code and database names are in English, UI text is in Hebrew.
> - Use cases started by time (reminders, expiry, daily checks): their actions run when the application starts, and handle everything that became due since the last start. No timer, background service or scheduled task. This is a decision of the course: write it in `CLAUDE.md` and do not ask me about it. The use cases and the diagrams stay as they are.
> - Systems outside ours, as the course decided: another system of the organization is represented by importing from a file or exporting to a file, and where the document does not give the format, use a CSV file (UTF-8, with a header row) with the fields it mentions. Sending email or SMS is, for now, one method that stands for the sending; the course allows connecting a real service later, but does not require it.
> - A many-to-many relationship that has no class in the diagram: a link table in the database, and a list of objects in the C# class.
> - State diagrams: we do not have them yet. They will be added later as `docs/design/state-diagram-<EntityName>.md`. Until then do not ask about them and do not invent states or transitions.
>
> Ask me clarifying questions before writing if anything in the domain is ambiguous. Do not ask about what is settled above.

### שלב 3.3: ענו על שאלות Claude, ואז תנו לו לכתוב

Claude ישאל שאלות הבהרה לפני שיכתוב את `CLAUDE.md`. זה צפוי ותקין. חלק מהשאלות יהיו על התחום ועל החלטות העיצוב שלכם; ענו עליהן ישירות.

אם שאלה נראית לא קשורה למסמכים שלכם (למשל Claude שואל על משהו שכלל לא מופיע ב-PDF), הפנו אותו מחדש:

> Focus on what's in my docs. If it's not there, skip it or mark it as TODO.

השאלות לוקחות זמן, אבל הן חושפות עמימויות אמיתיות בניתוח שלכם. `CLAUDE.md` שנכתב בלי שאלות הוא בדרך כלל `CLAUDE.md` שניחש את החלקים הקשים.

### שלב 3.4: בדקו את התוצר. התמקדו במה שלא יצוף בהמשך.

חלק מהשגיאות ב-`CLAUDE.md` ייתפסו עבורכם על ידי הקומפיילר או על ידי Claude עצמו בפעם הבאה שיקרא את הקובץ: שם תכונה שגוי (`reorderQty` במקום `neededQty`) לא יתקמפל, וערך enum מומצא ייכשל בשימוש הראשון. אלה מתקנות את עצמן; אל תבזבזו עליהן את זמן הבדיקה.

השגיאות שכדאי לתפוס עכשיו הן אלה ש**לא** יצופו בהמשך (שגיאות שקטות שגורמות ל-Claude לייצר בביטחון קוד שגוי, בזמן שהכול עדיין מתקמפל):

- **היקף המימוש.** הפרויקט הוא **המערכת כולה**: כל התרחישים וכל ה-CRUDים, חוץ מדרישות שסומנו `Won't`. אם Claude בחר תת-קבוצה של תרחישים, בקשו ממנו להשלים את הרשימה.
- **סדר טעינה.** כל ישות ברשימת סדר הטעינה חייבת להופיע אחרי כל הישויות שיש לה מפתחות זרים אליהן. מחלקת קישור או ישות נגזרת (למשל `Invoice`) שממוקמת מוקדם מדי תגרום ל-null-reference בזמן `initLists()`. קל לפספס עד להרצה.
- **הנחות והחלטות קבוצה.** כל החלטה ספציפית לפרויקט צריכה להיות כזו שהצוות שלכם באמת קיבל, ולא כזו ש-Claude הסיק מפרויקט הדוגמה או החליק מעל סתירה במסמכים שלכם.
- **ספירות ורשימות.** "N use cases", "N entities", "N business rules": ודאו ש-N נכון ושהפריטים ברשימה מלאים וייחודיים. אם הספירות סוטות כאן, כל סיכום במורד הזרם יורש את הסטייה.
- **סתירות בין מסמכים שהוטאטאו מתחת לשטיח.** אם מילון הנתונים אומר דבר אחד ותרשים המחלקות אומר דבר אחר, Claude לרוב יבחר באחד מהם בשקט. ודאו שאי-ההתאמות מופיעות ב-`CLAUDE.md`. עצם קיומה של הסתירה חשוב יותר מהאופן שבו היא נפתרה.

בעדיפות נמוכה יותר (אלה נוטות לתקן את עצמן בהמשך, תקנו ב-`CLAUDE.md` רק אם זה מהיר):

- שמות תכונות וערכי enum: הקומפיילר תופס אותם ברגע שמתייחסים אליהם.
- חתימות מתודות: אותו דבר.
- ניסוח ש"מרגיש לא נכון" אבל לא משנה את המשמעות.

### שלב 3.5: דונו בתיקונים מול Claude

כשאתם מוצאים שגיאה, **אל** תערכו את הקובץ ישירות בשלב הזה. אמרו ל-Claude:

> In the CLAUDE.md you wrote, [specific section] says [what's wrong]. According to [source document, page/section], it should be [what's right]. Fix it.

או, אם אינכם בטוחים מי צודק:

> In the CLAUDE.md you wrote, [section] says [claim]. I think the source documents say something different. Can you re-check `docs/PartB_GroupNN.pdf` and confirm or correct?

זה מאלץ את Claude לקרוא מחדש את המקור במקום לנחש. זה גם מלמד אותו היכן היו הפערים במעבר הראשון שלו, הקשר שימושי לשארית ה-Session.

### שלב 3.6: חזרו על התהליך עד שהקובץ נכון

חזרו על שלבים 3.4 ו-3.5 עד שכל טענה ב-`CLAUDE.md` מתחקה בבירור אחורה למסמך מקור או להחלטה מודעת. אז בצעו commit.

**למה זה חשוב.** מנקודה זו והלאה, כל Prompt שתיתנו ל-Claude ("צור את הישות הזו", "כתוב את ה-Stored Procedure הזה", "צור את המסך הזה") מוגבל למה שכתוב ב-`CLAUDE.md`. שגיאות כאן מתפשטות לתוך הקוד שלכם. עשרים דקות של בדיקה עכשיו חוסכות שעות של איתור באגים בדבר הלא נכון בהמשך.

**נקודת Commit:** בצעו commit ל-`CLAUDE.md`:

> Commit `CLAUDE.md` (our project AI context file) with the commit message "Phase 3: add CLAUDE.md", then push to our group repo with `git push origin main`. If the push is rejected, pull first, help me resolve any conflict, and push again.

**התחילו Session חדש לפני השלב הבא.** מכאן והלאה `CLAUDE.md` מחליף את כל ההסברים.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> מכאן והלאה `CLAUDE.md` נטען אוטומטית בכל שיחה חדשה, כך שאין צורך להסביר מחדש כלום.

---

## שלב 4: סכמת בסיס הנתונים ו-Stored Procedures בסיסיים

בסיום השלב הזה בסיס הנתונים של הקבוצה ב-Azure SQL יאוכלס בכל הטבלאות מדיאגרמת המחלקות שלכם, ולכל ישות תהיה מערכת Stored Procedures בסיסית ל-CRUD. כל פעולת SQL מונעת מ-Claude Code דרך שרת ה-MSSQL MCP: אתם נשארים ב-Claude Code לאורך כל הדרך. ה-Stored Procedures רק שומרים וקוראים נתונים. הלוגיקה העסקית (חוקים, חישובים, דוחות, פעולות על כמה ישויות) נכתבת ב-C#, בשלב 5.4.

**דרישות קדם:** שלב 1 הושלם (ה-MCP מחובר, ו-Claude אימת שהוא מצליח להריץ `SELECT @@VERSION`).

> **הערה למסלול המקומי:** ב-Azure בסיס הנתונים כבר קיים ולכן אין מה ליצור. במסלול המקומי
> בסיס הנתונים עדיין לא קיים. בקשו מ-Claude ליצור אותו פעם אחת
> (`CREATE DATABASE <שם>;`), ואז לעדכן את `MSSQL_DATABASE` ב-`.mcp.json` לשם הזה
> ולהפעיל מחדש את Claude Code. אחרי ההפעלה מחדש VSCode פותח את אותה שיחה. כתבו בה
> **continue** ו-Claude ימשיך מהנקודה שבה עצר. מכאן והלאה השלבים זהים בשני המסלולים.

### שלב 4.0: אימות בסיס הנתונים המחובר

ה-`.mcp.json` שלכם כבר מצביע ישירות על בסיס הנתונים של הקבוצה (הוגדר בשלב 1). ודאו ש-Claude נמצא במקום הנכון:

> Use the mssql MCP tool's execute_sql to run `SELECT DB_NAME()` and `SELECT @@VERSION`. Tell me the current database name and confirm it matches our project database.

**הטמיעו את שם בסיס הנתונים ב-`CLAUDE.md` כדי שכל Session חדש יזהה אותו אוטומטית.** הוסיפו סעיף "Database" בשורה אחת:

> ## Database
> The project database is `<your_database_name>` on Azure SQL (`<server>.database.windows.net`). The MCP connects directly to this database; no `USE` statement needed at the start of each batch.

עכשיו לא תצטרכו לחזור על זה ב-Sessions עתידיים.

### שלב 4.1: כתיבת הסכמה כקובץ `.sql`

למרות שה-MCP יכול להריץ SQL ישירות, שמרו קודם את הסכמה לקובץ. אתם רוצים תוצר ששמור ב-git וניתן להרצה חוזרת, ולא קריאות חד-פעמיות ש-Claude שוכח מהן. הדביקו:

> Read `docs/design/class-diagram.md`, `docs/00a-data-dictionary.md` and the load-order section of `CLAUDE.md`. The class diagram decides which tables and columns exist; the data dictionary decides each field's format, length, required, unique and allowed values. Generate `scripts/create_database.sql` with `CREATE TABLE` statements for every entity, with these defaults:
>
> - One `INT NOT NULL PRIMARY KEY` per table named `<entity>_id`. **Do not use `IDENTITY(1,1)`**; primary keys are assigned in C# per the Primary Key Strategy in `CLAUDE.md`/`PATTERNS.md`.
> - `NVARCHAR(50)` for short strings such as names, `NVARCHAR(100)` for emails and `NVARCHAR(200)` for addresses, unless the dictionary gives a length. `NVARCHAR(MAX)` only for long free text (notes, descriptions).
> - `INT` for counts, `DECIMAL(10,2)` for money, `DATETIME2` for timestamps.
> - `NOT NULL` for every field the data dictionary marks as required, nullable for the others. If the dictionary does not say, use `NOT NULL`.
> - Foreign keys with `ON DELETE NO ACTION ON UPDATE NO ACTION` by default.
> - For enum-like attributes (`RegistrationStatus`, `PaymentMethod`, etc.), use `NVARCHAR(20)`, or longer if one of the values needs it, with a `CHECK` constraint listing the allowed values. Do not create lookup tables.
> - Where the class diagram and the data dictionary disagree, follow the class diagram and add a `-- TODO: <question>` comment.
> - `UNIQUE` only where the data dictionary marks the field as unique.
> - A many-to-many relationship without an association class in the diagram gets a link table whose primary key is its two foreign keys.
> - Order the `CREATE TABLE` statements so every FK target exists before its referencing table (same load order documented in `CLAUDE.md`).
>
> Do not invent columns that aren't in the class diagram, except columns that `CLAUDE.md` records as our decision (a password for login, for example). If a column's type or nullability is genuinely ambiguous, leave a `-- TODO: <question>` comment instead of guessing.
>
> Do not run the SQL yet; just write the file. I'll review it first.

### שלב 4.2: בדקו את הקובץ לפני ההרצה

אותה משמעת בדיקה כמו בשלב 3: התמקדו בשגיאות שקטות:

- **מספר העמודות בכל טבלה** תואם בדיוק לדיאגרמת המחלקות. בלי עמודות מומצאות, ובלי עמודות שנשמטו בשקט.
- **הטיפוסים** מתאימים לנתונים: `NVARCHAR(50)` קטן מדי לכתובת מייל או לשם עברי ארוך; `INT` שגוי לערכים כספיים; `DATE` מאבד את שעת היום במשבצת שיעור.
- **‏NULL ו-UNIQUE** תואמים למילון הנתונים: שדה חובה הוא `NOT NULL`, שדה ייחודי הוא `UNIQUE`.
- **כיוון המפתחות הזרים.** כל מפתח זר צריך להצביע מה*ילד* (צד ה-many) אל ה*הורה* (צד ה-one). לטבלאות של מחלקות קישור יש שני מפתחות זרים, אחד לכל צד.
- **אילוצי CHECK של ערכי enum** מכילים בדיוק את הערכים מדיאגרמת המחלקות, בלי חסרים ובלי מומצאים.
- **סדר הטבלאות** תואם לסדר הטעינה ב-`initLists()` שב-`CLAUDE.md` שלכם. אם לא, תקנו את `CLAUDE.md` או את ה-DDL; הם חייבים להסכים.
- **הערות TODO.** כל `-- TODO` הוא שאלה אמיתית ש-Claude לא הצליח לענות עליה ממסמכי העיצוב. פתרו כל אחת לפני ההרצה.

כשאתם מוצאים בעיה, התעקשו מול Claude עם הפניה ספציפית. לדוגמה:

> Table X column Y should be NVARCHAR(200) not NVARCHAR(50); email addresses can be longer than 50 chars.

### שלב 4.3: הרצת הסכמה דרך ה-MCP

כשהקובץ נראה תקין, אמרו ל-Claude:

> Run the contents of `scripts/create_database.sql` against the database via the mssql MCP tool. The file is divided into batches by `GO` lines, and `GO` is not SQL: run the batches one after the other, without the `GO`. If one fails, tell me which statement failed and the error. Do not silently retry or modify the script without asking.

צפו לכשלים בהרצה הראשונה: שגיאות הקלדה, סדר מפתחות זרים, נקודה-פסיק חסרה. כל שגיאה מתוקנת בקובץ ה-`.sql` ואז מריצים שוב. חזרו על התהליך דרך Claude (הוא יכול גם לתקן את הקובץ וגם להריץ מחדש דרך ה-MCP) עד שהסקריפט רץ מקצה לקצה.

כשזה מצליח, אמתו (עדיין מתוך Claude Code):

> Use list_tables to confirm every table from the class diagram exists. Then use execute_sql with `sp_help <table_name>` on two or three tables to confirm columns and FKs look right.

### שלב 4.4: יצירת Stored Procedures בסיסיים ל-CRUD

אותה תבנית: קודם קובץ, ואז הרצה דרך ה-MCP. ה-Prompt:

> Generate `scripts/stored_procedures.sql` with basic CRUD stored procedures for every table created in `scripts/create_database.sql`. For each entity, generate:
>
> - `sp_<entity>_create`: inserts a row. Takes the primary key as the first parameter (`@<entity>_id`). Does **not** use `SCOPE_IDENTITY()`. (Per the Primary Key Strategy in `CLAUDE.md`, IDs are assigned in C# before insert.)
> - `sp_<entity>_update`: updates a row by primary key. All non-PK columns are parameters.
> - `sp_<entity>_delete`: deletes by primary key.
> - `sp_<entity>_get_all`: returns all rows.
> - `sp_<entity>_get_by_id`: returns one row by PK.
>
> Parameter names should match column names (`@<column>`). Do not add business logic; these are mechanical CRUD.
>
> For association class tables: the create/update SPs take both FK values as parameters; the get_by_id uses the composite or surrogate key as defined in the schema. A link table that holds only its two foreign keys gets no update procedure.
>
> Do not generate report SPs, state-transition SPs, or any procedure that involves more than one table. Calculations, reports and business rules are written in C# in phase 5, never in SQL.
>
> Write the file but do not run it yet.

עברו על הקובץ בסקירה מהירה (הם מכניים: בדיקה מלאה שורה-שורה לא שווה את הזמן). ואז:

> Run `scripts/stored_procedures.sql` via the mssql MCP tool, one batch (`GO`) at a time.

### שלב 4.5: נתוני דמה

**מה השלב הזה עושה:** ממלא את הטבלאות בנתונים ריאליסטיים, לפני שכותבים שורת C# אחת.

**בסיום השלב יהיה לכם:** בסיס נתונים עם משתמשים אמיתיים להתחבר איתם ורשומות אמיתיות
להציג במסכים.

**זמן צפוי:** 10 דקות.

לפני שאתם מתחילים לכתוב C# בשלב 5, אכלסו את בסיס הנתונים בנתוני בדיקה ריאליסטיים. הסיבות:

- ה-`LoginPanel` שלכם (שלב 5.5) זקוק לפחות למשתמש אחד מכל תפקיד כדי להתחבר איתו.
- הרבה יותר קל לאמת את מסכי ה-CRUD שלכם (שלב 6) מול תצוגת רשימה שכבר יש בה שורות מאשר מול טבלה ריקה.
- הקלדה ידנית של שורות דרך הממשק כדי לבדוק את הממשק היא לוגיקה מעגלית: אי אפשר לסמוך על הממשק לפני שבדקתם אותו.

בקשו מ-Claude לייצר את נתוני הדמה דרך ה-MCP:

> Generate `scripts/seed_data.sql` with realistic test data for every table, in load order (insert into base tables first, then FK-bearing, then association classes).
>
> Guidelines:
>
> - Use real-feeling Hebrew names, real-looking emails, plausible dates, etc., not "Test User 1", "foo@bar.com".
> - Cover every role/status/enum value at least once, so all UI branches can be tested.
> - For multi-actor systems: include at least 2 users per role (so the login flow can demonstrate role switching).
> - Volume: ~5–10 rows per base entity, ~10–20 for transactional/association tables. Enough to populate a list view, not so much that scrolling becomes painful.
> - Values follow the formats in `docs/00a-data-dictionary.md`, and no row breaks a rule in `docs/00b-business-rules.md`.
> - Every FK references an existing row from the same script. No orphan references.
> - Passwords (if any) should be obvious test values like `password123`; these are throwaway test users, not production credentials.
>
> Do not insert yet: write the file, I'll review.

סקירה מהירה:

- בדקו כמה שורות לדוגמה לצורך ריאליזם (טקסט בעברית, ערכים סבירים, הפניות מפתח זר).
- ודאו שכל ערך enum או סטטוס מיוצג.
- ודאו שיש לפחות משתמש אחד לכל תפקיד.

ואז הריצו דרך ה-MCP:

> Execute `scripts/seed_data.sql` against the project DB via the mssql MCP, one batch (`GO`) at a time. Report any errors per statement.

כשזה מצליח, אמתו עם כמה שאילתות SELECT:

> SELECT count(*) FROM each table. Show me the totals.

הספירות צריכות להתאים למה ש-`seed_data.sql` היה אמור להכניס. אם טבלה ריקה כשהיא לא אמורה להיות, משהו נכשל בשקט ו-Claude צריך לחקור.

**למה זה צעד נפרד ולא חלק מ-4.4:** זו פעולת אתחול חד-פעמית ולא שלב חוזר, ודילוג עליו
(או ביצוע רשלני שלו) שובר את חוויית האימות בשלב 5 בלי לשבור את הבנייה, בדיוק סוג
הבעיה שצריכה נראות משלה.

### שלב 4.6: בדיקת ישות אחת מקצה לקצה דרך ה-MCP

בחרו ישות אחת. בקשו מ-Claude להריץ עליה מחזור CRUD מלא דרך ה-MCP:

> Using execute_sql via the mssql MCP, run `sp_<entity>_create` with realistic test values, then `sp_<entity>_get_all` to confirm it landed, then `sp_<entity>_update` on the new row, then `sp_<entity>_delete`. Report each result.

אם מערכת ה-Stored Procedures של ישות אחת עובדת מקצה לקצה, כמעט בוודאות גם של האחרות, כי הייצור מכני. המשיכו הלאה.

### מה בכוונה לא נכלל בשלב 4

- **לוגיקה עסקית ב-SQL.** חוקים, חישובים, אגרגציות של דוחות, מעברי מצבים ופעולות על כמה ישויות נכתבים ב-C#, כולם בשלב 5.4. זו דרישה של חלק ג׳: כל מניפולציה על הנתונים, כולל חישובים של דוח מורכב, מתבצעת בקוד בלבד, וה-Stored Procedures הם רק הממשק לבסיס הנתונים.

**נקודת Commit:** בצעו commit לסקריפטי ה-SQL:

> Commit everything in `scripts/` (database schema, stored procedures, and seed data) with the commit message "Phase 4: database schema and stored procedures", then push to our group repo with `git push origin main`. If the push is rejected, pull first, help me resolve any conflict, and push again.

מכאן והלאה, **כל שינוי בסכמה נכנס לקובץ `.sql` ואז ל-push**, לא ידנית בבסיס הנתונים.
אחרת אצל חברי הקבוצה הקוד יצפה לטבלה שהסקריפט שלהם לא יוצר.

**התחילו Session חדש לפני השלב הבא.** פלט ה-SQL וההרצות כבר לא נחוץ: הסקריפטים שמורים בקבצים.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> מכאן והלאה `CLAUDE.md` נטען אוטומטית בכל שיחה חדשה, כך שאין צורך להסביר מחדש כלום.

---

## שלב 5: שלד פרויקט ה-C#, כל מחלקות הישויות ומסך הכניסה

בסיום השלב הזה יהיה לכם פרויקט WinForms ב-C# שנבנה, ובו:

- מבנה התיקיות והקבצים של פרויקט הדוגמה
- חיבור עובד לבסיס הנתונים
- מחלקת ישות לכל ישות בדיאגרמת המחלקות, לפי תבנית הישות ב-`PATTERNS.md`
- כל הלוגיקה העסקית שמופיעה במסמכים שלכם, כתובה ב-C# בתוך המחלקות, וטבלה שמראה איזו מתודה מממשת כל חוק
- ‏`MainForm` עם מסך כניסה ומסך בית לכל תפקיד, שפותח מסכים באמצעות `showPanel()`

בשלב 6 תיצרו את כל המסכים בבת אחת.

### שלב 5.1: יצירת שלד הפרויקט

ב-Claude Code:

> Look at the C# project structure under `cloned/example_project/`. Create a matching scaffold for my project at the root of this folder: a Visual Studio solution + project, same .NET version and references as the sample, same folder layout (all the `.cs` files at the root of the project folder). Use my project name (read `CLAUDE.md` if you need it) instead of the sample's. Do not copy any of the sample's *.cs files; just match the structure.
>
> Copy `<NoWarn>CA1416</NoWarn>` from the sample's csproj into ours. (The sample includes it to suppress the .NET 8 platform-compat analyzer, which floods the build output with hundreds of false-positive warnings on every WinForms call. We don't want students seeing those.)

אחר כך פתחו את ה-solution ב-Visual Studio וודאו שהוא נבנה. (בנייה ריקה, אבל אמורה להצליח.)

### שלב 5.2: חיבור בסיס הנתונים

בפרויקט הדוגמה יש מחלקה שמחזיקה את ה-`SqlConnection` (בדרך כלל `Program.cs` או `SQL_CON.cs`). בקשו מ-Claude לשכפל אותה, **לפי המסלול שלכם**:

**☁️ מסלול Azure SQL:**

> Look at how the sample project handles the SQL connection (`cloned/example_project/SQL_CON.cs`). Create the equivalent in our project with all its methods, including the test mode, but reading the connection string from `app.config`. It shows its messages through `Theme`, so if we have no `Theme.cs` yet, create a small one with only the sample's message members (`Info`, `Error`, `Confirm`, `Messages`, `TestAnswer`). Step 5.5 replaces it with the full file. Our database is **Azure SQL**, so use this shape and ask me for the four values:
>
>    `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<database>;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`
>
> Do NOT use `Trusted_Connection` or `Integrated Security`; Azure SQL does not support Windows Authentication. Then add `app.config` to `.gitignore`, because it will contain our password.

**💻 מסלול מקומי:**

> Look at how the sample project handles the SQL connection (`cloned/example_project/SQL_CON.cs`). Create the equivalent in our project with all its methods, including the test mode, but reading the connection string from `app.config`. It shows its messages through `Theme`, so if we have no `Theme.cs` yet, create a small one with only the sample's message members (`Info`, `Error`, `Confirm`, `Messages`, `TestAnswer`). Step 5.5 replaces it with the full file. Our database is a **local SQL Server instance**, so use this shape:
>
>    `Data Source=localhost\<instance name>;Initial Catalog=<database>;Integrated Security=True;TrustServerCertificate=True`
>
> Use the name of our SQL Server instance (usually `SQLEXPRESS`; if you are not sure, check which SQL Server services run on this computer). Note this is deliberately different from `.mcp.json`: the C# SqlClient driver resolves named instances and supports Windows Authentication, so it uses the instance name and no port, unlike the MCP's Python driver, which needs `localhost` plus the static port.

> **למה מחרוזת החיבור שונה מ-`.mcp.json`?** במסלול המקומי, ה-C# משתמש בדרייבר של מיקרוסופט שיודע לפענח שמות Instance ולעבוד עם אימות Windows, ולכן שם כותבים `localhost\SQLEXPRESS` בלי פורט. ה-MCP משתמש בדרייבר Python אחר שלא יודע לעשות את זה, ולכן שם כותבים `localhost` + פורט קבוע. שתי ההגדרות נכונות, כל אחת לכלי שלה.
>
> **שימו לב:** עד עכשיו רק ה-MCP דיבר עם בסיס הנתונים. מכאן והלאה גם האפליקציה עצמה
> מתחברת אליו, ולכן צריך להגדיר את החיבור בשני מקומות נפרדים.

בנו שוב. עדיין אין מה להריץ, אבל אין שגיאות.

### שלב 5.3: יצירת כל מחלקות הישויות

‏Prompt אחד שיוצר את כל מחלקות הישויות יחד: השדות, הטעינה והשמירה. הלוגיקה נכנסת אליהן בשלב 5.4. ב-Claude Code:

> For every entity in the class diagram, generate `<EntityName>.cs` at the root of our project. Look at `cloned/example_project/Worker.cs` (or another base entity in the sample) and follow its pattern exactly. Use the column names and types from `scripts/create_database.sql` and the stored procedure names from `scripts/stored_procedures.sql`. Follow the entity pattern in `CLAUDE.md` (sections inlined from `PATTERNS.md`): is_new constructor, createXyz/updateXyz/deleteXyz, static initXyzs, static seekXyz. Add each entity's static list to `Program.cs` and call its `initXyzs()` in `Program.initLists()` in the load order documented in `CLAUDE.md` (base entities first, association classes last).
>
> In `createXyz`, `updateXyz` and `deleteXyz`, build the `SqlCommand` in a method of its own (`createXyzCommand()`, `updateXyzCommand()`, `deleteXyzCommand()`) and only run it in the method itself: the next step saves several objects in one transaction, and needs the commands.
>
> This step creates the fields, loading and saving only. The business logic is added to these classes in the next step.
>
> Do not invent fields. Do not invent SP names. If anything is unclear, ask before writing. When you finish, build and fix any errors.

בדיקה קצרה:

- כל `createXyz/updateXyz/deleteXyz` משתמש ב-Stored Procedure המתאים מתוך `stored_procedures.sql`, ושמות הפרמטרים זהים
- ‏`initXyzs` קורא ל-Stored Procedure מסוג `_get_all` וטוען עם `is_new = false`
- לכל ישות יש רשימה סטטית ב-`Program.cs`, וסדר הטעינה ב-`initLists()` תואם ל-`CLAUDE.md`

### שלב 5.4: כל הלוגיקה העסקית, בתוך המחלקות

**מה השלב הזה עושה:** מכניס לקוד את כל מה שהניתוח שלכם כבר קבע: חוקים עסקיים, בדיקות תקינות, חישובים, דוחות ופעולות שנוגעות בכמה ישויות. לא דוחים אף חוק לשלב אחר. המסכים של שלב 6 רק יקראו למתודות האלה.

**למה ב-C# ולא ב-SQL:** זו דרישה של חלק ג׳. כל מניפולציה על הנתונים, כולל החישובים של דוח מורכב, מתבצעת בקוד בלבד. ה-Stored Procedures רק קוראים ושומרים.

הריצו `/clear`, ואז:

**ומה עם תרחישים שהזמן מפעיל?** תזכורת יום לפני תור, מנוי שפג תוקפו, בדיקה יומית של מלאי: בפרויקט הזה לא מפתחים שירות שרץ ברקע לאורך זמן. **כל מה ש״זמן״ מפעיל רץ כשהאפליקציה נפתחת**, ומטפל בכל מה שהגיע זמנו מאז הפעם הקודמת, גם אם האפליקציה הייתה סגורה כמה ימים. בסוף מוצגת הודעה אחת שמסכמת מה בוצע. זו החלטה של הקורס, ולכן Claude לא אמור לשאול אתכם עליה. אם הוא שואל, ענו: "run it when the application starts". המסמכים שלכם לא משתנים: בתרשים ה-Use Case השחקן נשאר «system» זמן, והתרחיש נשאר כמו שכתבתם אותו.

> Write the business logic of our system into the entity classes. **All the logic our documents describe is coded now, in C#.** Do not leave any of it for a later phase, and do not leave empty or TODO methods.
>
> **Step 1: list the logic.** Go through our documents one file at a time and write `docs/design/logic-map.md`: a table with one row per piece of logic, and the columns source (`BR-n`, `FR-n.m`, or use case and step), what it does, class, method, status. Take it from:
>
> - `docs/00b-business-rules.md`: every rule.
> - `docs/00-requirements.md`: every calculation, limit, automatic action and report.
> - `docs/00e-use-cases.md`: pre-conditions, alternates and exceptions, and every action that changes more than one entity.
> - `docs/00c-user-stories.md`: the acceptance criteria that add a condition not listed yet.
> - `docs/00a-data-dictionary.md`: one row per entity for its field checks (required, format, allowed values, unique).
>
> Read `docs/org-analysis/03-problems.md` and `docs/org-analysis/04-business-processes.md` first, to understand what the system has to achieve. Leave out plain CRUD and requirements marked `Won't`. If one of these files is missing, stop and tell me: it comes from step 2.1.
>
> If a rule cannot be coded because a number or a decision is missing, collect these questions and ask me all of them together at the end of this step. If there are none, continue to step 2 without waiting.
>
> **Step 2: write the code**, one class at a time, updating the status column after each class. If we have to continue in a new session, continue from the first row that is not done.
>
> - Every piece of logic is a method of the entity class it belongs to, in that class's own `<EntityName>.cs` file. No service classes, and no separate files for the logic. An action that changes several entities goes in the class of the entity the use case is about. Put the source in a comment above the code (`// BR-7`).
> - **Field checks:** a static method `validateXyz(...)` per entity, called before creating or updating. It returns a Hebrew message describing the problem, or `null` if everything is valid. It also refuses a text that is longer than its column, and an empty required field, because the database cuts a text that is too long without telling anyone.
> - **Actions** (approve, cancel, assign, close and so on): one method per action, named after the verb. It checks **all** the conditions before it changes anything, and returns a Hebrew message if one fails, or `null` on success. A status changes only inside these methods. We have no state diagram yet: code the status changes our documents describe, and do not invent statuses or transitions.
> - **One message only.** When the database refuses, `SQL_CON` has already shown the error. The method then restores the previous values and returns `SQL_CON.AlreadyShown` (an empty text that `Theme.Error` does not show), never a second message. A change the user did not ask for, such as marking a notification as read, is saved without a success message: `execute_non_query(cmd, false)`. If our `SQL_CON.cs` and `Theme.cs` do not have these yet, take them from `cloned/example_project`.
> - **Calculations and reports:** computed in C# over the `Program` lists. A report is a static method that takes the filters as parameters and returns the list of result rows.
> - **Stored procedures only save and load.** Use the CRUD procedures we already have. Do not write calculations, conditions, `GROUP BY` or multi-table updates in SQL.
> - **Actions that save more than one row must succeed or fail together.** Add a method `execute_transaction(List<SqlCommand>)` to `SQL_CON`, if it is not there yet, like the one in `cloned/example_project/SQL_CON.cs`: it runs all the commands on one connection inside one `SqlTransaction`, commits at the end, rolls back on any error, shows one message only, and returns `true` or `false`. It gets the commands from `createXyzCommand()`, `updateXyzCommand()` and `deleteXyzCommand()`; if a class does not have them yet, separate building the command from running it. A new object that is part of such an action is constructed with `is_new = false` and an ID from `getNextXyzId()`. If the action creates several new objects of the same class, give them consecutive IDs: until the commit, `getNextXyzId()` returns the same number every time. Add each one to its `Program` list only after the commit; if the transaction fails, restore the previous values of the objects you changed.
> - **Actions started by time** (reminders, expiry, daily checks, automatic closing): how they run is settled, do not ask me about it. We do not build a timer, a background service or a scheduled task: they run when the application starts. Write one `static int` method per use case. It finds everything that is due by now, including what became due while the application was closed, handles it, and returns how many rows it handled. Running it again must not handle the same thing twice: a reminder that was sent is not sent again. Call all of them from `Program.runTimeActions()`, as in the sample's `Program.cs`: once, after `initLists()`, not in the `--screens` and `--test` modes, with one message at the end that sums up what was done. If the document gives an hour ("every day at 11:00"), the check runs at the first start instead. If it asks to wait and try again, the next attempt is at the next start.
> - **Data from an external system:** one method that stands for the call and returns sample data. Mark it in the table.
>
> **Step 3: check.** Build and fix the errors. If panels already exist, update them to call the new methods instead of checking rules themselves. Add one line to the document map in `CLAUDE.md`: `docs/design/logic-map.md` says which method implements each rule. Then report: how many rows are in the table, how many are done, and every `BR-n` that has no method, with the reason.

**זה ה-Prompt הארוך בשיעור.** אם Claude נעצר באמצע או שהמכסה נגמרה, פתחו Session חדש והדביקו את אותו Prompt: הוא ימשיך מהשורה הראשונה בטבלה שעוד לא סומנה.

**כבר עברתם את שלב 5, ואולי גם את שלב 6?** הריצו את ה-Prompt הזה עכשיו. הוא עומד בפני עצמו, וגם מעדכן מסכים קיימים.

#### בדיקה

פתחו את `docs/design/logic-map.md`. זו רשימת הלוגיקה של המערכת שלכם, והמקום שבו רואים אם משהו נשמט:

- **כיסוי:** לכל `BR-n` במסמך שלכם יש שורה, ולכל שורה יש מתודה. חוק בלי מתודה צריך סיבה שאתם מסכימים איתה.
- **נכונות:** בחרו שלושה חוקים חשובים, פתחו את המתודה והשוו למסמך: המספרים, הכיוון של ההשוואה (״לפחות״ מול ״יותר מ״), ומה קורה כשהתנאי לא מתקיים.
- **חישוב אחד ביד:** בחרו חישוב או דוח, חשבו את התוצאה מנתוני הדמה ובקשו מ-Claude להראות מה המתודה מחזירה.
- **קודם בודקים, אחר כך משנים:** בפעולה שנוגעת בכמה ישויות, כל התנאים נבדקים לפני השינוי הראשון, והשמירה עוברת דרך `execute_transaction`.
- **אין לוגיקה ב-SQL:** הקובץ `stored_procedures.sql` נשאר עם פעולות CRUD בלבד.

מצאתם חוק שמומש לא נכון? הפנו את Claude למקור:

> `BR-n` says [the rule, in our words]. The method `<Class>.<method>` does [what it does]. Fix the method and check that no other method repeats the mistake.

### שלב 5.5 א׳: בוחרים עיצוב

**מה השלב הזה עושה:** לפני שנבנה מסך אחד, בוחרים איך המערכת תיראה. Claude מכין דף עם ארבעה עיצובים שנבנו לפי הפרויקט שלכם: מי המשתמשים, מה הם עושים ומה האופי של הארגון. בדף מחליפים צבעים, תפריט, כפתורים, טבלאות וגופן, ורואים מיד איך ייראו מסך הכניסה, מסך הבית ומסך ניהול עם הישויות שלכם.

**למה עכשיו:** כל מסך שנוצר אחרי הבחירה נולד מעוצב ובעברית מימין לשמאל. מי שמעצב בסוף מתקן כל מסך מחדש.

> Prepare a design picker for our project, so that we can choose how our system will look before any screen is built.
>
> 1. Update the sample project: `git -C cloned pull`. Then read `cloned/design/DESIGN_DATA.md`.
> 2. Copy `cloned/design/design-picker.html` to `docs/design/design-picker.html`, unchanged.
> 3. Read `CLAUDE.md`, `docs/org-analysis/01-organization.md`, `docs/org-analysis/03-problems.md`, the actors in `docs/00e-use-cases.md` and `docs/00a-data-dictionary.md`. Understand who uses the system, in what situation, and what the organization is like. Then write `docs/design/design-data.js` as described in `DESIGN_DATA.md`: our real entities, fields and menu items, two color palettes that come from our domain, and four different designs, each with a reason that fits only our project.
> 4. Open the page in the browser for us and stop. Do not write any C# yet: we will choose, and paste our choice here.

**בדף שנפתח:**

1. עברו על ארבעת העיצובים ובחרו את הקרוב ביותר. כל אחד מסביר למה הוא מתאים לכם.
2. החליפו מה שתרצו. לחצו על שלוש הלשוניות וודאו שכל המסכים נראים לכם טוב.
3. לחצו **העתקה ל-Claude**, חזרו ל-VS Code והדביקו באותה שיחה.

Claude שומר את הבחירה בקובץ אחד, `Theme.cs`. משם כל המסכים מקבלים צבעים, גופן, כיווניות, תאריכים בפורמט ישראלי והודעות בעברית. **רוצים להחליף עיצוב בהמשך?** פתחו שוב את `docs/design/design-picker.html`, בחרו והדביקו. המסכים עצמם לא משתנים.

**כבר יש לכם מסכים מהשיעור הקודם?** עשו commit, והריצו את אותו Prompt. ה-Prompt שהדף מעתיק מחבר גם מסכים קיימים לעיצוב, בלי לגעת בלוגיקה. אחר כך עברו ישר ל-6.2.

### שלב 5.5 ב׳: מסך הכניסה ומסכי הבית

התחברות היא המסך הראשון שכל משתמש רואה. לרוב הפרויקטים יש כמה שחקנים אנושיים (לקוח, מנהל וכו׳), לכל אחד ה-UC שלו והמסכים שלו, והכניסה צריכה לשקף את זה.

בשלב הזה Claude בוחן את השחקנים בפרויקט שלכם ומעצב מסך כניסה שמתאים *לתחום שלכם*, עוד לפני שקיים מסך CRUD ראשון. מסכי ה-CRUD של שלב 6 יתחברו אז למקום הנכון תחת התפקיד הנכון.

> Read `docs/design/class-diagram.md`, `docs/00e-use-cases.md`, and the UC and actor information in `CLAUDE.md`. Identify the human actors in this project.
>
> **Login is the first screen** for multi-actor projects. Authentication is not in our requirements; the requirements describe what each actor *does*, not how the system identifies them. Derive the login design from the **class diagram**, not from the requirements:
>
> - Find every entity that has credential-like fields (`email`/`username` + `password`). There may be more than one (e.g., `UserProfile` for customers, `Employee` for staff). Each one is a login source.
> - The role that the logged-in user has determines which home panel they land on after login. Map each credential-holding entity to its corresponding role home.
>
> Decide whether the entry flow should be:
> (a) **Login → per-role home panels**: when there are multiple human actors with distinct screens (e.g., Customer vs Manager). Each role gets its own home panel that hosts only the UCs that actor performs.
> (b) **No login, straight to one home panel**: only when there's a single human actor, no credentials on any entity, or no meaningful role distinction.
>
> Tell me which design you've chosen, name every credential-holding entity and the home panel each one routes to, and ask for my confirmation before generating any files.
>
> Once I confirm, generate the entry-flow files in one batch (so they compile together). Work exactly like the sample's `mainForm`, `LoginPanel`, `CRUDPanel` and `Program.Main`: screens are laid out with layout panels, roles are marked with `Tag`, and all colors, fonts and RTL come from `Theme`.
>
> - `mainForm.cs` (+ Designer): `showPanel(UserControl)`, which calls `Theme.Apply`, and `showMenu`, `hideMenu` and `showHome`. **Its entry point loads `LoginPanel` first**, not a home panel directly.
> - `Program.Main`: `Theme.InitHebrew()`, the error handling with `error.log`, and the `--screens` mode.
> - If you chose (a):
>   - `LoginPanel.cs` (+ Designer): email + password fields, login button, the brand area with the system name. On click, go through every credential-holding entity's in-memory list (`Program.Employees`, `Program.UserProfiles`, etc.) staff before customers, match email + password (if step 5.4 already created a login method in the entity class, call it instead), and open the role's home on the first match. Pass the matching object to the constructor of the home panel. Show a Hebrew message with `Theme.Error` if there is no match. Per `PATTERNS.md`, login is a technical artifact, not a UC.
>   - **Optional dev shortcut**: a small secondary button labelled "כניסת מפתח" that skips authentication and opens a panel with one tile per screen, labelled with the screen's Hebrew title. Useful for development; remove it before submission.
>   - One `<Role>HomePanel.cs` (+ Designer) per role, built like the sample's `CRUDPanel`: one list of `MenuEntry`, which creates both the tiles and the menu. An entry is a screen, not a use case: go over that role's UCs in `docs/00e-use-cases.md` and give one entry to all the UCs that work on the same subject (managing clients, importing clients and a client's budget, for example). Aim for no more than about 10 entries in a home, the most used first. A screen that does not exist yet is `new MenuEntry("...", null)`.
> - If you chose (b): one `HomePanel` with a list of `MenuEntry`, grouped in the same way. `mainForm` opens it directly.
>
> Add a short "Entry Flow" section to `CLAUDE.md` documenting the design you chose, including the list of credential-holding entities and which home each routes to.

בדקו לפני שממשיכים:

- זיהוי השחקנים תואם לדיאגרמת ה-UC (לא הומצאו שחקנים, ולא פוספסו).
- מסך הבית של כל תפקיד מציג רק את ה-UC שאותו תפקיד באמת מבצע. אמתו מול דיאגרמת ה-UC שלכם.
- ההתחברות (אם קיימת) מאמתת מול הישות הנכונה (`UserProfile` ללקוחות, `Employee` לעובדים, או מה שהעיצוב שלכם מגדיר).
- המסך נראה כמו העיצוב שבחרתם, והעברית מיושרת לימין.
- הסעיף "Entry Flow" נוסף ל-`CLAUDE.md`.

רוצים כבר לראות את מסך הכניסה ואת מסך הבית? הדביקו כאן את ה-Prompt של שלב 6.2. הפריטים בתפריט עדיין מציגים ״עוד לא נבנה״, אבל הכניסה והעיצוב אמיתיים.

### מה בכוונה לא נכלל בשלב 5

- **לוגיקת הרשאות מלאה**: מסך ההתחברות שנוצר בשלב 5.5 מאמת מול הרשימות בזיכרון בלבד. הצפנת סיסמאות, ניהול Session ונעילת חשבון הם NFR ולא Use Case, ולפי `PATTERNS.md` הם תוצר טכני שמתווסף בהמשך.
- **מסכים מרובי ישויות** (למשל מסך שמציג לקוח יחד עם ההזמנות שלו): שייכים לשלב 6.
- **מסכי הדוחות**: החישוב של כל דוח כבר כתוב כמתודה משלב 5.4. המסך שמציג אותו נבנה בשלב 6.

**נקודת Commit:** בצעו commit לכל קובצי ה-C# החדשים:

> Commit all the C# project files (scaffold, DB connection, entity classes with the business logic, entry flow) and `docs/design/logic-map.md` with the commit message "Phase 5: C# scaffold, entity classes, business logic and entry flow", then push to our group repo with `git push origin main`. Make sure `bin/`, `obj/` and `app.config` with a real password are not being committed; add them to `.gitignore` if they are. If the push is rejected, pull first, help me resolve any conflict, and push again.

עכשיו כל חברי הצוות יכולים לבצע `git pull` ולבנות את אותו פרויקט אצלם.

**התחילו Session חדש לפני השלב הבא.** שלב 5 ארוך במיוחד. נקו לפני שלב 6, שבו נוצרים הרבה מסכים.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> מכאן והלאה `CLAUDE.md` נטען אוטומטית בכל שיחה חדשה, כך שאין צורך להסביר מחדש כלום.

---

## שלב 6: יצירת כל המסכים בבת אחת

**מה השלב הזה עושה:** יוצר את כל המסכים של המערכת ב-Prompt אחד, לפי תבנית המסכים של פרויקט הדוגמה: מסכי ניהול, מסכי צפייה, מסכים שמבצעים פעולה, ודוחות. זה השלב שבו רואים בבירור מה סוכן AI נותן.

**בסיום השלב יהיה לכם:** אפליקציה עם מסך לכל Use Case בהיקף שלכם, מחובר למסך הבית הנכון, בעיצוב שבחרתם, שרצה בלי שגיאות, וטבלה (`docs/design/screen-map.md`) שמראה איזה מסך מממש כל Use Case.

**זמן צפוי:** 30–60 דקות, תלוי במספר ה-Use Cases. נגמרה המכסה באמצע? בשיחה חדשה הדביקו שוב את אותו Prompt: Claude ממשיך מהשורה הראשונה בטבלה שעוד לא בוצעה.

שלב 5 יצר את כל מחלקות הישויות ואת מסך הכניסה עם מסך בית לכל תפקיד. עכשיו יוצרים את המסכים, לפי ה-Use Cases ולא לפי הישויות: כך גם לקוח שרק צופה בלוח השיעורים מקבל מסך, וגם פעולה שנוגעת בכמה ישויות.

### שלב 6.1: יצירת כל המסכים

‏Prompt אחד עורך רשימה של כל המסכים, בונה אותם, מחבר כל אחד תחת מסך הבית המתאים, ומדווח מה נבנה:

> Build **all the screens of our system**: a screen for every use case in our scope, not only the screens that manage data.
>
> **Step 1: list the screens.** Go through all the use cases in `docs/00e-use-cases.md` and write `docs/design/screen-map.md`: a table with one row per use case and actor, and the columns use case, actor, kind, panel, what it calls (entity methods), and status. Leave out only use cases that cover nothing but requirements marked `Won't`. The kind is one of these:
>
> - **manage:** a list of rows and a details card, with add, update and delete.
> - **view:** the actor only looks (a customer who views the weekly schedule, for example). The same list and details card, with the filters the use case mentions and read-only details. No Save, New or Delete buttons.
> - **action:** the actor performs one action, which may change several entities (register, pay, approve a return). The screen follows the main flow of the use case: it collects the input, calls the one method that performs the action, shows its message, and refreshes what is displayed.
> - **report:** filters at the top that match the parameters of the report method, a button that shows the report, and a read-only table of the results below. A report that the document says is produced by time (a monthly report, for example) is also a screen, in the home of the actor who reads it.
> - **button:** not a screen of its own, only a button on another screen (cancel, approve, export). Write on which panel.
> - **no screen:** it is started by time or by an external system. Write which method runs it. Actions started by time run from `Program.runTimeActions()` when the application starts: this is settled, so do not ask me about them and do not build a timer or a button for them. What they create or change (reminders, expired rows) must be visible on the screens of the actors who need it.
>
> Use cases of the same actor that work on the same subject share one panel: the additional actions are buttons on it. A home panel should have no more than about 10 entries, because nobody finds anything among 30 tiles. If it has more, merge entries now, before building: tabs (`TabControl`) are fine for a panel with several parts, and several reports can share one panel with a list to choose the report from. If an actor also does everything another actor does (a manager who also works as an employee), give that home one entry that opens the other actor's screens, instead of listing them all again. Every `MenuEntry` of every home panel must appear in the table, and every use case that has a screen must be reachable from the home of its actor. Continue to step 2 without waiting for me.
>
> **Step 2: build the screens.** Run `git -C cloned pull`. If the sample's `Theme.cs`, `ScreenShots.cs` or `mainForm.cs` can do something that ours cannot (tabs, or freeing a screen when it closes, for example), add it to ours without changing our design choices. Then compare our `SQL_CON.cs` and entity classes with the sample's (`cloned/example_project/SQL_CON.cs` and `Worker.cs`): `createXyz`, `updateXyz` and `deleteXyz` must return `true` or `false`, the lists in `Program` change only when the database did, every `initXyzs()` closes its reader, and a method whose save was refused returns `SQL_CON.AlreadyShown` and not a second message. Fix what is different, because the panels depend on it. Then build one panel at a time (`<Name>Panel.cs`, a UserControl with Designer and resx), and update the status column in `screen-map.md` after each one, before you start the next. If we have to continue in a new session, continue from the first row that is not done. For every panel:
>
> - Read "RTL Layout for Hebrew UI" and "Visual Design" in `cloned/PATTERNS.md` first: they apply even if our `CLAUDE.md` has an older version of them.
> - For **manage** and **view**, follow `cloned/example_project/WorkerPanel` exactly: its event handlers, its Designer.cs structure (a list in a card, a details card beside it, layout panels and no fixed positions), roles marked with `Tag`, and `mainForm.showHome()` for Back. The other kinds use the same cards, tags and layout panels.
> - The panel never sets colors, fonts or `RightToLeft`: `Theme` does. Labels and column headers are in Hebrew. A text box for phone, email or a link gets `Tag = "ltr"`. Messages only with `Theme.Info` and `Theme.Error`, and every delete asks `Theme.Confirm` first. `SQL_CON` already shows the message that a save succeeded, so the panel does not show another one: one click, one message. If one Save button changes several rows, save them together with `execute_transaction`.
> - Before saving, call the entity's `validateXyz(...)` method and show the Hebrew message it returns. Do not write rules or calculations in the panel: they are already in the entity classes (`docs/design/logic-map.md` lists every method). If a method that a screen needs is missing, add it to the entity class and to `logic-map.md`, not to the panel. This includes a whole step of the use case that no method performs yet: build it, do not leave it out.
> - **Who sees what:** for every screen decide which actor uses it, from the use cases. An actor who handles only their own data (a customer, for example) sees, edits and cancels only their own rows, never other people's details. Such a panel has one constructor, and it takes the user: `new <Name>Panel(user)`. The list is filtered by that user, the combo box that chooses the customer is hidden, and a new row is saved for that user. If staff use the same panel, they pass `null` and see all the rows. If the entity methods need to know who performs the action (permissions, or who approved), every panel gets the user, staff included, and the method decides what that user may see and do. `WatchOrdersPanel` in the sample receives the logged-in user this way.
> - The table shows only the columns that help to find a row (about 5), so that it does not need to scroll sideways. The other values are in the details card.
- The status field is read-only. A new row gets its first status from the entity class, not from the panel; if no method sets it, add one there. For every action method of the entity that this actor performs (approve, cancel, assign and so on), add a button with a Hebrew verb. It calls the method, shows the message if the action was refused, and refreshes the list. A button that needs a selected row is always visible, and disabled until a suitable row is selected, so that the user can see what the screen can do.
> - Calculated values are shown by calling the method that computes them. No new stored procedures.
> - Wire each button to the entity's `createXyz / updateXyz / deleteXyz` methods. If an entity class is missing, generate `<EntityName>.cs` first, following the same pattern as the existing entity classes, and add its static list to `Program.cs` in the load order documented in `CLAUDE.md`.
> - Wire each panel under the home panel of every actor who performs the use case (the "Entry Flow" section in `CLAUDE.md`), replacing the `null` in that home's `MenuEntry` with a call that creates the panel: `() => new <Name>Panel(user)` in the home of an actor who sees only their own data, `() => new <Name>Panel(null)` in a staff home that uses the same panel, and `() => new <Name>Panel()` when only staff use it. The Back button returns to that role's home.
>
> **Step 3: check.** Build and fix the errors. Then check that:
>
> - No `MenuEntry` in any home panel is still `null`.
> - In the home panel of every actor who sees only their own data, each entry passes the user, and the panel filters its list by it.
> - Every row in `screen-map.md` is done, and every public action, calculation and report method in `logic-map.md` is called from a screen, from another method or when the application starts.
>
> Fix what is not. Report at the end: how many use cases and how many panels there are, which home each panel was wired under, what is not done and why, and which methods you had to add.

פתחו את `docs/design/screen-map.md` והשוו אותו לתרשימי ה-Use Case שלכם: כל Use Case וכל שחקן צריכים להופיע בו.

אם Claude הבין את התבנית לא נכון, השגיאה מתפשטת לכל המסכים. לכן ההרצה והבדיקה שאחרי חשובות.

### שלב 6.2: ההרצה הראשונה, דרך Claude

בהרצה הראשונה צצות לפעמים שגיאות: קומפילציה, חיבור לבסיס הנתונים, פרמטר שלא תואם. במקום להעתיק שגיאות מ-Visual Studio, תנו ל-Claude לבנות, לתקן ולבדוק בעצמו, ולהריץ רק כשהכול תקין. הישארו ב-VS Code והדביקו:

> Get our system to its first run. Work through these steps in order.
>
> 1. **Build.** If our app is running, ask me to close it, because a running app locks its file. Build the solution, fix every error at its cause, and build again until there are 0 errors. Do not delete code, comment it out or bypass a check just to make it compile.
> 2. **Database.** Check that the app can connect with the connection string it uses, and that every stored procedure the code calls exists in the database with the same parameters. Compare our `SQL_CON.cs` and entity classes with the sample's (`cloned/example_project/SQL_CON.cs` and `Worker.cs`): `createXyz`, `updateXyz` and `deleteXyz` return `true` or `false`, and the lists in `Program` change only when the database did. If the problem is a password, the Azure firewall or the network, stop and tell me exactly what to do.
> 3. **Hebrew.** Check the code against "RTL Layout for Hebrew UI" in `CLAUDE.md` (if that section is missing or older, use the one in `cloned/PATTERNS.md`), and fix what does not match: RTL comes from `Theme`, messages go only through `Theme`, values stored in English (status codes, true/false) are shown with Hebrew labels, every column that can hold Hebrew is `NVARCHAR`, and Hebrew values in SQL are written as `N'...'`.
> 4. **Look at the screens.** Run `dotnet run --project <our project folder> -- --screens docs/design/screens`. Compare `report.txt` there with `docs/design/screen-map.md`: every panel must be in it. Look at every image. Fix errors, text that is cut off or overlapping, Hebrew that is not aligned to the right, labels or column headers in English, and lists that are empty although the table has rows. Repeat until all the screens are clean, up to three rounds, and tell me what is left.
> 5. **Run.** Only when all of this passes, start the app in the background so that its window opens for me.
>
> At the end tell me in Hebrew, briefly: what was wrong, what you changed, and a user name and password from our seed data for every role.

כשהחלון נפתח, עברו את המסלול בעצמכם. Claude בודק שהמסכים נפתחים, ורק אתם יכולים לבדוק שהם עושים את מה שהם צריכים:

1. מסך ההתחברות מופיע, בעיצוב שבחרתם. התחברו כמשתמש בדיקה של אחד התפקידים.
2. מסך הבית הנכון נפתח עבור אותו תפקיד.
3. לחצו על אריח או על פריט בתפריט. המסך נפתח.
4. בצעו create / read / update / delete דרך הממשק. הקלידו גם עברית, וגם עברית עם אנגלית ומספרים באותו שדה.
5. כפתור החזרה מחזיר למסך הבית של התפקיד (לא להתחברות).

ודאו שהשורות באמת נוספו או נמחקו על ידי בקשה מ-Claude:

> Use the mssql MCP to run `SELECT * FROM <entity_table>`. Show me what's in the DB right now.

**סגרו את האפליקציה לפני שמבקשים מ-Claude לבנות שוב.** אחרת הבנייה נכשלת על קובץ נעול.

**משהו קרס בזמן השימוש?** הפרטים המלאים נשמרים בקובץ `error.log`, ליד קובץ ההרצה:

> The app crashed. Read the last entry in `error.log` in the build output folder, explain in Hebrew what happened, and fix the cause.

**ומה עם Visual Studio?** אפשר להריץ גם משם: `File → Open → Project/Solution`, קובץ ה-`.sln` שבשורש הפרויקט, ו-F5 (עצירה: Shift+F5). הוא שימושי כשרוצים להזיז פקדים עם העכבר ב-Designer, או לעצור את הקוד בשורה מסוימת. להרצות הראשונות המסלול דרך Claude מהיר יותר.

### שלב 6.3: Claude בודק את המערכת דרך המסכים

עכשיו Claude עובר על המערכת במקומכם, כמו משתמש: נכנס בכל תפקיד, פותח כל מסך, ממלא שדות, לוחץ על הכפתורים, מנסה להפר את החוקים העסקיים, ובודק מה באמת נשמר בבסיס הנתונים. כך מוצאים שגיאות שלא רואים בתמונה: לקוח שרואה נתונים של אחרים, חוק שלא נאכף, רשימה במסך שלא תואמת לבסיס הנתונים.

הבדיקה לא משנה את הנתונים שלכם: כל השינויים מתבטלים בסופה. בזמן שהיא רצה כדאי שחברי הקבוצה לא יעבדו על בסיס הנתונים המשותף.

> Test our system through its screens, the way a real user works with it, and fix what does not work.
>
> 1. **Set up the tool.** If our app is running, ask me to close it. Run `git -C cloned pull`. Copy `cloned/example_project/ScreenTests.cs` to our project and change its namespace to ours (if our project already has one, replace only its second part, the tool, and keep our tests). Compare our `Program.cs`, `SQL_CON.cs`, `Theme.cs`, `MenuEntry.cs` and `mainForm.cs` with the sample's, and add what the tool needs: the `--test` mode, `beginTest` and `endTest`, `execute_transaction` that works inside a test, and `Theme.TestAnswer`. Do not change our design choices, our connection string or our logic. If a screen opens a window of Windows itself (choosing or saving a file), make it use a prepared file in the `--test` mode, because nobody is there to close the window. Every command to the database must go through `SQL_CON`: the tool runs each test in a transaction and cancels it at the end, so our data does not change.
> 2. **Prepare the list, before writing any test.** Add a "test" column to the tables in `docs/design/logic-map.md` and `docs/design/screen-map.md`, fill in the tests we already have, and commit. This is how a new session knows where to continue: from the first empty row.
> 3. **Write the tests** in the first part of the file, instead of the sample's tests (if our own tests are already there, keep them and add to them). Leave the second part as it is. Work screen by screen: write the tests of one screen, run them, fix what fails, write the name of the test in the "test" column of every row it covers, and commit the tests and the tables together. Only then go on to the next screen. A row that no screen can reach gets the reason instead of a test. Do not stop after some of the screens: the step is done when no row is empty. What is expected comes from our documents and from the seed data, never from what the code does. The tests must pass on any day, not only today: pass a fixed date to the methods that accept one, and calculate other dates from today. In the source column write the `BR-n`, the `FR-n.m` or the use case. Cover:
>    - **Every role:** login, login with a wrong password, and `OpenAllScreens`.
>    - **Who sees what:** an actor who handles only their own data sees only their own rows, in tables and in lists to choose from. Compare with the database.
>    - **Every screen that manages data:** add a row with Hebrew text, update it and delete it with the real buttons, and check the database after each step.
>    - **Every row in `docs/design/logic-map.md` that a screen can reach:** one case that must be refused (the Hebrew message of that rule appears and the database did not change; if the action asks for confirmation first, set `Theme.TestAnswer = true`, because the question itself is not a refusal), and one case right at the limit that must be accepted.
>    - **Every action screen and action button:** the new status, and every other entity the action changes.
>    - **Every report:** run it with filters, and compare one row with a value you worked out by hand from the seed data.
>    - **Every action started by time:** one row that is due and one that is not. Call the method, check that only the first was handled, then call it again and check that nothing happens.
>    - **Every calculated value on a screen:** work out the expected number by hand from the document, and write the calculation in a comment.
>    - **Deleting a row that other rows refer to:** afterwards the list on the screen and the database agree.
> 4. **Run and fix.** Build, run `dotnet run --project <our project folder> -- --test docs/design/tests`, and read `report.md` and the pictures of the failed tests there. For each failure, check our documents to decide what is wrong. If it is the code, fix the code. If the test contradicts the documents, fix the test and tell me. Never delete a test or make it easier just so that it passes. If the screen does not let the user make the mistake at all (a disabled button, a list without the forbidden value), check that instead of the message. Run again after every fix, up to five rounds for the same failure.
> 5. **Check that the data did not change:** count the rows of every table before the first run and after the last one.
>
> At the end tell me in Hebrew, briefly: how many tests passed, how many rows of `logic-map.md` have a test and how many do not, which errors you found and fixed, what still fails, which screens are not built yet, which rules no screen can reach yet, and questions where our documents are not clear. Then list up to five things we should try by hand.

**זה השלב הארוך ביותר בשלב 6.** אם Claude נעצר לפני שכל השורות בעמודה "test" מלאות, או שהמכסה נגמרה, פתחו Session חדש והדביקו את אותו Prompt: הוא ימשיך מהשורה הריקה הראשונה.

פתחו את `docs/design/tests/report.md` וקראו את הטבלה: לכל בדיקה כתוב מה נבדק, לפי איזה חוק, מה היה צפוי ומה קרה בפועל. **השוו את העמודה "צפוי" למסמכים שלכם.** אם Claude הבין חוק לא נכון, גם הקוד וגם הבדיקה שגויים, והבדיקה עוברת. את זה רק אתם יכולים לגלות.

הבדיקות נשארות בפרויקט. אחרי כל שינוי גדול, ובסוף כל אחד מהשלבים 7 עד 9, הריצו אותן שוב:

> Add screen tests for what we changed in this phase to `ScreenTests.cs`, in the same way as the existing ones. Then run all the tests (`dotnet run --project <our project folder> -- --test docs/design/tests`), and fix the code until they pass. Do not make an existing test easier; if it no longer matches our documents, tell me first.

### שלב 6.4: בדיקה שלכם

עברו על כל מסך:

- **מחלקות הישויות:** לכל ישות שקיבלה מסך יש גם קובץ `<Entity>.cs` ורשימה סטטית ב-`Program.cs`,
  וסדר הטעינה ב-`initLists()` עדיין תואם ל-`CLAUDE.md` (ישויות בסיס קודם, מחלקות קישור אחרונות).
- **כפתורים:** מטפלי האירועים קוראים למתודות הישות, ולא ל-placeholders.
- **חוקים:** נסו להפר שניים-שלושה חוקים עסקיים דרך הממשק. ההודעה בעברית מופיעה, ובבסיס הנתונים לא השתנה כלום.
- **בנייה:** קומפילציה נקייה, בלי אזהרות חדשות מעבר ל-CA1416 (שעדיין מושתקת).
- **סריקה ויזואלית:** פתחו את התמונות ב-`docs/design/screens`, ואז לכל מסך: התחברו כשחקן הרלוונטי ‏←‏ היכנסו למסך ‏←‏ ודאו שהתוויות בעברית נראות נכון (יישור לימין, בלי `?????`), שתצוגת הרשימה מציגה נתונים אמיתיים מנתוני הדמה, ושהכפתורים קיימים.
- **בדיקת חיווט מדגמית:** צרו שורה, עדכנו שורה, מחקו שורה, בשניים-שלושה מסכים. אם שלוש הפעולות עובדות על ישות בסיס ועל מחלקת קישור, סביר מאוד שהשאר תקינים.
- **כיסוי מסכי הבית:** מסך הבית של כל תפקיד צריך להכיל כפתורים מחוברים למסכים אמיתיים (בלי TODO שנותרו עבור UC שנמצאים בהיקף).

כשאתם מוצאים בעיה שיטתית (למשל "כל המסכים משתמשים במוסכמת שמות שגויה ל-Stored Procedures"), התעקשו מול Claude עם Prompt אחד שמתקן הכול:

> Every CRUD panel calls `<wrong>` instead of `<right>`. Fix all of them in one pass and rebuild.

### מה עדיין לא הושלם אחרי שלב 6

הלוגיקה כבר בקוד, ולכל Use Case יש מסך. מה שנשאר:

- **תרשימי המצבים** (שלב 7): כשיהיו מוכנים, משווים אותם למתודות הקיימות ומשלימים מה שחסר.
- **הדוחות** (שלב 8): בודקים את החישובים מול הנתונים ומשפרים את המסכים.
- **תרחישים שנוגעים בכמה ישויות** (שלב 9): בודקים לעומק כל מקרה של הצלחה וכישלון.
- **ליטוש הממשק** (שלב 10).

את אלה עושים אחרי השיעור, עם אותם Prompts. השיעור עצמו מסתיים כאן.

**נקודת Commit:** בצעו commit לכל המסכים החדשים:

> Commit all the new panel files, the wired home panels, `ScreenTests.cs` and `docs/design/` with the commit message "Phase 6: all screens", then push to our group repo with `git push origin main`. If the push is rejected, pull first, help me resolve any conflict, and push again.

זה הרגע שבו כל שאר חברי הקבוצה מבצעים `git pull` ובונים אצלם: הדביקו אצלם את Prompt
ה-`pull` מהסעיף "שלוש פעולות git".

**התחילו Session חדש לפני השלב הבא.** סיימתם את החלק הנלמד בכיתה.

הריצו `/clear` (חינם), או פתחו שיחה חדשה.

> מכאן והלאה `CLAUDE.md` נטען אוטומטית בכל שיחה חדשה, כך שאין צורך להסביר מחדש כלום.

---

## שלב 7: מכונות מצבים (הפיחו חיים בדיאגרמות המצבים שלכם)

**לא נלמד בשיעור.** מבצעים אותו כשתרשימי המצבים של חלק ג׳ מוכנים.

**מה השלב הזה עושה:** מיישר את הקוד לפי תרשימי המצבים שלכם. שינויי הסטטוס שהופיעו במסמכים
כבר כתובים כמתודות משלב 5.4; עכשיו יש תרשים, והוא הקובע.

**בסיום השלב יהיה לכם:** מתודה לכל מעבר בתרשים, עם תנאי השמירה והפעולות שלו, וכפתור פעולה
לכל מעבר שמשתמש מפעיל.

ציירתם תרשימי מצבים: כל מצב, כל מעבר, כל תנאי שמירה. השלב הזה מוודא שהקוד עושה בדיוק את מה שהתרשים אומר, כך שהתרשים מפסיק להיות תיעוד והופך ללוגיקה עצמה.

### למה מכונות מצבים ראויות לשלב משלהן

‏CRUD מתייחס לכל ישות כאל אוסף שדות שאפשר לשנות בחופשיות. ישות עם מצבים אינה כזו. למחזור החיים שלה יש חוקים:

- **תנאי שמירה (Guards).** לא כל מעבר חוקי תמיד. ביטול הרשמה פחות מ-24 שעות לפני השיעור מותר, אבל מפעיל מסלול אחר (ביטול מאוחר + חיוב) מאשר ביטול מוקדם יותר.
- **תופעות לוואי בישויות אחרות.** ביטול הרשמה משחרר מקום ב-`ScheduleSlot`, מחזיר קרדיט ב-`CustomerSubscription`, ועשוי לקדם את הבא בתור מרשימת ההמתנה. פעולה אחת, כמה טבלאות.
- **אטומיות.** תופעות הלוואי האלה חייבות להצליח או להיכשל יחד. הרשמות שבוטלו חלקית משבשות את התחום.
- **פעלים מתחום העיסוק, לא CRUD סימטרי.** ‏`cancel()`,‏ `lateCancel()`,‏ `promoteFromWaitlist()`,‏ `confirm()`: אלה המתודות, ולא `update(status='Cancelled')`.

אם סטודנט מנסה לממש את אלה כעדכוני CRUD, האפליקציה מתקמפלת ורצה, אבל הנתונים מתקלקלים בשקט. דיאגרמת המצבים היא התוצר שמונע את זה מלכתחילה; השלב הזה הוא המקום שבו היא משתלמת.

### שלב 7.0: הוספת תרשימי המצבים לפרויקט

בשלב 2 עוד לא היו לכם תרשימי מצבים. בחלק ג׳ יהיו אחד או שניים. כשהם מוכנים, שימו ב-`docs/` את המסמך של חלק ג׳, או ב-`docs/design/` ייצוא של התרשימים (`.xmi`, ‏PNG,‏ SVG או HTML), והדביקו:

> Our state diagrams are ready. We have one or two, each for a different entity. Find them in section 8 of our Part C document in `docs/`, or in the export files I put in `docs/design/` (`.xmi`, PNG, SVG or HTML). If you find neither, stop and ask me for them.
>
> For each diagram, look at it and write `docs/design/state-diagram-<EntityName>.md`, using the class name from our class diagram:
>
> - Every state, including composite states and the states inside them, the initial state and the final states, with their entry, do and exit actions.
> - Every transition as a table row: source state, target state, event, guard, action, and the business rule (`BR-n`) it relies on, or `-` if there is none.
>
> Rules:
>
> - Keep our wording and language; do not translate and do not ask me about it. If the state names are in Hebrew, add a column with the English identifier to use in the code.
> - Transcribe only what the diagram shows. If you cannot read part of it, stop and tell me which part; do not guess.
> - If the diagram relies on a business rule that is not in `docs/00b-business-rules.md`, add it there with the ID we gave it in the document. If we gave it no ID, ask me.
>
> Then compare the states with the entity's status attribute in `docs/design/class-diagram.md` and its `CHECK` constraint in `scripts/create_database.sql`, and list every difference. Do not change the schema yet. Finally, update the "State diagrams" line in `CLAUDE.md` to point to the new files.

בדקו כל קובץ מול התרשים: כל מצב, כל חץ וכל תנאי. אם יש הבדל בין המצבים בתרשים לבין ערכי ה-enum בבסיס הנתונים, הכריעו ועדכנו את תרשים המחלקות ואת הסכמה יחד.

### שלב 7.1: איתור ישויות עם מצבים

ב-Claude Code:

> Read every `docs/design/state-diagram-*.md`. For each entity, list:
>
> - The entity name
> - Every state in the diagram
> - Every transition, including the source state, target state, the trigger (event/method name), the guard (condition for the transition to fire), and any side effects in other entities
>
> Do not implement anything yet. Just produce the inventory and ask for confirmation that it matches my design.

בדקו מול דיאגרמת המצבים שלכם. אם Claude פספס מעבר או המציא אחד, תקנו עכשיו, באותה משמעת בדיקה ותיגור כמו בשלב 3.

### שלב 7.2: בחרו את מכונת המצבים הראשונה למימוש

בחרו קודם את הישות עם המצבים הפשוטה ביותר. אמתו את התבנית, ואז הרחיבו.

אם בפרויקט שלכם יש רק ישות אחת עם מצבים (מקרה נפוץ), השלב הזה טריוויאלי. אם יש יותר מאחת, התחילו עם זו שהמעברים שלה נוגעים בהכי מעט ישויות אחרות.

### שלב 7.3: יישור המתודות לפי התרשים

> For `<EntityName>`, compare `docs/design/state-diagram-<EntityName>.md` with the methods that already exist in `<EntityName>.cs` (they were written in step 5.4 and are listed in `docs/design/logic-map.md`). The diagram is the reference.
>
> First show me a table: every transition in the diagram, the method that implements it, and whether the source state, the guard and the actions match, differ or are missing. Also list every status change in the code that the diagram does not show, and ask me what to do with it. Wait for my answer.
>
> Then fix the code so that every transition has one method:
>
> - The method is named after the domain verb (`cancel()`, `lateCancel()`, `promoteFromWaitlist()`), NOT `update(...)`.
> - It first checks that the object is in the transition's source state and that the guard holds, with the `BR-n` in a comment. If not, it changes nothing and returns a Hebrew message.
> - It then changes the status and performs the transition's action and the exit and entry actions of the states.
> - Everything is written in C#. Save through the existing CRUD stored procedures, and when more than one row changes use `execute_transaction` in `SQL_CON`, so that everything is saved or nothing is. Do not add stored procedures with logic. Update the `Program` lists only after the save succeeded.
>
> Update `docs/design/logic-map.md`, build, and fix any errors.

### שלב 7.4: בדיקת קוד מכונת המצבים

התמקדו בשגיאות השקטות:

- **תנאי שמירה קיימים ונכונים.** לכל מעבר עם תנאי בתרשים, המתודה בודקת אותו בעצמה. ביטול מאוחר באמת בודק את גבול 24 השעות, ולא סומך על המסך שקרא לו.
- **מצב המקור נבדק.** אי אפשר לבטל הרשמה שכבר בוטלה, גם אם המסך הציג כפתור.
- **הכול או כלום.** מעבר שמשנה כמה שורות נשמר דרך `execute_transaction`. אם שחרור המקום או החזר הקרדיט נכשל, גם שינוי המצב לא נשמר.
- **אין שינויי מצב דרך עדכון רגיל.** שום מסך לא משנה את הסטטוס ישירות. שינויי מצב עוברים אך ורק דרך מתודות המעבר.
- **הרשימה בזיכרון תואמת לבסיס הנתונים.** הריצו SELECT על השורה דרך ה-MCP אחרי מעבר שבוצע מהממשק, והשוו למה שמוצג במסך.

### שלב 7.5: כפתור לכל מעבר

המסכים משלב 6 כבר כוללים כפתורי פעולה. עכשיו מוודאים שהם תואמים לתרשים:

> On `<EntityName>Panel.cs`, make the action buttons match `docs/design/state-diagram-<EntityName>.md`: one button per transition that a user triggers, with a Hebrew verb, and no control that edits the status directly. Enable a button only when the selected row is in the transition's source state. Each button calls the transition method, shows the Hebrew message if the transition was refused, and refreshes the list on success. Remove buttons that no longer match a transition.

חלק מהמעברים מופעלים על ידי המערכת (`promoteFromWaitlist` רץ כשמתפנה מקום, לא מכפתור): אלה לא מקבלים כפתורים בממשק; קוראים להם ממתודות מעבר אחרות.

### שלב 7.6: עברו על מסלולי המצבים

לכל מעבר, הריצו אותו מקצה לקצה דרך הממשק:

1. הכינו שורה במצב המקור (דרך נתוני הדמה או דרך מעבר אחר).
2. לחצו על כפתור הפעולה (או הפעילו את אירוע המערכת).
3. ודאו שהשורה נמצאת עכשיו במצב היעד, ושתופעות הלוואי בטבלאות האחרות אכן קרו.

למסלול הבדיקה המרכזי, בקשו מ-Claude:

> Use the mssql MCP to verify the state machine end-to-end:
>
> 1. SELECT the relevant rows BEFORE the transition.
> 2. After I trigger the transition through the UI, SELECT them again.
> 3. Compare and confirm both the state change and every documented side effect happened.

אם ההפרש לא תואם לדיאגרמת המצבים, המעבר באגי. תקנו את המתודה ובדקו שוב.

### מה בכוונה לא נכלל בשלב 7

- **בדיקת הדוחות**: שלב 8.
- **בדיקת התרחישים שנוגעים בכמה ישויות**: שלב 9.

---

## שלב 8: בדיקת הדוחות ושיפורם (שיעורי בית)

**לא נלמד בשיעור.** מתועד כאן כדי שתוכלו לבצע אותו בעצמכם.

**מה השלב הזה עושה:** בודק לעומק את הדוחות: החישובים נכתבו ב-C# בשלב 5.4, והמסכים נבנו בשלב 6.

**בסיום השלב יהיה לכם:** דוחות עם מסננים, שבדקתם את המספרים שלהם מול נתוני המקור.

לדוחות יש צורת ממשק שונה מ-CRUD: קריאה בלבד, עם פרמטרים (טווחי תאריכים, מסננים, רשימות נפתחות), והנתונים שהם מציגים **מצטברים** (ספירות, סכומים, אחוזים, קיבוצים), ולא שורות גולמיות. במסך יש מסננים למעלה וטבלת תוצאות מתחת, בלי כפתורי Save/Update/Delete.

**החישוב נשאר ב-C#.** לפי דרישות חלק ג׳, גם האגרגציות של דוח מורכב מתבצעות בקוד בלבד. לא כותבים Stored Procedure עם `GROUP BY`.

### שלב 8.1: איתור הדוחות והמתודות שלהם

> Read `docs/design/logic-map.md`, `docs/00e-use-cases.md` and `docs/00-requirements.md`, and list every report in our system. For each, name: the actor, the input parameters (date range, filter values), the columns shown, the grouping and the calculations, and the C# method that computes it. If a report has no method yet, or the method does not compute everything the requirement asks for, complete it in C# over the `Program` lists, following the rules of the other methods. Also name the panel that shows each report, and what is missing in it compared with the requirement.

בדקו את הרשימה מול כוונת הקבוצה שלכם. התחילו מהדוח הפשוט ביותר.

### שלב 8.2: השלמת מסך הדוח

אם מסך של דוח חסר, או שחסרים בו מסננים או עמודות:

> Complete `<ReportName>Panel.cs` (or generate it, with Designer and resx, if it does not exist): a read-only panel with: filter controls at the top matching the report method's parameters (DateTimePickers, ComboBoxes, etc.), a "Show report" button (label in Hebrew), and a DataGridView below. On click, the panel calls the report method in the entity class and binds the result to the grid. No calculations in the panel and no new stored procedures. RTL layout. Hebrew labels. No Save/Update/Delete buttons; this is read-only.
>
> Wire the panel into the home panel of the actor who uses this report (replacing a TODO button if one exists for it).

### שלב 8.3: אימות הדוח

הריצו אותו דרך הממשק. בדקו כמה שורות ידנית:

- בחרו שורה אחת מפלט הדוח.
- חזרו לנתוני המקור דרך ה-MCP (`SELECT * FROM <table> WHERE <criteria>`) וודאו ידנית שהחישוב המצטבר תואם.

אם המספרים שגויים, הבאג נמצא במתודת החישוב. הפנו את Claude לדרישה ולשורה שבדקתם, ובקשו ממנו לתקן את המתודה.

---

## שלב 9: בדיקת התרחישים המורכבים (שיעורי בית)

**לא נלמד בשיעור.** מתועד כאן כדי שתוכלו לבצע אותו בעצמכם.

חלק מה-UC נוגעים בכמה ישויות בפעולת משתמש אחת. "הרשמה לשיעור" היא הדוגמה הקלאסית: היא מפחיתה קרדיטים ב-`CustomerSubscription`, מגדילה את `registrationCount` ב-`ScheduleSlot` ויוצרת שורת `Registration`. כל אלה קורים, או שאף אחד לא.

הפעולות כבר כתובות ב-C# משלב 5.4, והמסכים שלהן נבנו בשלב 6. בשלב הזה בודקים אותן לעומק, ומשלימים מסך שחסר או לא מתאים לתרחיש.

### שלב 9.1: איתור התרחישים והמתודות שלהם

> Read `docs/design/logic-map.md` and `docs/00e-use-cases.md`, and list every use case whose main flow changes more than one entity in a single user action. For each, name: the C# method that performs it, the entities it changes, the conditions it checks with the `BR-n` behind each, and the panel that calls it, if there is one.
>
> Then check each method against the use case: every condition is checked before anything changes, every change in the main flow is there, the save goes through `execute_transaction`, and every exception in the use case has a Hebrew message. Show me what is missing and fix it in C#.

### שלב 9.2: בחרו קודם את ה-UC המרכזי ביותר

"התרחיש הראשון שרץ מקצה לקצה" צריך להיות זה שמפעיל את החלק הגדול ביותר של התחום שלכם: בדרך כלל הפעולה הנפוצה ביותר של השחקן הראשי. ברגע שהוא עובד, השאר עוקבים אחר אותה תבנית.

### שלב 9.3: השלמת המסך של התרחיש

אם המסך חסר, או שהוא לא הולך לפי שלבי התרחיש:

> Build the screen for the use case `<UC name>`, or correct the existing one: follow its main flow in `docs/00e-use-cases.md`, and look at the PDF pages of its screens listed there. Gather the user's input, call the existing method, show a Hebrew success message or the message the method returned, and refresh any visible lists so the change is immediately visible. No rules or calculations in the panel. Wire it under the home panel of the actor who performs this use case.

### שלב 9.4: הריצו את התרחיש מקצה לקצה

לכל תנאי (כל "מה אם זה נכשל"):

1. הכינו את תנאי הקדם (למשל רוקנו את הקרדיטים במנוי).
2. הפעילו את התרחיש דרך הממשק.
3. ודאו: הודעת השגיאה הנכונה בעברית מופיעה, ו**לא קרה שום שינוי חלקי בבסיס הנתונים** (הבדיקה החשובה ביותר: אמתו דרך ה-MCP).

למקרה המוצלח:

1. הכינו תנאי קדם תקינים.
2. הפעילו את התרחיש.
3. ודאו שכל העדכונים הצפויים קרו בבסיס הנתונים, ושהממשק משקף את המצב החדש.

---

## שלב 10: ליטוש הממשק עם Claude (שיעורי בית)

**לא נלמד בשיעור.** מתועד כאן כדי שתוכלו לבצע אותו בעצמכם.

העיצוב שבחרתם ב-5.5 א׳ כבר חל על כל המסכים. השלב הזה הוא למי שרוצה לתת למסך מסוים יותר מהתבנית: לוח בקרה עם מספרים גדולים, תצוגת יומן, כרטיסים במקום טבלה.

**רוצים רק צבעים, גופן או תפריט אחרים?** לא צריך את השלב הזה: פתחו שוב את `docs/design/design-picker.html`, בחרו והדביקו.

זה גם המסלול ל**סגירת הפער בין ה-wireframes של ה-UC שציירתם בעיצוב לבין איך שהאפליקציה באמת נראית.** אם wireframe הגדיר תצוגת לשוניות או רשת כרטיסים, כאן מפיחים בו חיים.

### שלב 10.1: החליטו מה ללטש

ליטוש הוא עניין של טעם. בחרו יעד: מסך אחד מרכזי (מסך הנחיתה או הדשבורד של התפקיד הראשי), או שדרוג ויזואלי עקבי בכל המסכים. אל תנסו לעשות את שניהם ב-Prompt אחד.

### שלב 10.2: הזינו ל-Claude את חומרי הגלם

‏Claude מעצב טוב יותר כשהוא רואה מה אתם רוצים, ולא מה שיש לכם. תנו לו:

- תיאור של התחום שלכם בשורה אחת ("אפליקציה לניהול סטודיו פילאטיס, אווירה אינטימית של קבוצות קטנות, קהל היעד נשים, צבעי המותג חמים ונשיים").
- צילום מסך של המסך הנוכחי (גררו לתוך שיחת Claude Code: הוא יודע לקרוא תמונות).
- ה-wireframe המתאים מתוך `order_management_use_case_diagram.html` (או מחלון ה-UC שלכם), אם קיים.
- מראה ייחוס שאתם אוהבים: צילום מסך מאפליקציה אחרת, מסגרת ב-Figma, קישור ל-Dribbble, כל דבר ש-Claude יכול לראות או להביא.

### שלב 10.3: בקשו עיצוב מחדש עם אילוצים

> Read `<EntityName>Panel.cs` and `<EntityName>Panel.Designer.cs`. Propose a redesign of this panel that:
>
> - Keeps all the existing controls and event handlers wired exactly as they are (no behavior changes)
> - Improves visual hierarchy, spacing and layout. Colors and fonts still come only from `Theme`; if something is missing there, add it to `Theme`, not to the panel
> - Stays RTL and Hebrew per `PATTERNS.md`
> - Targets the look-and-feel of [reference image or description]
>
> Show me the proposed Designer.cs changes first as a diff. Don't write yet; I want to see the design choices and approve them before they land.

### שלב 10.4: חזרו ושפרו

עיצוב ויזואלי כמעט אף פעם לא מדויק בניסיון הראשון. דיאלוג טיפוסי: "הכפתורים צמודים מדי", "השתמש בגוון ורוד בהיר יותר", "הגדל את הגופן בכותרות תצוגת הרשימה". כל סבב זול כי ל-Claude כבר יש את כל ההקשר.

### שלב 10.5: החילו באופן עקבי

ברגע שמסך אחד נראה נכון, הפכו את שפת העיצוב למפורשת כדי ששאר המסכים יירשו אותה:

> Document the layout choices we made for `<EntityName>Panel.cs` in the "Visual Design" section of `CLAUDE.md`, and move anything other screens can reuse into `Theme.cs`. Then apply the same rules to all the other panels in one pass.

אחרי זה, מסכים עתידיים ש-Claude ייצר יאמצו את שפת העיצוב בלי שתצטרכו לבקש שוב.

### ממה להימנע

- אל תשברו התנהגות בשם המראה. העיצוב מחדש נוגע ל-`Designer.cs` (פריסה) ול-`Theme.cs` (צבעים וגופנים), לא ל-`.cs` של המסך (לוגיקה).
- אל תחליפו תשתית ממשק באמצע הפרויקט (בלי קפיצות מ-WinForms ל-WPF כאן, כי זו כתיבה מחדש; ראו `ROADMAP.md`).
- אל תכניסו ספריות ממשק של צד שלישי (Telerik,‏ DevExpress) לפני שבדקתם אם WinForms רגיל יכול לשאת את השאיפה הוויזואלית. רוב הזמן הוא יכול.

---

## מה באמת מחוץ להיקף

מעבר לשלב 10, העבודה שנותרת בפרויקט סטודנטים כבר אינה מעקב אחר תבנית. אלה החלטות ספציפיות לפרויקט ועניינים תפעוליים:

- **פריסה לסביבת ייצור**: הפרדה בין סביבות פיתוח, בדיקות וייצור, וניהול מחרוזות חיבור לכל סביבה.
- **שגרת git קבוצתית**: ענפים, פתרון קונפליקטים, Pull Requests. ראו את [`GIT_GROUP_WORKFLOW`](./GIT_GROUP_WORKFLOW.md) למדריך הבסיסי.
- **הכנת ההגשה**: README, סרטון הדגמה, מסמך הליכה על המערכת.
- **כוונון ביצועים**, אם איכשהו תייצרו מספיק נתונים כדי שיהיה בזה צורך (לא סביר בפרויקט לימודי).

סטודנטים שהפנימו את שלבים 1–7 יעברו את שלבים 8–10 במהירות. סטודנטים שדילגו על שלבי הבדיקה יבלו את שארית הסמסטר באיתור שגיאות שקטות שהצטברו.
