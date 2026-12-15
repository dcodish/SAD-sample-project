# How to fill the design picker for a project

`design-picker.html` is a ready page. Never edit it. It reads the project's own content from `design-data.js`, which sits next to it. Without that file it shows the sample project.

Write `design-data.js` in exactly this shape. All visible text is in Hebrew.

```js
window.PROJECT = {
  systemName: "סטודיו נועם",                       // short: it is the window title and the menu heading
  tagline: "שיעורים, מנויים ומתאמנות במקום אחד",    // one sentence: what the system gives its users
  user: "נועם",                                    // a first name from the seed data
  menu: ["ניהול מתאמנות", "לוח שיעורים", "מנויים", "מדריכות", "דוח נוכחות"],   // 4 to 8 items: the home screen of the main role
  screen: {                                        // the central management screen. title must be one of the menu items
    title: "ניהול מתאמנות",
    formTitle: "עדכון מתאמנת",
    newLabel: "מתאמנת חדשה",
    fields: [                                      // 3 to 6 fields, from the data dictionary
      { label: "שם מלא", value: "דנה לוי", type: "text" },
      { label: "טלפון", value: "054-1234567", type: "ltr" },        // ltr: phone, email, link
      { label: "סוג מנוי", value: "חודשי", type: "select" },         // select: a list of allowed values
      { label: "תאריך הצטרפות", value: "03/11/2026", type: "text" }
    ],
    columns: ["שם מלא", "טלפון", "סוג מנוי"],      // 3 or 4 columns
    rows: [                                        // 5 or 6 rows, as many values as columns. The form shows the second row
      ["מאיה כהן", "052-7654321", "כרטיסייה"],
      ["דנה לוי", "054-1234567", "חודשי"]
    ]
  },
  palettes: [                                      // exactly 2 palettes that come from this domain
    { name: "חימר ומרווה", primary: "#7A4B3A", accent: "#8FA58C", background: "#FAF6F2", surface: "#FFFFFF", ink: "#33261F" }
  ],
  designs: [                                       // exactly 4 complete designs
    { name: "סטודיו שקט", why: "…", palette: "חימר ומרווה", nav: "Side", login: "Split",
      buttons: "Soft", tables: "Lines", font: "Gisha", density: "Comfortable" }
  ]
};
```

## Where the content comes from

- **Main role:** the person who works in the system most of the day, usually an employee or the manager, not the customer. The menu is that role's use cases.
- **Central screen:** the entity that role handles most, usually the one with the most links in the class diagram. If its management screen is not one of the menu items, add it.
- **Fields:** `docs/00a-data-dictionary.md`. If a file you were told to read does not exist, take the same information from the class diagram, `scripts/create_database.sql` and `CLAUDE.md`.
- **Values stored in English** (status codes, true/false): show the Hebrew label that the project documents use. If there is none, translate it simply, and list those translations for the team when you finish.

## Allowed values

| Key | Values |
|---|---|
| `nav` | `Side`, `Top`, `Tiles` |
| `login` | `Split`, `Banner` |
| `buttons` | `Solid`, `Soft`, `Outline` |
| `tables` | `Striped`, `Lines`, `Header` |
| `font` | `Segoe UI`, `Arial`, `Gisha`, `David` |
| `density` | `Comfortable`, `Compact` |
| `palette` | one of your two palettes, or a built-in one: `ים עמוק`, `טורקיז`, `יער`, `שזיף`, `ורוד עתיק`, `טרקוטה`, `גרפיט`, `חרדל וכחול` |

## What makes a good set of designs

- **Each design answers something about this project.** `why` is one short Hebrew sentence, up to 20 words, that names the users, the work or the atmosphere of the organization, for example "המזכירה עובדת עם הטלפון ביד, ולכן הכול במסך אחד צפוף". A sentence that would fit any system is not good enough.
- **The four are really different**: four different palettes (your two, and two built-in ones that also suit the organization), and at least two different values of `nav`, `tables` and `density` across the set.
- **Palettes come from the domain**: the organization's brand, its place, its materials. If the organization already has brand colors, the first palette uses them. If it has none, do not invent a brand.
- `primary` fills large areas (menu, main buttons), so it is usually a deep color. `background` is almost white. `surface` stays `#FFFFFF`. `ink` is almost black. The page adjusts the text color by itself, so readability is never a problem.
- Use the team's own names for entities, fields and values. Do not invent any.
