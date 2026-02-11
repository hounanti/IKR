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
using IKR.database;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace IKR
{
    public partial class Authorization : Form
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            using (var db = new ModelEF())
            {
                var Authorization = db.Workers.FirstOrDefault(u => u.Login == textBoxLogin.Text && u.Password == textBoxPassword.Text);

                if (Authorization != null)
                {
                    CurrentUser.Employee = Authorization;

                    Menu menu = new Menu();
                    menu.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                }
            }
        }

        private void Authorization_Load(object sender, EventArgs e)
        {

        }
    }
}
