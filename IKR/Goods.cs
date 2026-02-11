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
    public partial class Goods : Form
    {
        public Goods()
        {
            InitializeComponent();
        }

        private void Goods_Load(object sender, EventArgs e)
        {
            using (var db = new ModelEF())
            {
                var items = db.Goods.ToList();

                foreach (var item in items)
                {
                    if (item.Image == null || item.Image.Length == 0)
                    {

                    }
                
                }
            }
        }
    }
}
