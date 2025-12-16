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
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        Workers worker;
        private Form FormMoveTo = null;

        private void MoveToForm()
        {
            FormMoveTo.Show();
            this.Hide();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            worker = Settings.worker;

            labelName.Text = $"{worker.First_Name} {worker.Second_Name} {worker.Middle_Name}";
            labelRole.Text = worker.Role;

            switch (worker.Role)
            {
                case "Администратор":
                    buttonMoveTo.Text = "Показать Арендаторов";
                    FormMoveTo = new FormTenats();
                    break;
                case "Менеджер А":
                case "Менеджер С":
                    buttonMoveTo.Text = "Показать ТЦ";
                    FormMoveTo = new FormMall();
                    break;
            }
        }

        private void buttonMoveTo_Click(object sender, EventArgs e)
        {
            MoveToForm();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Settings.worker = null;
            FormMoveTo = new FormAuthorization();
            MoveToForm();
        }
    }
}
