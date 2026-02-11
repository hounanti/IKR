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
using System.Windows;

namespace IKR
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            LoadUserData();

        }

        private void LoadUserData()
        {
            if (CurrentUser.Employee == null)
            {
                MessageBox.Show("Ошибка данных пользователя!");
                return;
            }

            lbWelcome.Text = $"Добро пожаловать, {CurrentUser.Employee.First_Name}";
            lbRole.Text = $"Ваша роль: {CurrentUser.Employee.Role}";

            btnGoods.Visible = true;
            btnSold.Visible = true;
            btnWorkers.Visible = true;

            switch (CurrentUser.Employee.Role.Trim())
            {
                case "Администратор":
                    btnGoods.Visible = false;
                    break;
                case "Продавец":
                    btnSold.Visible = false;
                    break;
                case "Директор":
                    btnWorkers.Visible = false;
                    break;
            }
        }

        private void btnWorkers_Click(object sender, EventArgs e)
        {
            Workers workers = new Workers();
            workers.Show();
            this.Hide();
        }

        private void btnGoods_Click(object sender, EventArgs e)
        {
            Goods goods = new Goods();
            goods.Show();
            this.Hide();
        }

        private void btnSold_Click(object sender, EventArgs e)
        {
            Sold_item sold = new Sold_item();
            sold.Show();
            this.Hide();
        }
    }
}
