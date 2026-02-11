using IKR.database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static IKR.Program;

namespace IKR
{
    public partial class Workers : Form
    {
        public Workers()
        {
            InitializeComponent();
        }
        private void RefreshData()
        {
            using (var db = new ModelEF())
            {
                dataGridView1.DataSource = db.Workers.ToList();
            }
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            var selectedWorker = dataGridView1.CurrentRow?.DataBoundItem as Workers;

            if (selectedWorker == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления");
                return;
            }

            if (MessageBox.Show("Удалить сотрудника?", "Внимание", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new ModelEF())
                {
                    db.Entry(selectedWorker).State = System.Data.Entity.EntityState.Deleted;
                    db.SaveChanges();
                    RefreshData();
                }
            }
            
        }

        private void Workers_Load(object sender, EventArgs e)
        {
            labelFIO.Text = $"Добро пожаловать, {CurrentUser.Employee.First_Name}";
            label3.Text = $"Ваша роль: {CurrentUser.Employee.Role}";
        }
    }
}
    

