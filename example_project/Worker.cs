using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Example_Project
{
    public class Worker
    {
        // =====================================================================
        // שדות
        // =====================================================================
        private string workerId;
        private string workerName;
        private Title workerTitle;
        private List<Order> orders;

        // =====================================================================
        // בנאי
        // is_new = true  → מופע חדש שנוצר ע"י המשתמש → שמור ב-DB
        //                  נכנס לרשימה רק אם השמירה הצליחה
        // is_new = false → מופע שנטען מה-DB → לא שומרים שוב
        // =====================================================================
        public Worker(string id, string name, Title title, bool is_new)
        {
            this.workerId = id;
            this.workerName = name;
            this.workerTitle = title;
            if (is_new && this.createWorker())
            {
                Program.Workers.Add(this);
            }
        }

        // =====================================================================
        // Getters & Setters
        // =====================================================================
        public string getId() { return this.workerId; }
        public string getName() { return this.workerName; }
        public Title getTitle() { return this.workerTitle; }

        public void setName(string name) { this.workerName = name; }
        public void setTitle(Title t) { this.workerTitle = t; }

        // =====================================================================
        // ניהול רשימת ההזמנות של העובד (קשר One-to-Many)
        // =====================================================================
        public List<Order> getOrders()
        {
            if (orders == null)
                orders = new List<Order>();
            return orders;
        }

        public void addOrder(Order newOrder)
        {
            if (newOrder == null)
                return;
            if (this.orders == null)
                this.orders = new List<Order>();
            if (!this.orders.Contains(newOrder))
            {
                this.orders.Add(newOrder);
                newOrder.setWorker(this);
            }
        }

        public void removeOrder(Order oldOrder)
        {
            if (oldOrder == null)
                return;
            if (this.orders != null && this.orders.Contains(oldOrder))
            {
                this.orders.Remove(oldOrder);
            }
        }

        // =====================================================================
        // פעולות מול בסיס הנתונים (CRUD)
        // ה-title נשמר כטקסט ב-DB באמצעות TitleHelper
        // =====================================================================
        public bool createWorker()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "EXECUTE SP_add_worker @id, @name, @title";
            cmd.Parameters.AddWithValue("@id", this.workerId);
            cmd.Parameters.AddWithValue("@name", this.workerName);
            cmd.Parameters.AddWithValue("@title", TitleHelper.ToDisplayString(this.workerTitle));
            SQL_CON SC = new SQL_CON();
            return SC.execute_non_query(cmd);
        }

        public bool updateWorker()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "EXECUTE dbo.SP_Update_worker @id, @name, @title";
            cmd.Parameters.AddWithValue("@id", this.workerId);
            cmd.Parameters.AddWithValue("@name", this.workerName);
            cmd.Parameters.AddWithValue("@title", TitleHelper.ToDisplayString(this.workerTitle));
            SQL_CON SC = new SQL_CON();
            return SC.execute_non_query(cmd);
        }

        public bool deleteWorker()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "EXECUTE dbo.SP_delete_worker @id";
            cmd.Parameters.AddWithValue("@id", this.workerId);
            SQL_CON SC = new SQL_CON();
            //יוצא מהרשימה רק אם המחיקה בבסיס הנתונים הצליחה
            if (!SC.execute_non_query(cmd)) return false;
            Program.Workers.Remove(this);
            return true;
        }

        // =====================================================================
        // מתודות סטטיות: טעינה וחיפוש
        // =====================================================================

        //טעינת כל העובדים מבסיס הנתונים לרשימה בזיכרון
        public static void initWorkers()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "EXECUTE dbo.Get_all_Workers";
            SQL_CON SC = new SQL_CON();
            SqlDataReader rdr = SC.execute_query(cmd);

            Program.Workers = new List<Worker>();

            while (rdr.Read())
            {
                string id = rdr.GetValue(0).ToString();
                string name = rdr.GetValue(1).ToString();
                Title title = TitleHelper.FromDisplayString(rdr.GetValue(2).ToString());

                Worker w = new Worker(id, name, title, false);
                Program.Workers.Add(w);
            }
            rdr.Close();   //סוגר גם את החיבור לבסיס הנתונים
        }

        //חיפוש עובד לפי תעודת זהות
        public static Worker seekWorker(string id)
        {
            foreach (Worker w in Program.Workers)
            {
                if (w.getId() == id)
                    return w;
            }
            return null;
        }
    }
}
