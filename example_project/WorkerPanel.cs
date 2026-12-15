using System;
using System.Windows.Forms;

namespace Example_Project
{
    /// <summary>
    /// מסך CRUD מלא לישות אחת: רשימה, פרטים וכפתורים. זו התבנית לכל מסכי ה-CRUD.
    /// בחירת שורה ברשימה טוענת אותה לשדות לעדכון. "עובד חדש" מנקה את השדות להוספה.
    /// </summary>
    public partial class WorkerPanel : UserControl
    {
        //העובד שנבחר ברשימה, או null כשמוסיפים עובד חדש
        private Worker selected;

        public WorkerPanel()
        {
            InitializeComponent();
            foreach (Title t in Enum.GetValues(typeof(Title)))
            {
                comboBox_job.Items.Add(TitleHelper.ToDisplayString(t));
            }
            loadList();
        }

        //מילוי הרשימה מחדש מהזיכרון. כל שורה שומרת את האובייקט שלה ב-Tag
        private void loadList()
        {
            grid.Rows.Clear();
            foreach (Worker w in Program.Workers)
            {
                int row = grid.Rows.Add(w.getId(), w.getName(), TitleHelper.ToDisplayString(w.getTitle()));
                grid.Rows[row].Tag = w;
            }
            showDetails(null);
        }

        private void showDetails(Worker w)
        {
            selected = w;
            label_details.Text = w == null ? "עובד חדש" : "עדכון עובד";
            textBox_id.Text = w == null ? "" : w.getId();
            textBox_id.Enabled = w == null;          //מזהה נקבע רק ביצירה
            textBox_name.Text = w == null ? "" : w.getName();
            comboBox_job.Text = TitleHelper.ToDisplayString(w == null ? default(Title) : w.getTitle());
            button_delete.Visible = w != null;
            if (w == null) grid.ClearSelection();
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            //רק בחירה של המשתמש. בזמן טעינת הרשימה הטבלה בוחרת שורה בעצמה
            if (grid.Focused && grid.SelectedRows.Count == 1)
                showDetails((Worker)grid.SelectedRows[0].Tag);
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            string id = textBox_id.Text.Trim();
            string name = textBox_name.Text.Trim();
            if (id == "") { Theme.Error("יש להזין תעודת זהות"); return; }
            if (name == "") { Theme.Error("יש להזין שם"); return; }
            if (selected == null && Worker.seekWorker(id) != null) { Theme.Error("כבר קיים עובד עם תעודת זהות זו"); return; }

            Title title = TitleHelper.FromDisplayString(comboBox_job.Text);
            if (selected == null)
            {
                new Worker(id, name, title, true);
                if (Worker.seekWorker(id) == null) return;   //השמירה נכשלה. מה שהוקלד נשאר במסך
            }
            else
            {
                string oldName = selected.getName();
                Title oldTitle = selected.getTitle();
                selected.setName(name);
                selected.setTitle(title);
                if (!selected.updateWorker())
                {
                    //השמירה נכשלה. מחזירים את הערכים הקודמים, כדי שהרשימה תתאים לבסיס הנתונים
                    selected.setName(oldName);
                    selected.setTitle(oldTitle);
                    return;
                }
            }
            loadList();
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (!Theme.Confirm("למחוק את " + selected.getName() + "? גם ההזמנות שלו יימחקו.")) return;
            selected.deleteWorker();
            loadList();
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            showDetails(null);
            textBox_id.Focus();
        }

        private void button_back_Click(object sender, EventArgs e)
        {
            mainForm.showHome();
        }
    }
}
