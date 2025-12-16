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
    public partial class FormMall : Form
    {
        public FormMall()
        {
            InitializeComponent();
        }

        ModelDB.ModelDB model = new ModelDB.ModelDB();

        private void FormMall_Load(object sender, EventArgs e)
        {
            mallBindingSource.DataSource = model.Mall.ToList();
        }

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            FormMenu form = new FormMenu();
            form.Show();
            this.Hide();
        }
    }
}
