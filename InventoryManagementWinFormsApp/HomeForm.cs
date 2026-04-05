using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryManagementWinFormsApp
{
    public partial class HomeForm : Form
    {
        private Form activateForm = null;
        private void openChildForm(Form childForm)
        {
            if (activateForm != null)
            {
                activateForm.Close();
            }

            activateForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            MainPanel.Controls.Add(childForm);

            MainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        public HomeForm()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UsersButton_Click(object sender, EventArgs e)
        {
            openChildForm(new UserForm());
        }

        private void HomeFormCloseButton_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}