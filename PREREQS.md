---
title: "מדריך הכנה לפני השיעור"
subtitle: "כל מה שצריך להתקין ולאמת לפני המפגש"
course: "ניתוח ועיצוב מערכות מידע, אוניברסיטת בן-גוריון, הנדסת תעשייה וניהול"
author: "מרצה: דוד קודיש"
lang: he
dir: rtl
---

# דרישות קדם: הכנה לשיעור

כל מה שבמסמך הזה חייב להיות מותקן ועובד **לפני** השיעור. ביצוע ההתקנות בכיתה מבזבז את הזמן של כולם וחוסם את שאר חברי הקבוצה שלכם.

**זמן משוער:** כ-45 דקות אם שום דבר לא נכשל. תכננו שעה ליתר ביטחון. הפעילו מחדש את המחשב לפני שאתם מתחילים.

## מה אנחנו מתקינים, ולמה

לפני שמתחילים, כדאי להבין מה כל כלי עושה. אתם לא מתקינים רשימה אקראית;
כל פריט ברשימה ממלא תפקיד מוגדר בשיעור:

| הכלי | לְמה הוא משמש |
|---|---|
| **VSCode** | העורך שבתוכו רץ Claude Code. כאן תעבדו כמעט כל השיעור. |
| **Claude Code** | הסוכן עצמו. הוא קורא את המסמכים שלכם, כותב את הקוד, ומריץ את ה-SQL. |
| **מנוי Claude Pro/Max** | בלעדיו הסוכן לא פועל. אין גרסה חינמית. |
| **Visual Studio** | לבנייה והרצה של אפליקציית ה-WinForms (F5), ולמעצב המסכים הגרפי. **לא** נערוך בו קוד: את זה Claude עושה. |
| **‎.NET SDK (גרסה 8 ומעלה)** | מה שמקמפל את קוד ה-C#. הפרויקט בנוי על ‎.NET 8, וגם SDK חדש יותר (למשל 10, שמגיע עם Visual Studio 2026) בונה אותו. |
| **‎.NET 8 Desktop Runtime** | מה שמריץ את האפליקציה אחרי שנבנתה. נפרד מה-SDK, וקל לשכוח אותו. |
| **בסיס נתונים** | Azure SQL (ברירת המחדל בקורס): שם יישמרו הטבלאות והנתונים של הקבוצה. |
| **SSMS** | כלי גרפי להצצה בבסיס הנתונים בעיניים שלכם. שימושי לאימות שמה ש-Claude עשה באמת קרה. |
| **Git** | **נדרש מכולם:** בשלב 1 של השיעור משכפלים (clone) איתו את פרויקט הדוגמה של הקורס. |
| **GitHub** | ניהול גרסאות ושיתוף בין חברי הקבוצה. **נדרש רק אם הקבוצה בחרה לעבוד עם git.** בשיעור נדגים אותו. |
| **uv** | מריץ חבילות Python. בשיעור הוא יפעיל את הרכיב שמחבר את Claude לבסיס הנתונים. |

**התמונה הגדולה:** VSCode ו-Claude Code הם מקום העבודה; Visual Studio ו-‎.NET בונים
ומריצים; בסיס הנתונים ו-SSMS מחזיקים ומציגים את הנתונים; Git מוריד את פרויקט הדוגמה, ו-GitHub (אם בחרתם בו) שומר הכול ומשתף.

---

## הגישה: קודם מקימים את Claude, ואז נותנים לו לעשות את השאר

התקנת כלי פיתוח תמיד מזמנת הפתעות: בעיות PATH, תלויות חסרות, התנגשויות גרסאות, ושגיאות התקנה סתומות. במקום להיאבק בזה לבד, תתקינו **רק שני דברים ידנית** (VSCode ו-Claude Code), ואז **תנו ל-Claude להתקין ולפתור את כל השאר**. כשמשהו נכשל, Claude נמצא שם כדי לקרוא את השגיאה ולתקן אותה, במקום שתחפשו stack traces בגוגל.

אז זרימת העבודה היא:

1. **חלק א׳, הקמה בסיסית (ידני):** VSCode + Claude Code + המנוי שלכם ל-Claude. כ-10 דקות.
2. **חלק ב׳, התקנה בעזרת Claude:** מדביקים Prompt אחד; Claude מתקין ומאמת את כל השאר (uv, ‎.NET, Visual Studio, SSMS ו-Git), ופותר תקלות תוך כדי.
3. **חלק ג׳, הקמת בסיס הנתונים:** **Azure SQL בענן**, המסלול המומלץ וברירת המחדל בקורס. חבר אחד מקים אותו לכל הקבוצה.
4. **חלק ד׳, קובצי הניתוח:** מוודאים שה-PDF של הקבוצה קריא ל-Claude.

אם אתם מעדיפים להתקין הכול ידנית, **נספח ההתקנה הידנית** בסוף המסמך מכיל את כל השלבים לכל כלי.

**🍎 עובדים על Mac?** התחילו בסעיף **"משתמשי Mac"** שמיד אחרי זה: קודם מקימים Windows במכונה וירטואלית, ואז הכול נעשה בתוכה.

---

# 🍎 משתמשי Mac: קודם Windows בתוך מכונה וירטואלית

האפליקציה שנבנה בשיעור היא אפליקציית Windows Forms, ו-Visual Studio ו-SSMS קיימים רק ל-Windows. על Mac היא לא תיבנה ולא תרוץ. לכן על Mac מתקינים **Windows בתוך מכונה וירטואלית (VM)**, ועושים בתוכה את **כל** ההכנה ואת **כל** השיעור, לפי ההוראות ל-Windows שבהמשך המסמך. גם VSCode ו-Claude Code מותקנים בתוך ה-VM, לא על ה-Mac.

**לפני שמתחילים, בדקו את ה-Mac שלכם:** תפריט Apple ‏←‏ **About This Mac**.

- **זיכרון (Memory):** צריך **16GB לפחות**. עם 8GB ה-VM איטי מדי לשיעור: עבדו על המחשב של חבר קבוצה עם Windows.
- **דיסק:** כ-**80GB פנויים**.
- **מעבד:** כתוב **Chip: Apple M…** (רוב המחשבים מ-2020 ואילך) או **Processor: Intel**. זה קובע איזו גרסת Windows מתקינים.

## M1. תוכנת VM

| התוכנה | מחיר | הערות |
|---|---|---|
| **VMware Fusion** | חינם | מוריד את Windows 11 בעצמו מתוך התוכנה. **ההמלצה שלנו.** |
| **UTM** | חינם | הקמה ידנית יותר: מורידים את Windows ומגדירים את החומרה לבד. |
| **Parallels Desktop** | בתשלום (ניסיון חינם ל-14 יום) | הפשוט ביותר להקמה, והפתרון היחיד ש-Microsoft מאשרת רשמית. |

- **‏Mac עם Apple M:** מתקינים **Windows 11 בגרסת ARM**. זו הגרסה היחידה שרצה על המעבדים האלה. Visual Studio,‏ ‎.NET ו-SSMS 22 עובדים עליה.
- **‏Mac עם Intel:** מתקינים Windows 11 רגיל (x64).

## M2. הגדרות ה-VM

- **זיכרון:** 8GB לפחות. **מעבדים:** 4. **דיסק:** 80GB.
- **רשת:** משאירים את ברירת המחדל (NAT / Shared). ה-VM יוצא לאינטרנט דרך ה-Mac, ולכן בדיקת פורט 1433 (ג2.5) רצה **בתוך** ה-VM, ואם צריך hotspot מחברים אליו את **ה-Mac**.
- **מפתח מוצר:** אפשר לדלג עליו בהתקנת Windows. ‏Windows יעבוד, עם תזכורת להפעלה.

## M3. מכאן: ההוראות ל-Windows, בתוך ה-VM

פתחו את Windows ב-VM ועשו בו את חלקים א׳ עד ד׳ בדיוק כמו שכתוב. ב-Prompt של חלק ב׳, Claude יזהה שזה Windows על ARM ויתקין את הגרסאות המתאימות.

**‏Mac עם Apple M עובד רק במסלול Azure:** ‏SQL Server Express לא רץ על Windows בגרסת ARM, ולכן המסלול החלופי (SQL Server מקומי) לא זמין לכם.

**קובצי ה-PDF והקבצים של הקבוצה:** גוררים אותם מה-Mac לתוך חלון ה-VM, או מגדירים תיקייה משותפת בהגדרות ה-VM.

**המקלדת:** בתוך ה-VM המקש **Control** של ה-Mac הוא Ctrl של Windows (לא Command), ומקשי F צריכים **fn**:

| פעולה | ‏🪟 Windows | ‏🍎 Mac, בתוך ה-VM |
|---|---|---|
| הרצת האפליקציה ב-Visual Studio | ‏`F5` | ‏`fn+F5` |
| עצירת ההרצה | ‏`Shift+F5` | ‏`fn+Shift+F5` |
| בנייה | ‏`Ctrl+Shift+B` | ‏`Control+Shift+B` |
| חיפוש בטקסט | ‏`Ctrl+F` | ‏`Control+F` |
| חלון הפקודות של VSCode | ‏`Ctrl+Shift+P` | ‏`Control+Shift+P` |
| התוספים של VSCode | ‏`Ctrl+Shift+X` | ‏`Control+Shift+X` |
| פתיחת PowerShell | מקש **Windows** ‏←‏ `powershell` | מקש **Command** ‏←‏ `powershell` (ב-VM הוא מקש ה-Windows) |

---

# חלק א׳: הקמה בסיסית (בצעו ידנית)

## א1. VSCode

הורדה: <https://code.visualstudio.com>. בחרו את מתקין ה-Windows (גרסת ה-user מספיקה).

התקינו עם הגדרות ברירת המחדל. כשהמתקין שואל על "Additional Tasks", סמנו:

- ✅ **Add "Open with Code" action to Windows Explorer file/directory context menu**
- ✅ **Add to PATH**

פתחו את VSCode פעם אחת כדי לוודא שהוא עולה.

## א2. מנוי Claude Pro או Max

‏Claude Code כלול גם ב-Pro וגם ב-Max, ואין צורך ברכישה נפרדת. **אין גרסה חינמית** של הסוכן; בלי מנוי, שום דבר בקורס הזה לא יעבוד.

1. היכנסו ל-<https://claude.ai>.
2. הירשמו או התחברו.
3. פרופיל ‏←‏ **Upgrade** ‏←‏ **Pro** (מספיק) או **Max** (מגבלות גבוהות יותר).
4. השלימו את התשלום.

## א3. תוסף Claude Code והתחברות

1. ב-VSCode, פתחו Extensions‏ (Ctrl+Shift+X).
2. חפשו **"Claude Code"** (מפורסם על ידי Anthropic) ‏←‏ **Install**.
3. פתחו את פאנל Claude Code (אייקון Claude בסרגל הצד, או Ctrl+Shift+P ‏←‏ "Claude Code: Sign In").
4. התחברו עם **אותו חשבון** שבו רכשתם את מנוי ה-Pro/Max. אשרו בדפדפן כשתתבקשו.

**אימות:** שלחו את ההודעה הבאה ב-Claude Code:

> hello, are you connected?

אתם אמורים לקבל תשובה. אם מופיע `no active subscription`, המתינו דקה-שתיים אחרי הרכישה, ואז התנתקו והתחברו מחדש.

ברגע ש-Claude עונה, ההקמה הבסיסית הושלמה. בכל השאר Claude יעזור לכם.

---

# חלק ב׳: תנו ל-Claude להתקין את השאר

פתחו תיקייה ב-VSCode (בשלב הזה כל תיקייה ריקה מתאימה; את תיקיית הפרויקט האמיתית תיצרו במהלך השיעור). בפאנל של Claude Code, הדביקו את ה-Prompt הבא:

> Help me install and verify the development tools for a course. I'm on Windows. If this is Windows on ARM (for example a virtual machine on a Mac), install the ARM64 build of every tool. For each tool, first check whether it's already installed (and the right version); if not, install it (prefer `winget` and run the command for me), then verify. If a tool needs a GUI installer you can't drive, give me the exact steps and wait while I do it, then help me verify and troubleshoot. Work through them one at a time and tell me the status of each.
>
> The tools:
>
> 1. **uv** (Astral's Python runner, package id `astral-sh.uv`). Verify `uvx --version` works.
> 2. **.NET SDK, version 8 or later.** Our project targets .NET 8 (`net8.0-windows`), and any SDK from 8 up builds it, including the .NET 10 SDK that Visual Studio 2026 installs. Verify with `dotnet --list-sdks`: at least one SDK of version 8 or higher. Do NOT install the .NET 8 SDK if a newer SDK is already there.
> 3. **.NET 8 Windows Desktop Runtime.** Separate from the SDK, and required to run our .NET 8 app even when the SDK is newer. Verify `dotnet --list-runtimes` shows `Microsoft.WindowsDesktop.App 8.x`. If missing, install it with `winget install Microsoft.DotNet.DesktopRuntime.8`.
> 4. **Visual Studio Community** with the ".NET desktop development" workload, **2022 or 2026, either is fine**. If I already have Visual Studio 2022 installed, do NOT make me upgrade: just verify the ".NET desktop development" workload is present and add it via the VS Installer if it is missing. Only install 2026 if I have no Visual Studio at all. This is a large GUI install: guide me and help me pick the right workload.
> 5. **SQL Server Management Studio (SSMS)**: any recent version works (20, 21, 22). We use it to connect to the course database. If SSMS is already installed from a previous course, just verify it opens; do not reinstall or upgrade it.
> 6. **Git** (package id `Git.Git`): required for everyone, because in class we clone the course's sample project with `git clone`. Install any recent version and verify `git --version` in a new terminal.
> 7. **SQL Server Express**: ONLY if I tell you we are taking the local route. Ask me first: our group is either using Azure SQL in the cloud (the course default, in which case skip this entirely) or a local SQL Server Express instance. If I confirm the local route, first check whether SQL Server is ALREADY installed (`Get-Service MSSQL*` and the registry key `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL`) and list what you find. Do not install a second instance if a usable one already exists; tell me which existing instance to use instead.
>
> After each install, run the verification command and tell me if it passed. If anything fails, diagnose it before moving on. At the end, give me a summary table of what's installed and what (if anything) still needs my attention.

‏Claude יעבור על הרשימה, יריץ פקודות `winget`, יבדוק גרסאות, ויפתור כל תקלה שתצוץ. תנו לו להוביל, וענו על השאלות שלו כשהוא שואל.

**מה Claude יכול ומה לא יכול לעשות כאן:**

- ✅ להתקין uv,‏ ‎.NET SDK,‏ ‎.NET Desktop Runtime ו-Git דרך `winget` ולאמת אותם.
- ✅ לקרוא הודעות שגיאה ולתקן בעיות PATH, גרסאות ותלויות.
- ⚠️ ל-Visual Studio ול-SSMS יש מתקינים גרפיים גדולים. Claude יכול להפעיל אותם דרך `winget` או להנחות אתכם בהורדה, אבל אתם תלחצו על אשף ההתקנה. Claude יעזור לאמת את התוצאה.

> **‏Visual Studio 2026 ו-‎.NET:** ‏VS 2026 מתקין את ה-SDK של ‎.NET 10. זה בסדר גמור: הוא בונה
> את פרויקט ה-‎.NET 8 שלנו בלי שום שינוי. מה שעדיין צריך בנוסף הוא ה-**‎.NET 8 Desktop Runtime**
> (פריט 3 ב-Prompt), שבלעדיו האפליקציה לא תעלה.

---

# חלק ג׳: הקמת בסיס הנתונים

**הקורס מניח Azure SQL**, וזה המסלול שהסדנה עוברת בו. בסיס נתונים אחד בענן, משותף לכל
הקבוצה: כולם עובדים מול אותם נתונים, מכל מקום. חבר אחד מקים אותו, והשאר מקבלים את פרטי החיבור.

**למה Azure:** בפרויקט קבוצתי כולם צריכים לעבוד מול אותם נתונים. בסיס נתונים מקומי יושב על
מחשב של חבר אחד, ולכן קשה מאוד לעבוד עליו כקבוצה: לכל אחד יש עותק נפרד, צריך להריץ מחדש את
הסקריפטים אצל כל אחד, ואי אפשר להדגים את המערכת על נתונים משותפים. בנוסף, ההתקנה המקומית היא
מקור התקלות הנפוץ ביותר בשיעור (TCP/IP מכובה כברירת מחדל, שמות Instance שונים בין מחשבים).

| | **Azure SQL (ברירת המחדל)** |
|---|---|
| בסיס נתונים משותף לכל הקבוצה | ✅ כולם רואים את אותם נתונים |
| התקנה מקומית | אין (רק SSMS) |
| עבודה מהבית / מהאוניברסיטה | עובד מכל מקום (מהקמפוס: ראו ג2.5) |
| הקמה | כ-15 דקות בפורטל, פעם אחת לקבוצה |
| עלות | חינם (Azure for Students + בסיס הנתונים החינמי של Azure SQL) |
| תקלה אופיינית | כלל Firewall שלא נשמר |

> **‏SQL Server מקומי** עדיין אפשרי, אבל הוא לא המסלול שהסדנה עוברת בו. מתאים רק אם אין לכם
> גישה ל-Azure for Students, או אם אין דרך לעבוד מול הענן מהרשת שלכם. ההוראות שלו נמצאות
> בסוף החלק הזה (**מסלול חלופי**). בכל מקרה, בחרו מסלול אחד לכל הקבוצה.

**מתי לבצע:** לפני השיעור, במסגרת הכנת דרישות הקדם. בסיס הנתונים חייב להתקיים כבר בתחילת השיעור: בשלב 1 נחבר אליו את Claude Code.

---

# Azure SQL: הקמת בסיס הנתונים של הקבוצה

בסיס הנתונים המשותף של הקבוצה יושב על Azure SQL: שרת SQL בענן שעובד בדיוק כמו ה-SQL Server המקומי שאתם מכירים מקורסים קודמים, אבל לא דורש שום התקנה מקומית ונגיש לכל חברי הקבוצה בלי VPN ובלי הגדרות רשת.

**מי מבצע:** חבר קבוצה אחד יוצר את בסיס הנתונים. כל השאר מקבלים ממנו את פרטי החיבור בסוף שלב ג2.

## ג1. הרשמה ל-Azure for Students (רק יוצר בסיס הנתונים)

1. היכנסו ל-<https://azure.microsoft.com/en-us/free/students/>
2. לחצו **Start free** והתחברו עם המייל המוסדי שלכם (‎.ac.il).
3. מיקרוסופט מאמתת את מעמד הסטודנט לפי דומיין המייל. **אין צורך בכרטיס אשראי.** אם מבקשים מכם כרטיס, אתם בעמוד הלא נכון: אתם צריכים את מסלול הסטודנטים.
4. אחרי האימות יהיה לכם מנוי Azure for Students עם קרדיט של 100$ לשימוש במהלך 12 החודשים הראשונים. בסיס הנתונים שנקים בשלב ג2 הוא **בסיס הנתונים החינמי** של Azure SQL, כך שהוא לא צורך את הקרדיט.

> **שימו לב לשם המנוי.** יש גם מנוי בשם **Azure for Students Starter**, ולפי מיקרוסופט הוא לא
> תומך בבסיס הנתונים החינמי. אם זה המנוי שקיבלתם (השם מופיע בפורטל תחת Subscriptions),
> הירשמו ל-Azure for Students הרגיל.

## ג2. יצירת בסיס הנתונים ב-Azure SQL

בפורטל של Azure‏ (portal.azure.com):

1. שורת החיפוש העליונה ‏←‏ **SQL databases** ‏←‏ **‎+ Create**
2. **בראש העמוד מופיע באנר של הצעת החינם** ("Want to try Azure SQL Database for free?").
   לחצו **Apply offer**. ודאו שמופיע **"Free offer applied!"** לפני שממשיכים: זה מה שהופך
   את בסיס הנתונים לחינמי.
3. מלאו:
   - **Resource group:** לחצו "Create new" ‏←‏ קראו לו `sad-groupname-rg`
   - **Database name:** בחרו שם תיאורי (למשל `sharona_pilates`). **רשמו אותו.**
   - **Server:** לחצו "Create new":
     - **Server name:** חייב להיות ייחודי גלובלית, למשל `sad-groupname-sql`. זה יהפוך ל-`<servername>.database.windows.net`. **רשמו אותו.**
     - **Location:** אזור שהמנוי שלכם מאפשר. ב-Azure for Students מותרים בדרך כלל רק כמה אזורים, והם שונים מסטודנט לסטודנט. כדי לראות אותם: חפשו בפורטל **Policy** ‏←‏ **Assignments** ‏←‏ **Allowed resource deployment regions**, והסתכלו על הערך של **Allowed locations**. אם West Europe ברשימה, בחרו בו. אם לא, בחרו אזור אחר מהרשימה, עדיף באירופה.
     - **Authentication:** בחרו SQL authentication.
     - **Admin login:** בחרו שם משתמש (**לא** `admin` ולא `root`: הם חסומים). **רשמו אותו.**
     - **Password:** בחרו סיסמה חזקה. **רשמו אותה.**
     - לחצו **OK**.
   - **Compute + storage:** אחרי Apply offer הוא כבר מוגדר להצעת החינם. אל תשנו אותו.
   - אם מופיעה האפשרות **"Behavior when free limit reached"**, השאירו **Auto-pause the database until next month**: כך אף פעם לא תחויבו.
4. **לשונית Networking:** Connectivity method: Public endpoint. הגדירו **"Allow Azure services and resources to access this server"** ‏←‏ Yes.
5. **Review + create** ‏←‏ **Create**. המתינו כ-3 דקות.
6. בסיום הפריסה לחצו **Go to resource** ‏←‏ לחצו על קישור **שם השרת** ‏←‏ **Networking** בסרגל הצד ‏←‏ תחת Firewall rules לחצו **‎+ Add a firewall rule**: שם הכלל `allow-all`, ‏Start IP‏ `0.0.0.0`, ‏End IP‏ `255.255.255.255`. לחצו OK ואז **Save**.

עכשיו יש בידיכם ארבעה ערכים לשיתוף עם חברי הצוות (שתפו בצ׳אט פרטי, **לעולם לא ב-git**):

- **Server:** `<servername>.database.windows.net`
- **Database:** שם בסיס הנתונים
- **User:** ה-admin login
- **Password:** סיסמת ה-admin

## ג2.5. בדיקת פורט 1433: **בצעו מהרשת של האוניברסיטה**

‏Azure SQL מקבל חיבורים **רק בפורט 1433**. ברשת הסטודנטים של האוניברסיטה הפורט הזה
חסום ליציאה, ולכן בסיס נתונים שמתחבר מצוין מהבית פשוט לא נפתח מהכיתה. לא מ-SSMS,
ולא מ-Claude Code.

**זו הייתה התקלה מספר אחת בשיעור הקודם**, והיא מתחזה לתקלת MCP: ההתקנה מצליחה,
השרת עולה, וכל קריאה נכשלת בטיים-אאוט. החלפת שרת ה-MCP לא תעזור: הבעיה היא הרשת.

**בדקו את זה מראש, כשאתם על הרשת שבה תשבו בשיעור.** ב-PowerShell:

```powershell
Test-NetConnection <servername>.database.windows.net -Port 1433
```

הסתכלו על השורה האחרונה:

- `TcpTestSucceeded : True`: הדרך פתוחה. אתם מסודרים.
- `TcpTestSucceeded : False`: הפורט חסום ברשת הזו. **אל תגיעו לשיעור בלי פתרון.**

> **הפתרון: נקודה חמה (hotspot) מהטלפון.** חברו את המחשב לשיתוף האינטרנט של הטלפון
> במקום לרשת האוניברסיטה, והריצו שוב את הבדיקה. כך הקבוצות שנתקעו פתרו את זה בשיעור.
> נפח הנתונים זניח: תעבורת ה-SQL היא טקסט, וגם Claude Code עצמו קל.
>
> מספיק שהמחשב **שמריץ את Claude** יהיה על ה-hotspot. אם אתם ממילא עובדים בשיטת
> "אחד מריץ, השאר בודקים" (מומלץ, ראו את סעיף המכסה), זה טלפון אחד לכל הקבוצה.
>
> **בדקו שהטלפון שלכם יודע לשתף אינטרנט לפני השיעור**, ושהבדיקה למעלה מחזירה `True`
> דרכו. בחלק מהמסלולים הסלולריים שיתוף האינטרנט כבוי כברירת מחדל.

**רשת קווית, VPN או רשת סגל** עשויות להתנהג אחרת מהרשת האלחוטית של הסטודנטים.
הבדיקה תקפה רק לרשת שממנה הרצתם אותה: הריצו אותה על הרשת שבה תעבדו בפועל.

**אם אין לכם hotspot זמין:** עדיין תוכלו לעבוד: ראו את המסלול החלופי (SQL Server מקומי)
למטה. הוא לא דורש רשת בכלל, אבל אין בו בסיס נתונים משותף לקבוצה. זו החלטה שכדאי
לקבל **לפני** השיעור, לא באמצעו.

---

## ג3. אימות החיבור מ-SSMS

1. פתחו את SSMS.
2. בחלון ההתחברות מלאו:
   - **Server Name:** `<servername>.database.windows.net`
   - **Authentication:** SQL Server Authentication
   - **User name:** ה-admin login
   - **Password:** סיסמת ה-admin
   - **Encryption:** ‏Mandatory (ברירת המחדל) או Strict
   - סמנו **Trust server certificate** ✅

   (בגרסאות ישנות של SSMS ההגדרות האלה נמצאות תחת **Options**, ושם ההצפנה היא תיבת סימון בשם **Encrypt connection**.)
3. פתחו שאילתה חדשה והריצו:

```sql
SELECT @@VERSION;
SELECT name FROM sys.databases;
```

**התוצאה הצפויה:** פרטי גרסה שמציינים Azure SQL, ובסיס הנתונים שלכם ברשימה.

אם אתם מקבלים **timeout** בחיבור, יש שתי סיבות אפשריות, וכדאי להבדיל ביניהן:

- **מהבית:** כמעט תמיד כלל ה-Firewall ב-Azure לא נשמר. חזרו לשלב ג2 סעיף 6.
- **מהאוניברסיטה:** כמעט תמיד פורט 1433 חסום. ראו ג2.5. ‏SSMS ו-Claude Code משתמשים באותו פורט בדיוק, ולכן אם SSMS לא מתחבר מהקמפוס, גם ה-MCP לא יתחבר.

סיימתם את חלק ג׳. עברו לסעיף **ג4, חשבון GitHub** (אם הקבוצה עובדת עם git), או ישר ל**חלק ד׳**.

---

# מסלול חלופי: SQL Server Express מקומי

בצעו את המסלול הזה **רק אם הקבוצה לא עובדת עם Azure**. כאן כל חבר קבוצה מתקין מופע SQL Server משלו, ולכל אחד יהיה עותק נפרד של בסיס הנתונים.

## ג1-מ. קודם כול: לבדוק אם כבר מותקן אצלכם SQL Server

**אל תתקינו לפני שבדקתם.** בשיעור הקודם כמה סטודנטים לא ידעו שכבר מותקן אצלהם
SQL Server מקורס קודם, התקינו מופע (Instance) שני, ואז לא ידעו לאיזה מהם להתחבר.
מופע שני לא מזיק, אבל הוא יוצר בלבול: לכל מופע יש בסיסי נתונים משלו, ואם תתחברו
לזה הלא נכון, הטבלאות שלכם פשוט "ייעלמו".

הדביקו ב-Claude Code:

> Check whether SQL Server is already installed on this Windows machine, before I install anything. List every installed instance with its service name, instance name, version, and whether the service is currently running: use `Get-Service MSSQL*` and the registry key `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL`. Then tell me clearly: do I already have a usable SQL Server instance, or do I need to install one? If I already have one, do NOT tell me to install another; recommend which existing instance to use and why. If I have several, explain the difference between them and recommend one.

- **אם Claude מצא מופע קיים:** מצוין, אל תתקינו כלום. עברו לשלב ג2-מ.
- **אם לא נמצא מופע:** התקינו לפי השלבים הבאים.

### התקנה (רק אם אין לכם מופע קיים)

> **אל תנסו להתקין עם `winget install`.** בדקנו: המתקין של SQL Server הוא "מוריד"
> שפותח חלון גרפי, ו-winget לא מצליח להריץ אותו בשקט. התוצאה היא כישלון עם
> `Access to the path ... is denied` או התקנה שנתקעת. השתמשו באחת משתי הדרכים למטה.

#### דרך א׳: התקנה גרפית (הפשוטה)

1. היכנסו ל-<https://www.microsoft.com/en-us/sql-server/sql-server-downloads>
2. גללו ל-**Express** ולחצו **Download now** (הגרסה העדכנית היא SQL Server 2025 Express; גם 2022 מתאימה)
3. הריצו את קובץ ההתקנה ובחרו **Basic**, האפשרות הפשוטה והמהירה ביותר
4. בסיום ההתקנה יוצג מסך סיכום עם **Instance Name** (בדרך כלל `SQLEXPRESS`).
   **רשמו את שם ה-Instance**: תצטרכו אותו בכל שאר המדריכים.

#### דרך ב׳: התקנה אוטומטית עם Claude (חוסכת חלק משלב ג2-מ)

הדרך הזו מפעילה את TCP/IP כבר בזמן ההתקנה, כך שתצטרכו רק לקבוע פורט קבוע אחר כך.
הדביקו ב-Claude Code:

> Install SQL Server 2022 Express unattended on this Windows machine. Do NOT use `winget install` for it: its bootstrapper opens a GUI and winget cannot drive it silently.
>
> Instead: download `https://download.microsoft.com/download/5/1/4/5145fe04-4d30-4b85-b0d1-39533663a2f1/SQL2022-SSEI-Expr.exe` to `C:\temp\sqlsetup`, run it with `/Action=Download /MediaPath=C:\temp\sqlmedia /MediaType=Core /Quiet` to fetch the full media, extract the resulting `SQLEXPR_x64_ENU.exe` with `/Q /X:C:\temp\sqlextract`, then run `C:\temp\sqlextract\setup.exe` **elevated** with these arguments:
>
> `/Q /ACTION=Install /FEATURES=SQLEngine /INSTANCENAME=SQLEXPRESS /SQLSYSADMINACCOUNTS="<my Windows user>" /TCPENABLED=1 /UPDATEENABLED=0 /IACCEPTSQLSERVERLICENSETERMS`
>
> Ask me for my Windows username first (`whoami`) and use it for `/SQLSYSADMINACCOUNTS`, otherwise I will not be able to log in. Launch the elevated step with `Start-Process ... -Verb RunAs` and tell me to approve the UAC prompt. When setup finishes, report the exit code and confirm the `MSSQL$SQLEXPRESS` service is running. If the download link no longer works, tell me and fall back to the graphical install.

**זמן צפוי:** כ-10 דקות, רובן הורדה (כ-270MB).

> **גם אחרי `/TCPENABLED=1` עדיין צריך את שלב ג2-מ.** ההתקנה מפעילה TCP/IP, אבל משאירה
> **פורט דינמי** שמשתנה בכל הפעלה מחדש של השירות, וכתובת שמשתנה שוברת את `.mcp.json`.
> שלב ג2-מ קובע פורט **קבוע** (14330). בדקנו את זה על מחשב נקי: אחרי ההתקנה הפורט היה
> 51466, ורק אחרי קביעת הפורט הקבוע החיבור היה יציב.

> **מהו "Instance"?** אפשר להתקין כמה עותקים נפרדים של SQL Server על אותו מחשב.
> כל עותק כזה נקרא Instance, יש לו שם משלו (`SQLEXPRESS`,‏ `SQLEXPRESS01`,‏ `SQLEXPRESS02`…),
> והוא מחזיק **בסיסי נתונים נפרדים משלו**. לכן חשוב לדעת באיזה מופע אתם עובדים:
> טבלה שיצרתם במופע אחד לא תופיע באחר.

## ג2-מ. הפעלת TCP/IP (כדי ש-Claude יוכל להתחבר לבסיס הנתונים)

**למה זה נדרש:** בהמשך השיעור Claude Code יתחבר לבסיס הנתונים בעצמו ויריץ עליו SQL:
יצירת טבלאות, הרצת שאילתות וכו׳. הכלי שהוא משתמש בו לשם כך יודע לדבר רק בפרוטוקול
**TCP**, ומופעי SQL Express מגיעים עם TCP/IP **מכובה כברירת מחדל**.

התוצאה המבלבלת: **SSMS יתחבר בלי בעיה, אבל Claude לא יצליח**, כי SSMS משתמש בערוץ
פנימי אחר (Shared Memory) שלא דורש TCP. לכן חשוב לבצע את השלב הזה עכשיו, גם אם
החיבור מ-SSMS עובד לכם מצוין.

הדביקו ב-Claude Code:

> Enable TCP/IP on my local SQL Server instance so a TCP-based client can connect to it.
>
> First, discover the instances yourself; do not ask me for the name. Read `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL` and run `Get-Service MSSQL*` to list every instance and its service state.
>
> If there is exactly one instance, use it. If there is more than one, show me a short table of them (instance name, version, running or stopped) and recommend which to use (prefer one that is running and is a SQL Server Express edition), then ask me to confirm before changing anything.
>
> For the chosen instance, check TCP/IP under `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\<instance key>\MSSQLServer\SuperSocketNetLib\Tcp`. If it is disabled, enable it, set a static port of 14330 on IPAll, clear TcpDynamicPorts, and restart that instance's service. This needs an elevated PowerShell: launch it with `Start-Process powershell.exe -Verb RunAs` and tell me to approve the UAC prompt.
>
> When you are done, tell me three things I need to write down: the instance name, the port, and confirmation that the service is running.

## ג3-מ. אימות החיבור מ-SSMS

1. פתחו את SSMS.
2. התחברו:
   - **Server Name:** `localhost\SQLEXPRESS` (או שם ה-Instance שלכם)
   - **Authentication:** Windows Authentication
   - **Encryption:** ‏Mandatory (ברירת המחדל)
   - סמנו **Trust server certificate** ✅
3. פתחו שאילתה חדשה והריצו:

```sql
SELECT @@VERSION;
```

**התוצאה הצפויה:** פרטי גרסה של SQL Server. אם ההתחברות נכשלת, ודאו שהשירות רץ:
`Get-Service MSSQL*` ב-PowerShell. הוא אמור להיות **Running**.

ארבעת ערכי החיבור שלכם במסלול הזה: השרת הוא `localhost\<instance>`, בסיס הנתונים
ייווצר בשלב 4 של השיעור, והאימות הוא Windows Authentication (בלי שם משתמש וסיסמה).

---

## ג4. חשבון GitHub (רק לקבוצות שבחרו לעבוד עם git)

‏Git עצמו מותקן אצל כולם (בשביל שכפול פרויקט הדוגמה), אבל **עבודה קבוצתית עם git ו-GitHub אינה חובה בקורס**. בסדנה נדגים איך עובדים איתו בקבוצה (commit,‏ push,‏ pull), וקבוצה
שבוחרת להמשיך איתו צריכה מקום משותף לניהול גרסאות הפרויקט: סקריפטי הסכמה, קוד ה-C#
והמסמכים. ברירת המחדל לכך היא GitHub. **אם הקבוצה שלכם בחרה לעבוד עם git, הסעיף הזה חובה
לכל חבר קבוצה.** אם לא, דלגו לחלק ד׳.

> **עם איזה מייל נרשמים?** כל מייל מתאים. אם כבר יש לכם חשבון, השתמשו בו. אם לא, עדיף מייל אישי, כי החשבון יישאר שלכם גם אחרי הלימודים. **אין צורך ב-GitHub Education:** החשבון החינמי מספיק למאגר פרטי עם כל חברי הקבוצה. אם תרצו בכל זאת את הטבות הסטודנטים, הוסיפו את המייל האוניברסיטאי לאותו חשבון, ואל תפתחו חשבון שני.

> **שימו לב להבדל:** את **חשבון ה-Claude** אתם עשויים לחלוק בקבוצה, אבל **חשבון GitHub הוא אישי לכל אחד**.
> אלה שני דברים נפרדים לגמרי: Claude הוא הכלי שכותב את הקוד, ו-GitHub הוא המקום שבו הקוד נשמר.
> ההתחברות ל-GitHub נשמרת **על המחשב שלכם**, לא בתוך Claude, ולכן כל אחד מכם מבצע את שלב ג4-4 על המחשב שלו,
> עם חשבון ה-GitHub שלו, גם אם כולכם מחוברים לאותו חשבון Claude.

- הורדת פרויקט הדוגמה של הקורס **לא** דורשת חשבון (הוא ציבורי).
- אבל העלאת קוד ל-repository של הקבוצה, או הוספה כ-collaborator, **כן** דורשת חשבון.
- שיטת העבודה של "מקור האמת נמצא ב-git" (שינויי סכמה נכנסים לקובצי `.sql`, מבצעים commit, חברי הצוות מושכים ומריצים מחדש) עובדת רק כשיש remote משותף.

### ג4-1. כל חבר קבוצה פותח חשבון משלו

היכנסו ל-<https://github.com> ולחצו **Sign up**. חינם.

**רשמו לעצמכם את שם המשתמש (username) שבחרתם**: חבר הקבוצה שיוצר את ה-repository
יצטרך את שמות המשתמש של כולם כדי להזמין אתכם.

### ג4-2. חבר אחד יוצר את ה-repository ומזמין את השאר

**רק חבר קבוצה אחד מבצע את זה.** הוא יהיה הבעלים של ה-repository.

1. ב-GitHub לחצו על ה-**+** בפינה הימנית העליונה ‏←‏ **New repository**
2. **Repository name:** למשל `sad-groupname`
3. סמנו **Private** (הפרויקט שלכם לא צריך להיות ציבורי)
4. **אל תסמנו** "Add a README file": אתם כבר תעלו קבצים משלכם
5. לחצו **Create repository**
6. העתיקו את הכתובת שמופיעה (למשל `https://github.com/username/sad-groupname.git`) ושתפו אותה עם הקבוצה

**עכשיו מזמינים את שאר חברי הקבוצה:**

7. בתוך ה-repository, לחצו על **Settings** (בסרגל העליון של ה-repository, לא של החשבון)
8. בתפריט הצד השמאלי לחצו **Collaborators**
9. ייתכן שתתבקשו להזין שוב את הסיסמה שלכם: זו בדיקת אבטחה רגילה
10. לחצו על הכפתור **Add people**
11. הקלידו את **שם המשתמש ב-GitHub** של חבר הקבוצה (לא את המייל שלו, אלא אם הוא רשום איתו), בחרו אותו מהרשימה ולחצו **Add to this repository**
12. חזרו על שלבים 10–11 לכל חבר קבוצה

### ג4-3. כל שאר החברים מאשרים את ההזמנה

**זה השלב שהכי הרבה אנשים מפספסים.** הזמנה שלא אושרה = אין גישה.

כל מי שהוזמן צריך:

1. להיכנס למייל שאיתו נרשם ל-GitHub ולחפש הודעה בנושא *"invited you to collaborate"*
2. ללחוץ על **Accept invitation**

לחלופין, אפשר לאשר ישירות דרך <https://github.com/notifications> או בכתובת
`https://github.com/<owner>/<repo>/invitations`.

### ג4-4. כל חבר מגדיר את ההזדהות על המחשב שלו

כדי שתוכלו להעלות קוד (push), המחשב שלכם צריך להוכיח ל-GitHub מי אתם.
הדרך הפשוטה ביותר היא **GitHub CLI**: כלי שורת פקודה של GitHub שמבצע את כל תהליך
ההתחברות דרך הדפדפן, בלי סיסמאות ובלי מפתחות SSH.

**תנו ל-Claude לעשות את זה עבורכם.** הדביקו ב-Claude Code:

> Set up GitHub authentication on this Windows machine so I can push to a private repository. Install GitHub CLI with `winget install GitHub.cli` if it is not already installed. Then run `gh auth login` for me and walk me through the prompts; I want to authenticate through the browser. Tell me exactly what to click. Afterwards, run `gh auth status` to confirm it worked, and set my git identity with `git config --global user.name` and `git config --global user.email` (ask me for the name and the email address I used for my GitHub account). Finally confirm which GitHub user I am authenticated as.

**מה יקרה בפועל:** ייפתח לכם הדפדפן עם קוד בן שמונה תווים. תדביקו את הקוד, תאשרו,
והחלון ייסגר. מכאן והלאה כל `git push` מהמחשב הזה יעבוד בלי סיסמה.

> **חשוב, הזדהות אישית:** ודאו ש-Claude מגדיר את **השם והמייל שלכם** ב-`git config`,
> ולא של חבר קבוצה אחר. זה מה שקובע את שם הכותב שיופיע לצד כל commit, וכך רואים
> בהיסטוריה מי עשה מה. אם כולכם עובדים תחת אותו חשבון Claude, קל לפספס את זה.

**אם אתם מעדיפים לעשות זאת ידנית:** פתחו PowerShell (מקש **Windows** ‏←‏ הקלידו
`powershell` ‏←‏ **Enter**) והריצו:

```powershell
winget install GitHub.cli
gh auth login
git config --global user.name "השם שלכם"
git config --global user.email "המייל שלכם ב-GitHub"
gh auth status
```

ב-`gh auth login` בחרו: **GitHub.com** ‏←‏ **HTTPS** ‏←‏ **Yes** (אימות עם פרטי ה-git) ‏←‏
**Login with a web browser**. העתיקו את הקוד שמוצג, לחצו Enter, ואשרו בדפדפן.

---

# חלק ד׳: קובצי הניתוח של הקבוצה (PDF)

בשלב 2 של השיעור Claude ימיר את המסמך של חלק ב׳ ל-markdown. צריך **רק אותו**: הוא
מצטבר וכולל את חלק א׳ המתוקן. כמה דקות
הכנה כאן חוסכות שעה בכיתה.

## ד1. ל-PDF שלכם חייבת להיות שכבת טקסט

יש שני סוגי PDF שנראים זהים לחלוטין על המסך:

| | מה זה | מה Claude עושה איתו |
|---|---|---|
| **PDF עם שכבת טקסט** | נוצר על ידי **ייצוא** מ-Word,‏ Google Docs או Visual Paradigm | קורא את הטקסט ישירות: מהיר וזול |
| **PDF שהוא תמונות** | סריקה, צילום מהטלפון, או "הדפסה" לתמונה | חייב **להסתכל על כל עמוד כתמונה**, אחד-אחד |

הסוג השני הוא שהפך את שלב 2 לשעה וחצי אצל אחת הקבוצות בשיעור הקודם, ובדרך שרף גם
את מכסת הטוקנים שלהם.

**הבדיקה, עשר שניות:** פתחו את ה-PDF, נסו **לסמן שורת טקסט עם העכבר**, או חפשו בו מילה
ב-`Ctrl+F`. אם אי אפשר לסמן ואי אפשר לחפש, זה PDF של תמונות, ויש לייצא אותו מחדש.

## ד2. איך מייצאים נכון

- **Word:** ‏File ‏←‏ **Save As** (או Export ‏←‏ Create PDF) ‏←‏ בחרו `PDF` ברשימת סוגי הקובץ.
  **אל** תשתמשו ב-`Print` ‏←‏ "Microsoft Print to PDF" אם אפשר להימנע: הוא לפעמים מייצר עמודי תמונה.
- **Google Docs:** ‏File ‏←‏ Download ‏←‏ **PDF Document**.
- **Visual Paradigm:** ‏Project ‏←‏ Export ‏←‏ **PDF**.
- **סריקה של תדפיס:** לא מתאים. מצאו את הקובץ המקורי.

## ד3. הביאו גם את קובץ המקור

שימו ב-`docs/`, לצד ה-PDF, גם את **קובץ ה-Word המקורי** (`.docx`) של חלק ב׳.
‏Claude קורא `.docx` ישירות ובזול, וזו רשת הביטחון הטובה ביותר אם משהו ב-PDF יוצא עקום.

**התרשימים הם חריג ונשארים תמונות.** זה בסדר גמור ומצופה. הם ממילא מעטים
(תרשימי ה-Use Case ותרשים המחלקות; תרשימי מצבים יתווספו רק בחלק ג׳), ו-Claude יפתח רק את העמודים שלהם.
מה שחייב להיות טקסט אמיתי הוא הגוף של המסמך: הדרישות, מילון הנתונים, החוקים העסקיים ומפרטי ה-UC.

בתחילת שלב 2 בשיעור נריץ בדיקה אוטומטית שמאשרת את כל זה לפני שמתחילים לחלץ.

---

# אימות סופי

**אל תריצו את הבדיקות ידנית: תנו ל-Claude לעשות את זה.** זה בדיוק הרעיון של הקורס:
לא להעתיק שגיאות הלוך ושוב, אלא לתת לסוכן להריץ, לאבחן ולתקן.

פתחו את Claude Code והדביקו:

> Verify my course development environment is ready, then fix anything that is broken. Work through this checklist one item at a time, run the commands yourself, and report a pass/fail table at the end.
>
> 1. `dotnet --list-sdks`: at least one SDK of version 8 or higher (8, 9 and 10 are all fine; our project targets .NET 8)
> 2. `dotnet --list-runtimes`: must include `Microsoft.WindowsDesktop.App 8.x`
> 3. `uvx --version`: any 0.x
> 4. Visual Studio is installed (2022 or 2026 are both fine) and has the ".NET desktop development" workload
> 5. SSMS is installed
> 6. `git --version`: any 2.x (everyone needs it, to clone the sample project)
>
> Important: run each command in a **fresh** shell so PATH changes from recent installs are picked up. If a command is missing only because PATH has not refreshed in your current session, say so rather than reinstalling.
>
> For anything that fails: diagnose the cause and fix it (install the missing piece, repair the PATH, or add the missing Visual Studio workload), then re-run the check to confirm. Ask me before doing anything that needs a large download or an admin prompt.

‏Claude ירוץ על הרשימה, יתקן מה שצריך, ויחזיר טבלת סיכום. אם משהו דורש הורדה גדולה
או הרשאת מנהל, הוא ישאל אתכם קודם.

**מה שנשאר לכם לבדוק ידנית:** שה-SSMS מתחבר לבסיס הנתונים שלכם: ב-Azure (ג3),
או המקומי (ג3-מ) אם בחרתם במסלול החלופי. את זה Claude לא יכול ללחוץ במקומכם.

---

# צ׳קליסט להביא לשיעור

ביום השיעור:

- [ ] 🍎 על Mac: ה-VM עם Windows עולה, וכל הסעיפים שלמטה בוצעו **בתוכו**
- [ ] ‏Claude Code מחובר (הודעת בדיקה מקבלת תשובה)
- [ ] ‏Visual Studio נפתח (2022 או 2026)
- [ ] ‏SSMS מתחבר לבסיס הנתונים של הקבוצה: Azure (SQL Server Authentication), או מקומי (Windows Authentication) במסלול החלופי
- [ ] הפקודות `dotnet --list-sdks` ו-`uvx --version` עובדות בטרמינל חדש
- [ ] ‏`git --version` עובד (כולם: בשלב 1 משכפלים איתו את פרויקט הדוגמה)
- [ ] אם הקבוצה עובדת עם git: יש לכם חשבון GitHub ואתם יכולים לבצע push
- [ ] קובץ ה-PDF של חלק ב׳ של הקבוצה נגיש לכם, **ואפשר לסמן בו טקסט עם העכבר** (חלק ד׳)
- [ ] קובץ ה-Word המקורי (`.docx`) של חלק ב׳ נמצא איתכם כגיבוי
- [ ] ☁️ ‏`Test-NetConnection <servername>.database.windows.net -Port 1433` מחזיר `True` **מהרשת שבה תשבו בשיעור** (ג2.5)
- [ ] ☁️ אם התשובה הייתה `False`: שיתוף האינטרנט בטלפון עובד ונבדק

אם משהו נכשל בבוקר השיעור, כתבו לצ׳אט הקבוצה **מיד**.

---

# נספח: התקנה ידנית (חלופה)

אם אתם מעדיפים להתקין ידנית, או אם ההתקנה בעזרת Claude נתקעה, הנה כל השלבים לכל כלי.

## Visual Studio Community (2022 או 2026)

**שתי הגרסאות עובדות.** אם כבר מותקנת אצלכם Visual Studio 2022 מקורס קודם, אין צורך לשדרג;
רק ודאו שה-Workload‏ **‎.NET desktop development** מותקן (VS Installer ‏←‏ Modify).
אם אין לכם Visual Studio בכלל, התקינו את Visual Studio 2026.

<https://visualstudio.microsoft.com/downloads/> ‏←‏ **Community**. במסך ה-Workloads, סמנו
**‎.NET desktop development** (כולל את ה-‎.NET SDK ואת כלי ה-WinForms).
אימות: `dotnet --list-sdks` מציג SDK בגרסה 8 ומעלה.

> **הערה:** ‏Visual Studio 2022 מגיע עם ה-SDK של ‎.NET 8, ו-Visual Studio 2026 עם ה-SDK של ‎.NET 10.
> שניהם בונים את פרויקט ה-‎.NET 8 שלנו, ושניהם כוללים את מעצב ה-WinForms. בשני המקרים צריך
> בנוסף את ה-**‎.NET 8 Desktop Runtime** (הסעיף הבא).

## ‎.NET 8 Windows Desktop Runtime

נפרד מה-SDK: ה-SDK בונה אפליקציות, ה-Desktop Runtime מריץ אותן. בלעדיו תקבלו בהפעלה: "You must install or update ‎.NET to run this application".

```powershell
winget install Microsoft.DotNet.DesktopRuntime.8
```

או ידנית: <https://dotnet.microsoft.com/download/dotnet/8.0> ‏←‏ תחת **"Run desktop apps"** ‏←‏ **"Windows Desktop Runtime x64"**. אימות: `dotnet --list-runtimes` מציג `Microsoft.WindowsDesktop.App 8.x.x`.

> ‎.NET 8 יצא מתמיכה של מיקרוסופט בנובמבר 2026 (אין לו עוד עדכוני אבטחה). לפרויקט קורס שרץ
> על המחשב שלכם זה לא משנה: הוא עדיין מותקן ועובד כרגיל.

## SQL Server Express (רק במסלול החלופי)

נדרש **רק** אם הקבוצה לא עובדת עם Azure. גרסה 2019 ומעלה:
<https://www.microsoft.com/en-us/sql-server/sql-server-downloads> ‏←‏ **Express** ‏←‏ **Download now**.
בחרו התקנת **Basic**. רשמו את שם ה-Instance. אם אתם ב-Azure, דלגו על זה לגמרי.

אחרי ההתקנה יש להפעיל TCP/IP כדי ש-Claude Code יוכל להתחבר לבסיס הנתונים: ראו ג2-מ.

## SQL Server Management Studio (SSMS)

<https://learn.microsoft.com/en-us/ssms/install/install>. התקינו עם הגדרות ברירת מחדל. **כל גרסה עדכנית מתאימה** (20, 21, 22). אם כבר מותקן אצלכם SSMS מקורס קודם, אל תשדרגו, רק ודאו שהוא נפתח. SSMS הוא כלי לקוח בלבד: הוא מתחבר לבסיס הנתונים שלכם, בענן או מקומי.

## Git (נדרש מכולם)

נדרש כדי לשכפל את פרויקט הדוגמה בשלב 1, גם אם הקבוצה לא עובדת עם git. ‏`winget install Git.Git`, או ידנית: <https://git-scm.com/download/win>. הגדרות ברירת המחדל מתאימות; אשרו "Checkout Windows-style, commit Unix-style" עבור סופי שורות; בחרו VSCode כעורך ברירת המחדל אם מוצע. אימות: `git --version`.

## uv (מריץ Python, ישמש בשיעור לחיבור Claude Code לבסיס הנתונים)

```powershell
winget install astral-sh.uv
```

או `pip install uv` אם כבר יש לכם Python. אימות: `uvx --version`. אם מופיע "command not found", פתחו את הטרמינל מחדש.

## תוספים ל-VSCode

מתוך Extensions‏ (Ctrl+Shift+X):

- **C# Dev Kit** (Microsoft): צביעת תחביר ו-IntelliSense לקובצי ה-`.cs` ש-Claude כותב. בלעדיו, קוד C# נראה כמו טקסט רגיל.
- **C#** (Microsoft): מותקן אוטומטית יחד עם C# Dev Kit.
- **Claude Code** (Anthropic): כבר הותקן בחלק א׳.

אל תתקינו תוספים "פופולריים" אקראיים: הם עלולים להפריע לכלים של השיעור.

---

# תקלות נפוצות

| תסמין | סיבה סבירה | פתרון |
|---|---|---|
| ‏SSMS: "Cannot connect to `<server>`.database.windows.net" | כלל ה-Firewall לא נשמר | פורטל Azure ‏←‏ SQL server ‏←‏ Networking ‏←‏ ודאו שכלל ה-Firewall‏ 0.0.0.0–255.255.255.255 קיים ונשמר |
| ‏Azure: הכול עובד מהבית ושום דבר לא מתחבר מהאוניברסיטה | פורט 1433 חסום ברשת הסטודנטים | זו לא תקלת MCP ולא תקלת Firewall. חברו את המחשב ל-hotspot מהטלפון: ראו ג2.5. אמתו עם `Test-NetConnection <servername>.database.windows.net -Port 1433` |
| ‏Azure: אין באנר "Apply offer" ביצירת בסיס הנתונים | המנוי הוא Azure for Students Starter, או שכבר יש במנוי 10 בסיסי נתונים חינמיים | בדקו את שם המנוי ב-Subscriptions (ראו ג1); אם זה Starter, הירשמו ל-Azure for Students הרגיל |
| ‏Azure: יצירת השרת נכשלת עם `RequestDisallowedByAzure` או הודעה שהאזור אינו מותר | המנוי מאפשר רק אזורים מסוימים, והאזור שבחרתם לא ביניהם | בדקו את האזורים המותרים (ראו ג2) וצרו את השרת שוב באחד מהם. אם הרשימה ריקה, פתחו פנייה לתמיכה של Azure, או שחבר קבוצה אחר ייצור את בסיס הנתונים במנוי שלו |
| שלב 2 (חילוץ ה-PDF) נמשך שעה ויותר | ל-PDF אין שכבת טקסט: Claude מסתכל על כל עמוד כתמונה | ייצאו את ה-PDF מחדש מקובץ ה-Word המקורי, או תנו ל-Claude את ה-`.docx` עצמו. ראו חלק ד׳ |
| ‏Azure: "Login failed for user '`<username>`'" | שם משתמש או סיסמה שגויים | הזינו מחדש; שם המשתמש **אינו** המייל שלכם ב-Azure: הוא ה-SQL admin login שהגדרתם בשלב ג2 |
| `dotnet` מדווח 7.x או "not found" | אין SDK של ‎.NET בגרסה 8 ומעלה | הריצו מחדש את VS Installer ‏←‏ Modify ‏←‏ סמנו "‎.NET desktop development", או `winget install Microsoft.DotNet.SDK.8` |
| `dotnet --version` מדווח 10.x | ‏Visual Studio 2026 התקין את ה-SDK של ‎.NET 10 | זה תקין: הוא בונה את הפרויקט. ודאו רק שה-‎.NET 8 Desktop Runtime מותקן |
| האפליקציה הבנויה מציגה "You must install or update ‎.NET" בהפעלה | ה-Desktop Runtime של ‎.NET 8 חסר | `winget install Microsoft.DotNet.DesktopRuntime.8` |
| האפליקציה נבנית אבל לא עולה, ומופיעה הודעה ש-Application Control חסם קובץ (`exe` או `dll`) | ‏Smart App Control של Windows 11 חוסם קבצים לא חתומים, וגם האפליקציה שבניתם עכשיו אינה חתומה | בדקו ב-Windows Security ‏←‏ App & browser control ‏←‏ Smart App Control. אם הוא במצב On, הדרך הבטוחה היא להריץ את האפליקציה במחשב של חבר קבוצה אחר או במכונה וירטואלית. אפשר גם לכבות אותו, אבל זה מוריד הגנה מכל המחשב, ובחלק מהמחשבים אי אפשר להדליק אותו שוב בלי לאפס את Windows. ההחלטה שלכם: אל תתנו ל-Claude לכבות אותו במקומכם |
| ‏SSMS: "Cannot connect to `localhost\SQLEXPRESS`" (מסלול חלופי) | שירות ה-SQL Server לא רץ | הריצו `Get-Service MSSQL*`; אם עצור, `Start-Service 'MSSQL$SQLEXPRESS'` ב-PowerShell כמנהל |
| ‏SSMS: שגיאת אישור (certificate) בהתחברות | לא סומן Trust server certificate | סמנו **Trust server certificate** בחלון ההתחברות |
| ‏Claude Code לא מצליח להתחבר לבסיס נתונים מקומי, אבל SSMS כן | ‏TCP/IP מכובה במופע | ראו ג2-מ: Claude מתחבר ב-TCP בלבד, ואילו SSMS משתמש בערוץ פנימי (Shared Memory) |
| שם ה-Instance לא מוכר (מסלול חלופי) | הותקן בשם אחר | הריצו `Get-Service MSSQL*` וראו את השם בפועל (למשל `SQLEXPRESS02`) |
| טקסט בעברית חוזר כ-`?????` | העמודה מוגדרת `VARCHAR` ולא `NVARCHAR` | השתמשו תמיד ב-`NVARCHAR` לעברית |
| `uvx: command not found` אחרי ההתקנה | הטרמינל לא רענן את ה-PATH | פתחו מחדש את הטרמינל |
| ‏Claude Code: "no active subscription" | המנוי טרם התעדכן, או חשבון שגוי | המתינו 2 דקות, התנתקו והתחברו מחדש, ודאו שזה החשבון עם המנוי |
| מעצב הממשק של Visual Studio שבור או חסר | גרסת VS מיושנת, או שה-Workload חסר | Help ‏←‏ Check for Updates. ודאו שה-Workload‏ "‎.NET desktop development" מותקן (VS Installer ‏←‏ Modify). גם 2022 וגם 2026 עובדות: אין צורך לשדרג רק בגלל מספר הגרסה |

**לכל אחת מהתקלות האלה:** הדביקו את התסמין ב-Claude Code. יש לו את ההקשר כדי לאבחן, ובדרך כלל הוא פותר מהר יותר מהטבלה.
