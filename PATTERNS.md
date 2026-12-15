# PATTERNS.md: Shared Architecture Conventions for SAD Student Projects

This file documents the conventions every SAD student project follows. **Inherit these patterns as-is in your own project's `CLAUDE.md` (by reference or by copy).** Your `CLAUDE.md` should describe your own domain (entities, use cases, decisions) and lean on this file for the architectural pieces that don't change between projects.

If you find yourself wanting to violate a rule here, raise it with the instructor first. These decisions are intentional for pedagogical reasons; the cost of deviating is paid by you and by anyone trying to read your code.

---

## The Human vs. AI Distinction: Course-Wide Principle

This distinction is central to how you should approach work in this course. Do not blur it.

**Humans must do this** (AI cannot substitute, even though AI will later use the output):
- Organizational context: who the business is, what problem it has, why it matters
- Stakeholder identification and needs elicitation
- Problem statement and project scope
- Initial domain modeling: what entities exist, what relationships make sense
- Deciding which use cases exist and which don't (e.g., deciding Login is an NFR, not a UC)
- Prioritization and tradeoffs

**AI can accelerate this** (once the human thinking is done):
- Structuring requirements into user story format
- Writing VP18-style UC specs from a brief description
- Generating the UC diagram HTML from the spec data
- Generating entity classes, stored procedures, and panels from UC specs + implementation notes
- Checking consistency between artifacts (traceability)

Project artifacts are produced in this order: organization/problem context → requirements → UC specs → code. Each is input to the next.

---

## Architecture: Key Patterns

### Entity Pattern
Every entity class is self-contained. Each one owns:
- Private fields + getters/setters
- Constructor with `bool is_new`: if `true`, calls `getNextXYZId()` to assign a new PK, then calls `createXYZ()`, and adds to `Program.list` only if it returned `true`; if `false`, just sets fields (used during loading)
- `createXYZ()`, `updateXYZ()`, `deleteXYZ()`: each builds a `SqlCommand` with a stored procedure. `SQL_CON.execute_non_query` shows the success or error message itself, so a panel adds no message of its own, and returns `true` on success; all three methods return that value. **The lists change only when the database did:** `deleteXYZ()` removes the object from `Program.XYZs` only on `true`, and a panel whose `updateXYZ()` returned `false` puts the previous values back (see `WorkerPanel`)
- `static initXYZs()`: loads all records from DB into `Program.XYZs`, always calls constructor with `is_new = false`
- `static seekXYZ(id)`: searches `Program.XYZs` by ID
- `static getNextXYZId()`: returns `max(id) + 1` over `Program.XYZs` (or `1` if the list is empty). See "Primary Key Strategy" below.

### Primary Key Strategy
**Primary keys are assigned in C#, not by the database.**

- DDL: every PK is `INT NOT NULL PRIMARY KEY`. Do **not** use `IDENTITY(1,1)`.
- The entity class's `static getNextXYZId()` returns `max(id) + 1` over the in-memory list.
- The `is_new` constructor calls `getNextXYZId()` before `createXYZ()` to assign the new row's PK.
- Create stored procedures take the PK as the first parameter (`@<entity>_id`). They do **not** use `SCOPE_IDENTITY()` and do **not** return the new ID.

This is deliberate: students can read the full lifecycle of an ID in one place (the C# constructor), and DB writes are deterministic from the entity's state. Concurrency is not a concern in the single-user teaching context.

### Enumerations: CHECK Constraint, Never a Lookup Table
An attribute with a fixed set of values (status, type, role, category) is an **enumeration**, not a related entity.

- **DB:** store it as text on the entity's own column (`NVARCHAR(20)`) with a `CHECK (<column> IN (N'…', N'…'))` constraint listing every legal value. **Do not create a lookup/reference table, and do not make it a foreign key.**
- **C#:** declare a matching `enum`. Where the values contain spaces, use underscores in the enum and a small `XyzHelper` with `ToDisplayString()` / `FromDisplayString()` to convert.
- **UI:** populate combo boxes from `Enum.GetValues(typeof(Xyz))`, never from a DB query.
- The `CHECK` list and the `enum` must stay identical; adding a value means editing both and re-running the schema script.

A separate table is for data users create and change. A fixed value list is already declared in code; a second copy in a table adds a join, a load step and a way for the two to drift apart. *(Sample project example: `Title` enum in `Title.cs` + `CK_WORKER_TITLE` on `Workers.workerTitle`.)*

### In-Memory Lists
All data lives in `Program.*` static lists after startup. No DB calls during normal use except writes.

`initLists()` load order is strict: **base entities first, then entities with FK references, then association classes last.** Each project's CLAUDE.md states its own concrete order.

### DB Operations
All DB access goes through stored procedures. **No ad-hoc SQL strings in application code.** This is an NFR.

- **Close every reader.** Each `initXyz()` ends with `rdr.Close()` after its `while` loop. `SQL_CON.execute_query` opens the reader with `CloseConnection`, so this also closes the connection. Without it, every list that is loaded leaves a connection open.
- **One message per action.** `SQL_CON` shows the message when the database refuses. An entity method then returns `SQL_CON.AlreadyShown` (an empty text, which `Theme.Error` does not show), not a message of its own.

### Business Logic Lives in C#
Every rule, validation, calculation, report aggregation and multi-entity action is a method on an entity class, with the source rule (`BR-n`) in a comment. Stored procedures only load and save rows: no conditions, no calculations, no `GROUP BY`, no updates of other tables. This is a requirement of Part C.

- **Panels hold no rules.** They call an entity method and show the Hebrew message it returns.
- **Check everything, then change.** An action method checks all its conditions before its first change.
- **Saving several rows together** goes through one method in `SQL_CON` that runs the CRUD commands inside a single `SqlTransaction`: all of them are saved, or none.
- **Actions started by time** (reminders, expiry, daily checks) run when the application starts, from `Program.runTimeActions()`. No timer, background service or scheduled task. Each is a `static int` method that handles everything due by now, never handles the same thing twice, and returns how many rows it handled. The use case diagram still shows «system» זמן as the actor.
- **A status changes only through an action method** (`cancel()`, `approve()`), never by editing the field.

### Panel Navigation
Single-window model. All screens are `UserControl` panels. Navigation: `mainForm.showPanel(new XYZPanel())`. Every panel has a Back button; `mainForm.showHome()` returns to the logged-in role's home. **No additional Forms or dialogs during normal operation.**

### Inheritance: Table-per-Subclass
When an entity has subtypes, use table-per-subclass: a base table for the parent + one table per subclass holding only the subclass's unique fields + a FK to the base table. Load with a LEFT JOIN and check for `DBNull.Value` to determine subtype. *(Sample project example: `Order` base with `DeliveryOrder` / `PickupOrder` subclasses.)*

### Association Class
When a many-to-many relationship has its own attributes, model it as an association class linking the two sides. In the C# class, both sides are stored as **object references, not IDs**. *(Sample project example: `OrderItem` linking `Order` ↔ `Product` with quantity and unit price.)*

### No Service Layer
Entity classes own their own DB methods. One file per entity. This is intentional for teaching: students see the full lifecycle of an entity in one place.

---

## UC Diagram: Conventions

The diagram is generated from inline JavaScript data and rendered by an external shared script. Rules:

- All data globals must use `var` (not `const`/`let`) so they become `window` properties
- Wireframes are embedded as `useCaseDocs[id].wireframe` HTML strings, **not** as separate files
- All wireframe visible text must be in Hebrew; all form fields use `disabled`; no `<script>` tags inside wireframes
- The `[hidden] { display: none !important; }` style override is required in `<head>` for tab switching to work
- **Login/authentication must never appear as a UC.** Note it only in the `assumptions` array.

### Two-Layer UC Spec Format
Each detailed UC has two sections:
1. **Formal spec** (analysis level): behavioral, technology-neutral. No class names, SP names, or field names.
2. **Implementation Notes** (design level, clearly labelled): maps behavioral steps to specific classes, methods, and stored procedures.

This separation is intentional and pedagogically important. Do not merge them.

---

## Language Conventions

| Context | Language |
|---|---|
| C# code (classes, methods, variables) | English |
| UI labels, button text, MessageBox text | Hebrew |
| DB text fields | Hebrew (use `NVARCHAR`, never `VARCHAR`) |
| Student guide docs (`docs/*.md`) | Hebrew |
| Analysis documents (requirements, data dictionary, business rules, UC specs) | The language the team wrote them in, usually Hebrew with English names. Never translate them. (In this sample: English) |
| UC diagram text (actor labels, UC names, flow steps) | Hebrew |

### RTL Layout for Hebrew UI

RTL and the visual design come from one place, `Theme.cs`. `mainForm.showPanel` calls `Theme.Apply` on every screen, so a panel never sets `RightToLeft`, colors or fonts itself.

- **Root form:** `RightToLeft = Yes` and `RightToLeftLayout = true` (title bar). `RightToLeftLayout` does not reach the panels inside the form; `Theme` handles them.
- **Layout with panels, not positions.** Use `TableLayoutPanel`, `FlowLayoutPanel` and `Dock`. The first two mirror themselves in RTL; controls with a fixed `Location` do not, and break on laptops with 125% or 150% scaling. `Dock` does not mirror: `Dock = Right` is the right side of the screen.
- **Alignment is mirrored too.** Under RTL, `MiddleLeft` means the Hebrew starting side, the right.
- **Fields typed left to right** (phone, email, link, password): `Tag = "ltr"` on the text box.
- **Messages only through** `Theme.Info`, `Theme.Error` and `Theme.Confirm`. A plain `MessageBox.Show` displays Hebrew left to right.
- **Phone, email or code inside a Hebrew sentence:** wrap it with `Theme.Ltr(...)` so it does not flip. Tables do this by themselves.
- **Dates** are `dd/MM/yyyy`, set once by `Theme.InitHebrew()` in `Main`.
- **Database:** every column that can hold Hebrew is `NVARCHAR`, including addresses and free text, and Hebrew values in SQL are written `N'...'`. Otherwise the text is saved as `?????`.

### Visual Design
- The choices (palette, font, menu, buttons, tables, density) are the `DESIGN CHOICES` block at the top of `Theme.cs`, produced by `design/design-picker.html`. To change the design, choose again and replace that block only.
- Panels say what a control **is** with `Tag`, and `Theme` decides how it looks: `title`, `subtitle`, `muted`, `card`, `brand`, `primary`, `danger`, `ltr`.
- Each role's home panel defines one list of `MenuEntry`; the tiles and the menu are both built from it. An entry is a screen, not a use case: use cases on the same subject share one entry, about 10 entries at most.
- **A screen with several parts** uses a `TabControl`. `Theme` gives it Hebrew direction and colors, so the panel only adds the pages.
- Every use case in scope has a screen, or a button on one (`docs/design/screen-map.md`): manage, view (read-only), action, or report.
- `WorkerPanel` is the model for every screen that manages or views data. What must be copied from it:
  - **Back** always calls `mainForm.showHome()`, never a fixed home panel, because the same screen can serve several roles.
  - `SelectionChanged` loads a row only when `grid.Focused`. The table selects a row by itself while it loads, and without this check Delete could remove a row that nobody chose.
  - Every row keeps its object in `Tag`.
- **The logged-in user is passed along:** `LoginPanel` gives the user object to the constructor of the home panel (`new CRUDPanel(emp)`), and the home panel gives it to every screen that shows only that user's data (`new WatchOrdersPanel(emp)`).
- **Who sees what:** an actor who handles only their own data, such as a customer, sees, edits and cancels only their own rows. If the same entity also has a staff screen, the panel gets the user as a parameter, and `null` means all the rows.
- **Fields by type:** linked entity: a combo box that shows names. Fixed values: a combo box with Hebrew labels. Date: `DateTimePicker` (with `ShowCheckBox` if it may be empty). Number: `NumericUpDown`. Yes/no: `CheckBox`. An ID that the system assigns is not shown as a field.
- **Values stored in English** (status codes, true/false) are shown in Hebrew, in tables and in lists, as `TitleHelper` does.
- **Tables:** show names, not internal numbers. `Theme` sets the column widths by content; with more than 6 columns, leave the less important ones to the details card.
- `dotnet run --project <project> -- --screens docs/design/screens` saves a picture of every screen, to check how they look.
- `dotnet run --project <project> -- --test docs/design/tests` uses the screens like a real user (`ScreenTests.cs`): logs in as each role, fills fields, clicks buttons, and checks the screen and the database. Every test runs in a transaction that is cancelled at the end, so the data does not change. All database access must go through `SQL_CON`, otherwise it escapes that transaction.

---

## Git

The repository is the group's shared state; the database is not. Anything a teammate
needs in order to reproduce the project must be committed.

- **Commit at the phase boundaries** listed in `LESSON_STEPS`. `git pull` before starting
  work, push when the phase is done.
- **Never commit credentials or build output:** `.mcp.json`, `app.config`, `cloned/`,
  `bin/`, `obj/`. The `.gitignore` already covers these; do not override it. If
  credentials are pushed by mistake, rotate the password: deleting the file does not
  remove it from history.
- **Schema changes go into `scripts/*.sql` and get committed.** Never apply a change by
  hand to the database alone: the database is a derived artifact, and a teammate who
  pulls and re-runs the scripts would silently lose the change.
- **Claude runs the git commands.** Students should not run git in the terminal: it is
  often not on the terminal's PATH on student machines, which produces a confusing
  "command not found".

---

## Decisions Already Made: Do Not Revisit Without Discussion

These apply across all SAD projects:

- **Login is not a UC.** Authentication is an NFR precondition. A `LoginPanel` is a technical artifact. Do not add Login to UC diagrams or UC specs.
- **Wireframes belong inside the UC diagram modal**, not in separate files.
- **No ad-hoc SQL.** All DB operations use stored procedures.
- **No service layer.** Entity classes own their own DB methods and the business logic.
- **No business logic in SQL.** Stored procedures are CRUD only; rules and calculations are C# methods.
- **Single window, panel navigation.** No additional forms or dialogs during normal operation.
