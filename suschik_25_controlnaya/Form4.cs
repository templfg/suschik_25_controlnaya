using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using suschik_25_controlnaya.ModelDB;

namespace suschik_25_controlnaya
{
    public partial class FormTenats : Form
    {
        public FormTenats()
        {
            InitializeComponent();
        }

        ModelDB.ModelDB model = new ModelDB.ModelDB();

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            FormMenu form = new FormMenu();
            form.Show();
            this.Hide();
        }

        private void FormTenats_Load(object sender, EventArgs e)
        {
            tenantsBindingSource.DataSource = model.Tenants.ToList();
        }
    }
}
