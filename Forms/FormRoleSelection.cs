using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantMenu.Forms
{
    public partial class FormRoleSelection : Form
    {
        public FormRoleSelection()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            using (FormAdmin form = new FormAdmin())
            {
                form.ShowDialog(this);
            }
        }

        private void btnWaiter_Click(object sender, EventArgs e)
        {
            using (FormWaiter form = new FormWaiter())
            {
                form.ShowDialog(this);
            }
        }

        private void btnChef_Click(object sender, EventArgs e)
        {
            using (FormChef form = new FormChef())
            {
                form.ShowDialog(this);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
