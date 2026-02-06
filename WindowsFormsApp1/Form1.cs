using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           пользователи user = db.пользователи.Find(LoginTxt.Text);
            if (user != null)
            {
                if (user.пароль == PswTxt.Text) 
                {
                    if (user.роль == 1)  //администратор системы
                    {
                        AdminF frm = new AdminF();
                        frm.ShowDialog();
                    }
                    if (user.роль == 2) //обычный пользователь системы
                    {
                        UserF frm = new UserF();
                        frm.ShowDialog();
                    }    
                }
            }
            MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные");
        }
    }
}
