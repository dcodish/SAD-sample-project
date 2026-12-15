using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace Example_Project
{
    /// <summary>
    /// מחלקה שאחראית על החיבור לבסיס הנתונים וביצוע שאילתות.
    /// כל פעולה מול בסיס הנתונים עוברת דרך מחלקה זו.
    ///
    /// שלושה סוגי פעולות:
    /// 1. execute_non_query - פעולות שמשנות נתונים (INSERT, UPDATE, DELETE)
    /// 2. execute_query    - פעולות שמחזירות נתונים (SELECT)
    /// 3. execute_transaction - כמה פעולות שמצליחות או נכשלות יחד
    /// </summary>
    class SQL_CON
    {
        SqlConnection conn;

        /// <summary>
        /// מה שמתודה של ישות מחזירה כשבסיס הנתונים סירב לשמור: ההודעה כבר הוצגה כאן, ולכן הטקסט ריק.
        /// Theme.Error לא מציג טקסט ריק, וכך המשתמש רואה הודעה אחת ולא שתיים.
        /// </summary>
        public const string AlreadyShown = "";

        public SQL_CON()
        {
            // ------------------------------------------------------------
            // אפשרות 1 (ברירת מחדל) - SQL Server מקומי, לפיתוח מהבית
            // שימו לב: שם ה-Instance תלוי בהתקנה שלכם. ברירת המחדל היא SQLEXPRESS,
            // אבל אם אצלכם הותקן שם אחר (SQLEXPRESS01, SQLEXPRESS02 וכו') - עדכנו בהתאם.
            // ------------------------------------------------------------
            conn = new SqlConnection("Data Source=localhost\\SQLEXPRESS;Initial Catalog=SAD_0;Integrated Security=True;TrustServerCertificate=True");

            // ------------------------------------------------------------
            // אפשרות 2 - Azure SQL Database (בסיס הנתונים המשותף של הקבוצה)
            // זו האפשרות שבה משתמשים בקורס. כדי לעבור אליה:
            // הפכו את השורה של אפשרות 1 להערה, בטלו את ההערה מהשורה שלמטה,
            // ומלאו את ארבעת הערכים שקיבלתם מיוצר בסיס הנתונים בקבוצה
            // (שרת, בסיס נתונים, שם משתמש, סיסמה - ראו PREREQS.md חלק C).
            //
            // אזהרה: אל תעלו קובץ עם סיסמה אמיתית ל-git.
            // ------------------------------------------------------------
            //conn = new SqlConnection("Server=tcp:<servername>.database.windows.net,1433;Initial Catalog=<database>;User ID=<username>;Password=<password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
        }

        //פתיחת חיבור וקישור הפקודה אליו. בזמן בדיקה כל הפקודות עוברות בחיבור של הבדיקה
        private void connect(SqlCommand cmd)
        {
            if (testTransaction == null)
            {
                conn.Open();
                cmd.Connection = conn;
                return;
            }
            if (testReader != null) testReader.Close();
            cmd.Connection = testConnection;
            cmd.Transaction = testTransaction;
        }

        /// <summary>
        /// ביצוע פעולה שמשנה נתונים בבסיס הנתונים (INSERT, UPDATE, DELETE).
        /// הפעולה לא מחזירה נתונים - רק מבצעת שינוי.
        ///
        /// הזרימה:
        /// 1. פתיחת חיבור לבסיס הנתונים
        /// 2. קישור הפקודה לחיבור
        /// 3. ביצוע הפקודה
        /// 4. סגירת החיבור (תמיד! גם אם הייתה שגיאה)
        /// </summary>
        /// <param name="cmd">פקודת SQL מוכנה עם פרמטרים</param>
        /// <param name="announce">false לשינוי שהמשתמש לא ביקש (סימון התראה כנקראה): נשמר בלי הודעת הצלחה</param>
        /// <returns>true אם הפעולה הצליחה</returns>
        public bool execute_non_query(SqlCommand cmd, bool announce = true)
        {
            try
            {
                connect(cmd);             // שלבים 1-2: פתיחת חיבור וקישור הפקודה אליו
                cmd.ExecuteNonQuery();     // שלב 3: ביצוע (INSERT/UPDATE/DELETE)
                if (announce) Theme.Info("הפעולה בוצעה בהצלחה");
                return true;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                Theme.Error("אי אפשר לשמור: כבר קיימת במערכת רשומה עם אותו ערך בשדה שחייב להיות ייחודי.");
                return false;
            }
            catch (SqlException ex) when (ex.Number == 547 && ex.Message.Contains("REFERENCE"))
            {
                Theme.Error("אי אפשר למחוק: יש במערכת נתונים שמקושרים לרשומה הזו.");
                return false;
            }
            catch (Exception ex)
            {
                Theme.Error("שגיאה בביצוע הפעולה: " + ex.Message);
                return false;
            }
            finally
            {
                // שלב 4: סגירת החיבור - חייבת לקרות תמיד!
                // finally מתבצע גם אם הייתה שגיאה וגם אם לא
                if (conn != null)
                {
                    conn.Close();
                }
            }
        }

        /// <summary>
        /// ביצוע שאילתה שמחזירה נתונים מבסיס הנתונים (SELECT).
        /// מחזירה SqlDataReader - אובייקט שמאפשר לקרוא את התוצאות שורה אחרי שורה.
        ///
        /// הזרימה:
        /// 1. פתיחת חיבור לבסיס הנתונים
        /// 2. קישור הפקודה לחיבור
        /// 3. ביצוע השאילתה וקבלת Reader
        /// 4. החזרת ה-Reader לשימוש הקוד הקורא
        ///
        /// שימו לב: החיבור לא נסגר כאן! הוא נשאר פתוח כי ה-Reader צריך אותו
        /// כדי לקרוא את השורות. מי שקורא חייב לסגור את ה-Reader בסוף (rdr.Close()),
        /// והסגירה שלו סוגרת גם את החיבור (CloseConnection).
        /// </summary>
        /// <param name="cmd">פקודת SQL מוכנה עם פרמטרים</param>
        /// <returns>SqlDataReader לקריאת התוצאות, או null אם הייתה שגיאה</returns>
        public SqlDataReader execute_query(SqlCommand cmd)
        {
            try
            {
                connect(cmd);             // שלבים 1-2: פתיחת חיבור וקישור הפקודה אליו
                SqlDataReader reader = cmd.ExecuteReader(     // שלב 3: ביצוע SELECT
                    testTransaction == null ? CommandBehavior.CloseConnection : CommandBehavior.Default);
                if (testTransaction != null) testReader = reader;
                return reader;            // שלב 4: החזרת התוצאות
            }
            catch (Exception ex)
            {
                conn.Close();
                Theme.Error("שגיאה בביצוע השאילתה: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// ביצוע כמה פעולות שמצליחות או נכשלות יחד (Transaction).
        /// אם אחת מהן נכשלת, אף אחת לא נשמרת. מוצגת הודעה אחת לכל הפעולות.
        /// </summary>
        /// <returns>true אם כל הפעולות נשמרו</returns>
        public bool execute_transaction(List<SqlCommand> commands, bool announce = true)
        {
            SqlTransaction transaction = null;
            bool testing = testTransaction != null;
            try
            {
                if (testing)
                {
                    if (testReader != null) testReader.Close();
                    testTransaction.Save("action");
                }
                else
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                }
                foreach (SqlCommand cmd in commands)
                {
                    cmd.Connection = testing ? testConnection : conn;
                    cmd.Transaction = testing ? testTransaction : transaction;
                    cmd.ExecuteNonQuery();
                }
                if (!testing) transaction.Commit();
                if (announce) Theme.Info("הפעולה בוצעה בהצלחה");
                return true;
            }
            catch (Exception ex)
            {
                if (testing) testTransaction.Rollback("action");
                else if (transaction != null) transaction.Rollback();
                Theme.Error("הפעולה לא בוצעה, ושום דבר לא נשמר: " + ex.Message);
                return false;
            }
            finally
            {
                conn.Close();
            }
        }

        // =====================================================================
        // מצב בדיקה (ראו ScreenTests.cs): כל הפקודות רצות ב-Transaction אחת
        // שמתבטלת בסוף, ולכן הבדיקה לא משנה את בסיס הנתונים
        // =====================================================================
        private static SqlConnection testConnection;
        private static SqlTransaction testTransaction;
        private static SqlDataReader testReader;

        public static void beginTest()
        {
            testConnection = new SQL_CON().conn;
            testConnection.Open();
            testTransaction = testConnection.BeginTransaction();
        }

        public static void endTest()
        {
            if (testReader != null) testReader.Close();
            testReader = null;
            testTransaction.Dispose();    // בלי Commit, ולכן הכול מתבטל
            testTransaction = null;
            testConnection.Close();
        }
    }
}
