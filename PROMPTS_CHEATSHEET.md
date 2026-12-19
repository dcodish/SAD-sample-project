---
title: "דף מרוכז: Prompts"
subtitle: "כל ה-Prompts של השיעור, בסדר ההדבקה"
course: "ניתוח ועיצוב מערכות מידע, אוניברסיטת בן-גוריון, הנדסת תעשייה וניהול"
author: "מרצה: דוד קודיש"
lang: he
dir: rtl
---

# לפני שמתחילים

כל ה-Prompts שתדביקו ב-Claude Code במהלך השיעור, לפי הסדר. להסבר ה*למה* מאחורי כל שלב (משמעת בדיקה, סוגי שגיאות, פתרון תקלות) ראו את `LESSON_STEPS`. לדרישות ההתקנה ראו את `PREREQS`.

> **ה-Prompts עצמם נשארים באנגלית בכוונה**: הם נוסחו ונבדקו כך. ההסברים סביבם בעברית. העתיקו כל Prompt כמו שהוא (יש כפתור "העתק" על כל אחד).

**לפני השיעור:** השלימו כל שלב ב-`PREREQS` וודאו שהפקודות עובדות בטרמינל חדש:

```powershell
dotnet --list-sdks     # SDK 8 ומעלה (גם 10 תקין)
uvx --version
git --version          # כולם: משכפלים איתו את פרויקט הדוגמה
```

בנוסף, **בסיס הנתונים של הקבוצה** חייב להיות כבר מוקם (`PREREQS` חלק ג׳). בלעדיו שום דבר בשלב 1 לא יעבוד.

### בסיס הנתונים: Azure SQL, ומסלול חלופי

הקורס מניח **Azure SQL**, וזה המסלול שהסדנה עוברת בו. בכל מקום שבו יש הבדל, מופיעים שני Prompts מסומנים כך:

- **☁️ Azure SQL (ברירת המחדל):** בסיס נתונים בענן, משותף לכל הקבוצה. זה ה-Prompt שרוב הקבוצות מדביקות.
- **💻 מסלול חלופי, SQL Server מקומי:** רק לקבוצה שאין לה דרך לעבוד מול Azure.

**הדביקו רק את זה שמתאים לקבוצה שלכם.** בכל שאר המקומות (שלבים 2, 3, 4.1 והלאה) ה-Prompts זהים לחלוטין בשני המסלולים.

מה שצריך להיות בידיכם לפני שלב 1:

| ☁️ מסלול Azure | 💻 מסלול מקומי |
|---|---|
| שם השרת (מסתיים ב-`.database.windows.net`) | שם ה-Instance (למשל `SQLEXPRESS`) |
| שם בסיס הנתונים | הפורט שהגדרתם (למשל `14330`) |
| שם משתמש וסיסמה של SQL | אין (אימות Windows, בלי סיסמה) |

# ניהול טוקנים (מנוי Pro)

| מודל | מתי |
|---|---|
| **Sonnet** (`/model sonnet`) | **ברירת המחדל לכל השיעור** |
| **Haiku** (`/model haiku`) | שלבים מכניים: הרצת SQL, קוד תבניתי, מסכים חוזרים (שלב 6) |
| **Opus** | **לא במנוי Pro**: שורף את המכסה מהר |

**הריצו `/clear` בין שלבים.** זה חינם, ומונע את הבזבוז הגדול ביותר: כל הודעה שולחת
מחדש את **כל** השיחה. `/usage` מראה כמה נשאר.

> **"Context low" זו לא מגבלת מנוי**: רק ההקשר התמלא; `/clear` ותמשיכו.
> **"You've hit your session limit"**: זו כן, והיא משותפת לכל המודלים (מעבר ל-Haiku לא יעזור).
> **"You've hit your Opus limit"**: כאן מעבר ל-Sonnet או Haiku כן מחזיר אתכם לעבודה.

---

# פתיחת Session חדש

כשחלון ההקשר מתמלא או אחרי הפסקה, תפתחו שיחה חדשה, והיא מתחילה בלי זיכרון של השיחה
הקודמת (הקבצים נשארים). משלב 3 והלאה Claude קורא את `CLAUDE.md` לבד. לפני כן,
או כדי למקד אותו מהר, הדביקו:

> I'm continuing a university course project: building a C# WinForms order-management-style system from our own analysis documents, driven entirely from Claude Code.
>
> Orient yourself before doing anything: read `CLAUDE.md` at the project root if it exists, list what's in `docs/`, and check whether `scripts/` and a `.sln` already exist. The folder `cloned/` is the course's sample project; read `cloned/PATTERNS.md` for the architecture conventions we follow, but do not copy its domain content.
>
> Then tell me in a few lines where the project currently stands and what you think the next step is, and wait for me to confirm before changing anything.

---

# git: מה מדביקים, ומתי

**אתם לא מקלידים git בטרמינל: אתם מבקשים מ-Claude.** אבל כדאי לדעת מה ביקשתם:

| | מה עושה | לאן | מתי |
|---|---|---|---|
| **commit** | שומר צילום מצב **על המחשב שלכם** | מקומי בלבד | בסוף כל שלב |
| **push** | דוחף את ה-commits ל-GitHub | מקומי ‏←‏ GitHub | מיד אחרי כל commit |
| **pull** | מושך את מה שהקבוצה העלתה | GitHub ‏←‏ מקומי | **לפני** שמתחילים לעבוד |

‏**commit לבדו לא משתף כלום**: עד ל-push אף חבר קבוצה לא רואה שום דבר.

## בתחילת כל ישיבת עבודה (וגם אחרי הפסקה)

> Before we start: pull the latest from our group repo with `git pull origin main`, then show me `git status` and the last few commits with `git log --oneline -5`. Tell me if anything came in from my teammates, and if the pull hit a conflict, stop and walk me through it.

## בסוף כל שלב: commit ו-push יחד

החליפו את `<N>` ואת התיאור בשורה של השלב שסיימתם (הטבלה למטה):

> Commit the work from this phase with the commit message "Phase `<N>`: `<what changed>`", then push to our group repo with `git push origin main`. If the push is rejected because a teammate pushed first, run `git pull origin main`, help me resolve any conflict, and push again. Tell me what you did at each step.

| שלב | מה נשמר | הודעת ה-commit |
|---|---|---|
| 1 | `.gitignore`, ההקמה | `Phase 1: project setup` |
| 2 | כל ה-markdown ב-`docs/` | `Phase 2: extract analysis docs to markdown` |
| 3 | `CLAUDE.md` | `Phase 3: add CLAUDE.md` |
| 4 | `scripts/*.sql` | `Phase 4: database schema and stored procedures` |
| 5 | שלד ה-C#, כל מחלקות הישויות, מסך כניסה | `Phase 5: C# scaffold, entity classes and entry flow` |
| 6 | כל המסכים | `Phase 6: all screens` |

## כשיש קונפליקט

> I have a git conflict. Show me which files conflict and what each side changed, in plain language, then help me decide which version to keep for each part. Don't resolve it on your own; explain first. When we're done, stage the resolved files, commit, and push.

## מה אסור להעלות

‏`.mcp.json` (סיסמת בסיס הנתונים), `app.config` עם סיסמה אמיתית, `cloned/`,‏ `bin/`,‏ `obj/`.

> Check that `.gitignore` covers `.mcp.json`, `cloned/`, `bin/` and `obj/`, then show me exactly which files `git status` says would be committed right now. Flag anything that looks like a credential.

---

# שלב 0: יצירת תיקיית הפרויקט

**בצעו את זה לפני שאתם פותחים את VSCode.** דילוג על השלב הזה הוא טעות ההקמה הנפוצה ביותר.

1. צרו תיקייה **ריקה לחלוטין**, למשל `C:\projects\sad-groupname`.
   לא תיקייה שכבר יש בה קבצים, ולא תיקיית פרויקט הדוגמה המשוכפל.

> **איפה למקם את התיקייה (חשוב):**
>
> - **מומלץ:** נתיב קצר ופשוט ישירות על כונן `C:`, למשל `C:\projects\sad-groupname`.
>   אם התיקייה `C:\projects` לא קיימת, צרו אותה.
> - **הימנעו משולחן העבודה ומתיקיית Documents.** במחשבים רבים הן מסונכרנות ל-OneDrive,
>   וזה גורם לקבצים להינעל באמצע בנייה, ל-Visual Studio להתנהג מוזר, ולנתיבים להיות ארוכים מדי.
> - **הימנעו מאותיות עבריות בנתיב.** נתיב כמו `C:\משתמשים\פרויקטים\sad` שובר חלק מכלי
>   הפיתוח (MSBuild,‏ .NET, וכלי שורת פקודה). זה נכון גם לשם המשתמש שלכם ב-Windows.
>   אם הוא בעברית, זו סיבה נוספת לא לעבוד מתוך תיקיית הבית.
> - **הימנעו מרווחים בשם התיקייה.** השתמשו במקף במקום: `sad-groupname` ולא `sad groupname`.
>
> בקיצור: `C:\projects\sad-groupname`, באנגלית, בלי רווחים, בלי OneDrive.
2. צרו בתוכה תת-תיקייה ריקה בשם `docs`.
3. ‏VSCode ‏←‏ **File ‏←‏ Open Folder** ‏←‏ פתחו את תיקיית `sad-groupname` שלכם.

כל מה שלהלן מניח ש-Claude Code פתוח על *התיקייה הזו*.

# שלב 1: הקמת הפרויקט

העבירו את **קובץ ה-PDF של חלק ב׳** (`PartB_GroupNN.pdf`) לתת-התיקייה `docs/` שיצרתם בשלב 0. **רק אותו:** הוא כולל גם את חלק א׳ המתוקן, ואין להעלות את חלק א׳ בנפרד. אחר כך שכפלו את פרויקט הדוגמה. **בקשו מ-Claude, אל תקלידו בטרמינל** (git לרוב לא נמצא ב-PATH של הטרמינל):

> Run this git command to clone the SAD sample project into a subfolder of this project: `git clone https://github.com/dcodish/SAD-sample-project.git cloned`

ואז:

> Create a `.gitignore` file at the root of this project with two entries: `cloned/` and `.mcp.json`

עכשיו מחברים את בסיס הנתונים. **הדביקו רק את ה-Prompt של המסלול שלכם.**

> **⚠️ ☁️ ברשת של האוניברסיטה, פורט 1433 חסום, ו-Azure SQL עובד רק דרכו.**
> ההתקנה תצליח, השרת יעלה, וכל שאילתה תיתקע בטיים-אאוט. **החלפת שרת ה-MCP לא תעזור.**
> הפתרון: חברו את המחשב לשיתוף האינטרנט (hotspot) של הטלפון. ה-Prompt שלמטה בודק את זה
> לבד ועוצר אם הפורט חסום. במסלול המקומי אין בעיה כזו.

### ☁️ Azure SQL (ברירת המחדל)

> Set up the MSSQL MCP server for this project so you can talk to our Azure SQL database. Follow every step.
>
> 1. **Install `uv` if missing.** Run `uvx --version`. If not found, run `winget install astral-sh.uv`. Note: after install, `uvx` will NOT be on this session's PATH. In step 3 you will write the **absolute path** to `uvx.exe` into `.mcp.json`. Find it with: run this. It checks every place uv installs to, because the location varies by uv version:
>    ```powershell
>    $uvx = (Get-Command uvx -EA SilentlyContinue).Source
>    if (-not $uvx) { $uvx = @("$env:USERPROFILE\.local\bin\uvx.exe","$env:LOCALAPPDATA\Microsoft\WinGet\Links\uvx.exe","$env:LOCALAPPDATA\Programs\uv\uvx.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1 }
>    if (-not $uvx) { $uvx = Get-ChildItem "$env:USERPROFILE\.local","$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Filter uvx.exe -Recurse -EA SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName }
>    $uvx
>    ```
>    Do not search only under `WinGet\Packages`: recent uv versions install to `%USERPROFILE%\.local\bin` and that search finds nothing..
>
> **Use exactly this MCP server; do not substitute a different one.** The package is `microsoft_sql_server_mcp` version `0.1.0`, and it MUST run with `mcp==1.30.0`. Without that pin, uv resolves mcp 2.x and the server dies on startup with `AttributeError: 'Server' object has no attribute 'list_resources'`. Do NOT pin `pymssql`; let it resolve on its own, or you get `ModuleNotFoundError: pymssql._pymssql`. If this server still fails after you have followed every step, STOP and tell me; don't silently swap in a different server mid-task. We have a separate prompt for finding a replacement, and I'll paste it.
>
> 2. **Ask me for the Azure SQL connection details**: server name (ends in `.database.windows.net`), database name, SQL username, and SQL password. Don't guess.
>
>    Then, before you install anything else, **check that this network can actually reach that server**: run `Test-NetConnection <server>.database.windows.net -Port 1433`. If `TcpTestSucceeded` comes back False, STOP immediately and tell me this: my network is blocking outbound port 1433 (the university student network does), and no MSSQL MCP server of any kind will be able to connect until that changes. Tell me to connect this laptop to my phone's hotspot and then type **continue**. Do not carry on with the setup, and do not go looking for a different MCP server: this is a network problem, not a package problem.
>
> 3. **Create `.mcp.json` at the project root** with this shape, filling in the absolute uvx path and the connection details:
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
> 4. **Patch two known bugs in the cached package.** First trigger the install: `& "<uvx path>" --from "microsoft_sql_server_mcp==0.1.0" --with "mcp==1.30.0" mssql_mcp_server --help` (it will fail with a config error, which is fine). Then find the cached `server.py`: `Get-ChildItem -Path "$env:LOCALAPPDATA\uv\cache\archive-v0" -Filter "server.py" -Recurse | Where-Object { $_.FullName -like "*mssql_mcp_server*" } | Select-Object -ExpandProperty FullName`. Apply two edits:
>    - **Bug A:** replace the line setting `config["encrypt"] = encrypt_str.lower() == "true"` with:
>      ```python
>      if encrypt_str.lower() == "true":
>          config["encryption"] = "request"
>      ```
>    - **Bug B: DDL fails inside an implicit transaction.** The file has **three** `conn = pymssql.connect(**config)` lines. After **each** of them insert `conn.autocommit(True)` **at exactly the same indentation as the `conn = ...` line it follows** (they sit at 8 spaces, inside a `try:`). Getting the indentation wrong gives an `IndentationError` and the server will not start at all. Afterwards, verify the file still parses.
>
> 5. **Add `.mcp.json` to `.gitignore`**: it contains our database password.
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

### 💻 מסלול חלופי: SQL Server מקומי

> Set up the MSSQL MCP server for this project so you can talk to my local SQL Server instance. Follow every step.
>
> 1. **Install `uv` if missing.** Run `uvx --version`. If not found, run `winget install astral-sh.uv`. Note: after install, `uvx` will NOT be on this session's PATH. In step 3 you will write the **absolute path** to `uvx.exe` into `.mcp.json`. Find it with: run this. It checks every place uv installs to, because the location varies by uv version:
>    ```powershell
>    $uvx = (Get-Command uvx -EA SilentlyContinue).Source
>    if (-not $uvx) { $uvx = @("$env:USERPROFILE\.local\bin\uvx.exe","$env:LOCALAPPDATA\Microsoft\WinGet\Links\uvx.exe","$env:LOCALAPPDATA\Programs\uv\uvx.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1 }
>    if (-not $uvx) { $uvx = Get-ChildItem "$env:USERPROFILE\.local","$env:LOCALAPPDATA\Microsoft\WinGet\Packages" -Filter uvx.exe -Recurse -EA SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName }
>    $uvx
>    ```
>    Do not search only under `WinGet\Packages`: recent uv versions install to `%USERPROFILE%\.local\bin` and that search finds nothing..
>
> **Use exactly this MCP server; do not substitute a different one.** The package is `microsoft_sql_server_mcp` version `0.1.0`, and it MUST run with `mcp==1.30.0`. Without that pin, uv resolves mcp 2.x and the server dies on startup with `AttributeError: 'Server' object has no attribute 'list_resources'`. Do NOT pin `pymssql`; let it resolve on its own, or you get `ModuleNotFoundError: pymssql._pymssql`. If this server still fails after you have followed every step, STOP and tell me; don't silently swap in a different server mid-task. We have a separate prompt for finding a replacement, and I'll paste it.
>
> 2. **Find my SQL Server instance yourself; do not ask me for the name.** Read `HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL` and run `Get-Service MSSQL*`. If there is more than one instance, show me a short table and ask which to use. Then confirm TCP/IP is enabled for it and tell me which static port it is listening on (we set 14330 during setup). If TCP/IP is disabled, stop and tell me: the MCP cannot connect without it.
>
> 3. **Create `.mcp.json` at the project root** with this shape, filling in the absolute uvx path and the port you found:
>    ```json
>    {
>      "mcpServers": {
>        "mssql": {
>          "command": "<ABSOLUTE_PATH_TO_uvx.exe>",
>          "args": ["--from", "microsoft_sql_server_mcp==0.1.0", "--with", "mcp==1.30.0", "mssql_mcp_server"],
>          "env": {
>            "MSSQL_SERVER": "localhost",
>            "MSSQL_PORT": "14330",
>            "MSSQL_DATABASE": "master",
>            "MSSQL_WINDOWS_AUTH": "true",
>            "MSSQL_ENCRYPT": "false"
>          }
>        }
>      }
>    }
>    ```
>    Note: `MSSQL_SERVER` is bare `localhost` with the port given separately. Do NOT write `localhost\SQLEXPRESS`, because pymssql cannot resolve named instances. Do NOT add `MSSQL_USER` or `MSSQL_PASSWORD`; Windows Authentication is used instead.
>
> 4. **Patch two known bugs in the cached package.** First trigger the install: `& "<uvx path>" --from "microsoft_sql_server_mcp==0.1.0" --with "mcp==1.30.0" mssql_mcp_server --help` (it will fail with a config error, which is fine). Then find the cached `server.py`: `Get-ChildItem -Path "$env:LOCALAPPDATA\uv\cache\archive-v0" -Filter "server.py" -Recurse | Where-Object { $_.FullName -like "*mssql_mcp_server*" } | Select-Object -ExpandProperty FullName`. Apply two edits:
>    - **Bug A:** replace the line setting `config["encrypt"] = encrypt_str.lower() == "true"` with:
>      ```python
>      if encrypt_str.lower() == "true":
>          config["encryption"] = "request"
>      ```
>    - **Bug B: DDL fails inside an implicit transaction.** The file has **three** `conn = pymssql.connect(**config)` lines. After **each** of them insert `conn.autocommit(True)` **at exactly the same indentation as the `conn = ...` line it follows** (they sit at 8 spaces, inside a `try:`). Getting the indentation wrong gives an `IndentationError` and the server will not start at all. Afterwards, verify the file still parses.
>
> 5. **Add `.mcp.json` to `.gitignore`**: it is a local machine config and should not be shared.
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

אם משהו נכשל, טבלת פתרון התקלות ב-`MCP_SETUP` מכסה את המקרים הנפוצים.

### 🆘 אם ה-MCP לא עולה אחרי שעשיתם הכול

**בדקו קודם את הרשת** (פורט 1433). אם היא תקינה וה-MCP עדיין לא עובד, הדביקו את זה,
והוא ימצא ויתקין חלופה בעצמו. ה-Prompt מחייב אותו להוכיח תמיכה ב-`CREATE TABLE`
ו-`CREATE PROCEDURE` לפני שממשיכים, כי רוב שרתי ה-MSSQL MCP יודעים רק לקרוא ולעדכן
נתונים, ובשלב 4 זה חסר תועלת.

> The MSSQL MCP server we configured still doesn't work after following every step in `MCP_SETUP`, and we've already confirmed this isn't a network problem: `Test-NetConnection` on port 1433 returns True. Find and install a working alternative yourself.
>
> **Hard requirements. Check these before you recommend anything:**
>
> 1. It connects to **Azure SQL Database**: a `.database.windows.net` server, SQL authentication, encrypted connection. (Or, if our `.mcp.json` points at `localhost`, to a local SQL Server over TCP.)
> 2. It runs **arbitrary SQL that we hand it, including DDL**: `CREATE TABLE`, `CREATE PROCEDURE`, `ALTER`, `DROP`. This is the one that matters. Most MSSQL MCP servers are data-only: they read and write rows in tables that already exist. Our very next phase creates the entire schema and every stored procedure, so a data-only server is useless to us. If a server's own documentation says something like "designed to work with data, not schema", reject it and move on.
> 3. It installs on Windows through a runner we have or can get in one command: `uvx` for a Python package, `npx` for a Node one (install Node with `winget install OpenJS.NodeJS.LTS` if it's missing).
> 4. It's configured from `.mcp.json` in this project folder.
>
> **How to go about it:**
>
> - Search for current MSSQL / Azure SQL MCP servers, read the actual README of your top candidates, and pick one that clearly meets requirement 2. Tell me which you chose and **quote the line in its docs that shows it supports DDL**; don't just assert it.
> - Prefer something actively maintained, and pin the exact version you install.
> - Write the config into `.mcp.json`. Keep the credentials that are already in there, and keep `.mcp.json` listed in `.gitignore`.
> - Then tell me to restart Claude Code, and stop and wait. I'll type **continue** in this chat.
>
> **After the restart, prove it works before we go any further.** List your MCP tools, then run these and show me the real output of each:
>
> ```sql
> SELECT @@VERSION;
> SELECT DB_NAME();
> CREATE TABLE mcp_smoke_test (id INT PRIMARY KEY, note NVARCHAR(50));
> INSERT INTO mcp_smoke_test VALUES (1, N'שלום');
> SELECT * FROM mcp_smoke_test;
> DROP TABLE mcp_smoke_test;
> ```
>
> Then, as a separate call, `CREATE PROCEDURE mcp_smoke_proc AS SELECT 1;` followed by `DROP PROCEDURE mcp_smoke_proc;`.
>
> If the `CREATE TABLE` or the `CREATE PROCEDURE` fails, the server is data-only or can't run DDL in its transaction mode. Say so plainly, take it back out of `.mcp.json`, and try your next candidate. **Two candidates maximum.** If neither works, stop searching and tell me we're going the SSMS route instead (option 4 in `MCP_SETUP`); I'd rather spend that time on the project.

**שני ניסיונות ודי.** אם אף אחד לא עבד, ממשיכים דרך SSMS (אפשרות 4 ב-`MCP_SETUP`).
זה עובד תמיד, ועולה לכם רק בהעתקה-הדבקה. אל תבזבזו על זה את השיעור.

**נקודת Commit:**

> Initialize a git repository here if there isn't one, and make the first commit with `.gitignore` and everything created so far. Then push it to our group repo on GitHub: check `git remote -v`, and if no `origin` is set, ask me for our repo URL and add it with `git remote add origin <url>`. Then run `git push -u origin main`. Before pushing, confirm out loud that `.mcp.json` is in `.gitignore` and is NOT among the files being committed: it has our database password in it. Finish by showing me `git log --oneline` and `git status`.

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** שלב 1 מילא את ההקשר בפלט התקנות. `CLAUDE.md` עדיין לא קיים. השתמשו ב-Prompt מהסעיף "פתיחת Session חדש".

# שלב 2: חילוץ הניתוח ל-Markdown מובנה

## 2.0: בדיקת ה-PDF ומפת הסעיפים (הריצו את זה קודם)

‏PDF שנוצר מסריקה או מצילום אין בו שכבת טקסט, ואז Claude נאלץ להסתכל על כל עמוד
כתמונה. זה מה שהפך את השלב הזה לשעה וחצי אצל אחת הקבוצות. הבדיקה לוקחת שלוש דקות.

> Before extracting anything, check the PDFs we're about to work from. Run this from the project root:
>
> `uv run --with pymupdf cloned/scripts/check_pdfs.py docs`
>
> (If `uv` isn't found on PATH, use the absolute path: it sits next to the `uvx.exe` whose path is recorded as `command` in our `.mcp.json`, same folder, `uv.exe`.)
>
> Show me the table it prints, then tell me two things:
>
> 1. Whether any PDF came back as `NO TEXT LAYER` or `MOSTLY IMAGES`. If any did, STOP there; do not start extracting. Tell me which file, and that I need to re-export it from the original Word or Visual Paradigm file before we continue.
> 2. Where each part of our document starts. It is one long document (often 150 to 200 pages) with numbered sections: 1 current state, 2 BPMN, 3 requirements (3.1 data dictionary, 3.2 functional, 3.3 business rules, 3.4 non-functional), 4 user stories, 5 use cases, 6 traceability matrix, 7 class diagram. Start from the table of contents, confirm the page numbers by searching the `.txt` for the headings, do not read it end to end, and save the result as `docs/_extracted/section-map.md`: section, first page, last page. Add the list of pages the script flagged as having little or no text. Those are mostly screens, scans and diagrams; do not open them now.
>
> The script also wrote a `.txt` of each PDF's text into `docs/_extracted/`. Read the first 20 lines of one of them and tell me whether the Hebrew looks intact: words spelled normally, not letter-by-letter garbage. Numbers and parentheses landing in odd places inside a Hebrew line is normal and fine.

**אם קובץ נכשל:** ייצאו אותו מחדש מה-Word (‏File ‏←‏ **Save As** ‏←‏ `PDF`), או פשוט
העתיקו את קובץ ה-`.docx` עצמו ל-`docs/`: ‏Claude קורא אותו ישירות. אל תתחילו לחלץ לפני זה.

## 2.1: החילוץ, בשלושה חלקים

המסמך גדול (ברוב הקבוצות 130 עד 240 עמודים), ולכן החילוץ מחולק לשלושה Prompts. **הריצו `/clear` בין אחד לשני**: כל אחד קורא מהקבצים את מה שהוא צריך.

| Prompt | מה נוצר | מתי |
|---|---|---|
| **א׳** | דרישות, מילון נתונים, חוקים עסקיים, תרשים המחלקות | בכיתה, ראשון |
| **ב׳** | תרחישי ה-Use Case ומטריצת הקישור | בכיתה, לפני שלב 3 |
| **ג׳** | מטרות ורקע: ארגון, ראיונות, בעיות, תהליכים, סיפורי משתמש ותנאי הקבלה שלהם | בכיתה, לפני שלב 3 |

**למה גם הרקע?** הבעיות, המטרות והתהליכים אומרים ל-Claude מה המערכת צריכה להשיג, ותנאי הקבלה של סיפורי המשתמש אומרים מתי פעולה נחשבת תקינה. שלב 3 ושלב 5.4 קוראים אותם. **ממשיכים לשלב 3 רק אחרי שלושת ה-Prompts.**

### Prompt א׳: מה שממנו בונים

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

### Prompt ב׳: תרחישי ה-Use Case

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

### Prompt ג׳: המטרות והרקע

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

**ואז בדקו כל קובץ שחולץ מול ה-PDF**, קודם את תרשים המחלקות, מילון הנתונים והחוקים העסקיים. התעקשו מול Claude כשספירות, טבלאות או ניסוחים סוטים מהמקור.

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** שלב 2 קרא חלקים גדולים מהמסמך שלכם. זה החלק הכבד ביותר. `CLAUDE.md` עדיין לא קיים. השתמשו ב-Prompt מהסעיף "פתיחת Session חדש".

# שלב 3: יצירת ה-CLAUDE.md של הפרויקט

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

**על מה להתמקד בבדיקה:** היקף המימוש (המערכת כולה, חוץ מדרישות `Won't`), סדר הטעינה, החלטות הקבוצה, ספירות, וסתירות בין מילון הנתונים לתרשים המחלקות. אל תבזבזו זמן על שמות תכונות וערכי enum: הקומפיילר יתפוס אותם בהמשך.

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** מכאן `CLAUDE.md` נטען אוטומטית. פשוט `/clear` והמשיכו.

# שלב 4: סכמת בסיס הנתונים ו-Stored Procedures

## 4.0: בסיס הנתונים של הפרויקט

### ☁️ Azure SQL (ברירת המחדל)

בסיס הנתונים כבר קיים ו-`.mcp.json` מצביע ישירות עליו: **אין מה ליצור**. רק לאמת:

> Use the mssql MCP tool's execute_sql to run `SELECT DB_NAME()` and `SELECT @@VERSION`. Tell me the current database name and confirm it matches our project database.

ואז הטמיעו ב-`CLAUDE.md`:

> Add a "Database" section to `CLAUDE.md` stating: the project database is `<your_database_name>` on Azure SQL (`<server>.database.windows.net`); the MCP connects directly to it, so no `USE` statement is needed at the start of a batch; Azure SQL does not support `USE`.

### 💻 מסלול חלופי: SQL Server מקומי

כאן בסיס הנתונים **עדיין לא קיים**: ה-MCP מחובר ל-`master`. צרו אותו:

> Use the mssql MCP tool's execute_sql to create a database named `<your_project_db_name>` (something descriptive: `sharona_pilates`, `bookstore`, etc.). Then verify it exists with `SELECT name FROM sys.databases WHERE name = '<your_project_db_name>'`.

עכשיו הפנו את ה-MCP לבסיס הנתונים החדש:

> Update `MSSQL_DATABASE` in `.mcp.json` from `master` to `<your_project_db_name>`, then tell me to restart Claude Code and wait. After the restart I will type **continue**. When I do, run `SELECT DB_NAME()` through the mssql MCP and confirm it returns our project database and not `master`.

**הפעילו מחדש את Claude Code**, ואז כתבו בשיחה שנפתחת:

> continue

ואז הטמיעו ב-`CLAUDE.md`:

> Add a "Database" section to `CLAUDE.md` stating: the project database is `<your_project_db_name>` on a local SQL Server instance; the MCP connects directly to it, so no `USE` statement is needed at the start of a batch.

> **למה להפנות את ה-MCP לבסיס הנתונים ולא להשתמש ב-`USE`?** כי אז שני המסלולים
> מתנהגים אותו דבר, וכל שאר ה-Prompts במסמך זהים לחלוטין בשניהם.

## 4.1: יצירת הסכמה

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

## 4.2: בדיקת הסכמה (ידנית, מול דיאגרמת המחלקות)

## 4.3: הרצת הסכמה

> Run the contents of `scripts/create_database.sql` against the database via the mssql MCP tool. The file is divided into batches by `GO` lines, and `GO` is not SQL: run the batches one after the other, without the `GO`. If one fails, tell me which statement failed and the error. Do not silently retry or modify the script without asking. After success, use list_tables to confirm every table exists.

## 4.4: יצירת ה-Stored Procedures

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

ואז:

> Run `scripts/stored_procedures.sql` via the mssql MCP tool, one batch (`GO`) at a time.

## 4.6: בדיקת ישות אחת מקצה לקצה

> Using execute_sql via the mssql MCP, run `sp_<entity>_create` with realistic test values, then `sp_<entity>_get_all` to confirm it landed, then `sp_<entity>_update` on the new row, then `sp_<entity>_delete`. Report each result.

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** פלט ה-SQL כבר לא נחוץ: `/clear`.

# שלב 4.5: נתוני דמה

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

ואז:

> Execute `scripts/seed_data.sql` against the project DB via the mssql MCP, one batch (`GO`) at a time. Report any errors. Afterward, show me row counts per table.

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** `/clear` לפני השלב הארוך ביותר בשיעור.

# שלב 5: שלד פרויקט ה-C# והמסך הרץ הראשון

## 5.1: יצירת השלד

> Look at the C# project structure under `cloned/example_project/`. Create a matching scaffold for my project at the root of this folder: a Visual Studio solution + project, same .NET version and references as the sample, same folder layout (all the `.cs` files at the root of the project folder). Use my project name (read `CLAUDE.md` if you need it) instead of the sample's. Do not copy any of the sample's *.cs files; just match the structure.
>
> Copy `<NoWarn>CA1416</NoWarn>` from the sample's csproj into ours. (The sample includes it to suppress the .NET 8 platform-compat analyzer, which floods the build output with hundreds of false-positive warnings on every WinForms call. We don't want students seeing those.)

## 5.2: חיבור בסיס הנתונים

### ☁️ Azure SQL (ברירת המחדל)

> Look at how the sample project handles the SQL connection (`cloned/example_project/SQL_CON.cs`). Create the equivalent in our project with all its methods, including the test mode, but reading the connection string from `app.config`. It shows its messages through `Theme`, so if we have no `Theme.cs` yet, create a small one with only the sample's message members (`Info`, `Error`, `Confirm`, `Messages`, `TestAnswer`). Step 5.5 replaces it with the full file. Our database is **Azure SQL**, so use this shape and ask me for the four values:
>
>    `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=<database>;User ID=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`
>
> Do NOT use `Trusted_Connection` or `Integrated Security`; Azure SQL does not support Windows Authentication. Then add `app.config` to `.gitignore`, because it will contain our password.

### 💻 מסלול חלופי: SQL Server מקומי

> Look at how the sample project handles the SQL connection (`cloned/example_project/SQL_CON.cs`). Create the equivalent in our project with all its methods, including the test mode, but reading the connection string from `app.config`. It shows its messages through `Theme`, so if we have no `Theme.cs` yet, create a small one with only the sample's message members (`Info`, `Error`, `Confirm`, `Messages`, `TestAnswer`). Step 5.5 replaces it with the full file. Our database is a **local SQL Server instance**, so use this shape:
>
>    `Data Source=localhost\<instance name>;Initial Catalog=<database>;Integrated Security=True;TrustServerCertificate=True`
>
> Use the name of our SQL Server instance (usually `SQLEXPRESS`; if you are not sure, check which SQL Server services run on this computer). Note this is deliberately different from `.mcp.json`: the C# SqlClient driver resolves named instances and supports Windows Authentication, so it uses the instance name and no port, unlike the MCP's Python driver, which needs `localhost` plus the static port.

> **למה מחרוזת החיבור שונה מ-`.mcp.json`?** במסלול המקומי, ה-C# משתמש בדרייבר של מיקרוסופט שיודע לפענח שמות Instance ולעבוד עם אימות Windows, ולכן שם כותבים `localhost\SQLEXPRESS` בלי פורט. ה-MCP משתמש בדרייבר Python אחר שלא יודע לעשות את זה, ולכן שם כותבים `localhost` + פורט קבוע. שתי ההגדרות נכונות, כל אחת לכלי שלה.

## 5.3: יצירת כל מחלקות הישויות

> For every entity in the class diagram, generate `<EntityName>.cs` at the root of our project. Look at `cloned/example_project/Worker.cs` (or another base entity in the sample) and follow its pattern exactly. Use the column names and types from `scripts/create_database.sql` and the stored procedure names from `scripts/stored_procedures.sql`. Follow the entity pattern in `CLAUDE.md` (sections inlined from `PATTERNS.md`): is_new constructor, createXyz/updateXyz/deleteXyz, static initXyzs, static seekXyz. Add each entity's static list to `Program.cs` and call its `initXyzs()` in `Program.initLists()` in the load order documented in `CLAUDE.md` (base entities first, association classes last).
>
> In `createXyz`, `updateXyz` and `deleteXyz`, build the `SqlCommand` in a method of its own (`createXyzCommand()`, `updateXyzCommand()`, `deleteXyzCommand()`) and only run it in the method itself: the next step saves several objects in one transaction, and needs the commands.
>
> This step creates the fields, loading and saving only. The business logic is added to these classes in the next step.
>
> Do not invent fields. Do not invent SP names. If anything is unclear, ask before writing. When you finish, build and fix any errors.

## 5.4: כל הלוגיקה העסקית, בתוך המחלקות

כל החוקים, החישובים, הדוחות והפעולות שבמסמכים שלכם נכנסים לקוד עכשיו, ב-C#. תרחישים שהזמן מפעיל (תזכורות, תפוגה, בדיקה יומית) רצים כשהאפליקציה נפתחת, בלי שירות ברקע: זו החלטה של הקורס. הריצו `/clear`, ואז:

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

נעצר באמצע? Session חדש, אותו Prompt: הוא ממשיך מהשורה הראשונה שלא סומנה. **כבר עברתם את שלב 5?** הריצו אותו עכשיו, הוא מעדכן גם מסכים קיימים.

### בדיקה

פתחו את `docs/design/logic-map.md`. זו רשימת הלוגיקה של המערכת שלכם, והמקום שבו רואים אם משהו נשמט:

- **כיסוי:** לכל `BR-n` במסמך שלכם יש שורה, ולכל שורה יש מתודה. חוק בלי מתודה צריך סיבה שאתם מסכימים איתה.
- **נכונות:** בחרו שלושה חוקים חשובים, פתחו את המתודה והשוו למסמך: המספרים, הכיוון של ההשוואה (״לפחות״ מול ״יותר מ״), ומה קורה כשהתנאי לא מתקיים.
- **חישוב אחד ביד:** בחרו חישוב או דוח, חשבו את התוצאה מנתוני הדמה ובקשו מ-Claude להראות מה המתודה מחזירה.
- **קודם בודקים, אחר כך משנים:** בפעולה שנוגעת בכמה ישויות, כל התנאים נבדקים לפני השינוי הראשון, והשמירה עוברת דרך `execute_transaction`.
- **אין לוגיקה ב-SQL:** הקובץ `stored_procedures.sql` נשאר עם פעולות CRUD בלבד.

מצאתם חוק שמומש לא נכון? הפנו את Claude למקור:

> `BR-n` says [the rule, in our words]. The method `<Class>.<method>` does [what it does]. Fix the method and check that no other method repeats the mistake.

## 5.5 א׳: בוחרים עיצוב

לפני שנבנה מסך אחד. גם מי שכבר בנה מסכים מריץ את זה (אחרי commit), וממשיך ישר ל-6.2.

> Prepare a design picker for our project, so that we can choose how our system will look before any screen is built.
>
> 1. Update the sample project: `git -C cloned pull`. Then read `cloned/design/DESIGN_DATA.md`.
> 2. Copy `cloned/design/design-picker.html` to `docs/design/design-picker.html`, unchanged.
> 3. Read `CLAUDE.md`, `docs/org-analysis/01-organization.md`, `docs/org-analysis/03-problems.md`, the actors in `docs/00e-use-cases.md` and `docs/00a-data-dictionary.md`. Understand who uses the system, in what situation, and what the organization is like. Then write `docs/design/design-data.js` as described in `DESIGN_DATA.md`: our real entities, fields and menu items, two color palettes that come from our domain, and four different designs, each with a reason that fits only our project.
> 4. Open the page in the browser for us and stop. Do not write any C# yet: we will choose, and paste our choice here.

בדף שנפתח בוחרים עיצוב, מחליפים מה שרוצים, לוחצים **העתקה ל-Claude** ומדביקים באותה שיחה.

## 5.5 ב׳: מסך הכניסה ומסכי הבית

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

---

> 🔄 **התחילו Session חדש לפני השלב הזה.** `/clear` לפני יצירת המסכים: שלב 5 השאיר הרבה הקשר.

# שלב 6: יצירת כל המסכים בבת אחת

## 6.1: יצירת כל המסכים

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

## 6.2: ההרצה הראשונה, דרך Claude

> Get our system to its first run. Work through these steps in order.
>
> 1. **Build.** If our app is running, ask me to close it, because a running app locks its file. Build the solution, fix every error at its cause, and build again until there are 0 errors. Do not delete code, comment it out or bypass a check just to make it compile.
> 2. **Database.** Check that the app can connect with the connection string it uses, and that every stored procedure the code calls exists in the database with the same parameters. Compare our `SQL_CON.cs` and entity classes with the sample's (`cloned/example_project/SQL_CON.cs` and `Worker.cs`): `createXyz`, `updateXyz` and `deleteXyz` return `true` or `false`, and the lists in `Program` change only when the database did. If the problem is a password, the Azure firewall or the network, stop and tell me exactly what to do.
> 3. **Hebrew.** Check the code against "RTL Layout for Hebrew UI" in `CLAUDE.md` (if that section is missing or older, use the one in `cloned/PATTERNS.md`), and fix what does not match: RTL comes from `Theme`, messages go only through `Theme`, values stored in English (status codes, true/false) are shown with Hebrew labels, every column that can hold Hebrew is `NVARCHAR`, and Hebrew values in SQL are written as `N'...'`.
> 4. **Look at the screens.** Run `dotnet run --project <our project folder> -- --screens docs/design/screens`. Compare `report.txt` there with `docs/design/screen-map.md`: every panel must be in it. Look at every image. Fix errors, text that is cut off or overlapping, Hebrew that is not aligned to the right, labels or column headers in English, and lists that are empty although the table has rows. Repeat until all the screens are clean, up to three rounds, and tell me what is left.
> 5. **Run.** Only when all of this passes, start the app in the background so that its window opens for me.
>
> At the end tell me in Hebrew, briefly: what was wrong, what you changed, and a user name and password from our seed data for every role.

עברו את המסלול בעצמכם: התחברות ‏←‏ מסך בית לפי תפקיד ‏←‏ מסך CRUD ‏←‏ פעולות CRUD, כולל הקלדה בעברית. ואז:

> Use the mssql MCP to run `SELECT * FROM <entity_table>`. Show me what's in the DB right now.

סגרו את האפליקציה לפני שמבקשים מ-Claude לבנות שוב. קרסה בזמן השימוש?

> The app crashed. Read the last entry in `error.log` in the build output folder, explain in Hebrew what happened, and fix the cause.

אפשר להריץ גם מ-Visual Studio: פותחים את קובץ ה-`.sln` ולוחצים F5.

## 6.3: Claude בודק את המערכת דרך המסכים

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

אחרי כל שינוי גדול, ובסוף כל אחד מהשלבים 7 עד 9:

> Add screen tests for what we changed in this phase to `ScreenTests.cs`, in the same way as the existing ones. Then run all the tests (`dotnet run --project <our project folder> -- --test docs/design/tests`), and fix the code until they pass. Do not make an existing test easier; if it no longer matches our documents, tell me first.

## 6.4: בדיקה שלכם

עברו על כל המסכים. בעיה שחוזרת בכולם? Prompt אחד שמתקן את כולם.

---

# שלב 7: מכונות מצבים (שיעורי בית, לא נלמד בשיעור)

## 7.0: הוספת תרשימי המצבים

הריצו את זה כשתרשימי המצבים של חלק ג׳ מוכנים (אחד או שניים). שימו ב-`docs/` את המסמך של חלק ג׳, או ב-`docs/design/` ייצוא של התרשימים (`.xmi`, ‏PNG,‏ SVG או HTML).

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

## 7.1: איתור ישויות עם מצבים

> Read every `docs/design/state-diagram-*.md`. For each entity, list:
>
> - The entity name
> - Every state in the diagram
> - Every transition, including the source state, target state, the trigger (event/method name), the guard (condition for the transition to fire), and any side effects in other entities
>
> Do not implement anything yet. Just produce the inventory and ask for confirmation that it matches my design.

## 7.3: יישור המתודות לפי התרשים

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

## 7.5: כפתור לכל מעבר

> On `<EntityName>Panel.cs`, make the action buttons match `docs/design/state-diagram-<EntityName>.md`: one button per transition that a user triggers, with a Hebrew verb, and no control that edits the status directly. Enable a button only when the selected row is in the transition's source state. Each button calls the transition method, shows the Hebrew message if the transition was refused, and refreshes the list on success. Remove buttons that no longer match a transition.

---

# שלבים 8-10: שיעורי בית

לבדיקת הדוחות, לבדיקת התרחישים המורכבים ולליטוש הממשק, ראו את ה-Prompts המלאים ב-`LESSON_STEPS` (שלבים 8 עד 10). כל אחד מהם פועל באותה תבנית: מדביקים Prompt ואז בודקים.
