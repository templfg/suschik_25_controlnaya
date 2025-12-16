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
    public partial class FormAuthorization : Form
    {
        public FormAuthorization()
        {
            InitializeComponent();
        }

        ModelDB.ModelDB model = new ModelDB.ModelDB();

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxLogin.Text) || String.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            Workers worker = model.Workers.ToList().FirstOrDefault(x =>
                              x.Login == textBoxLogin.Text &&
                              x.Password == textBoxPassword.Text);
            
            
            if (worker != null)
            {
                if (worker.Role == "Удален")
                {
                    MessageBox.Show("Пользователь удален!");
                    return;
                }
                Settings.worker = worker;

                FormMenu form = new FormMenu();
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Логин или пароль неверны!");
            }
        }
    }
}
