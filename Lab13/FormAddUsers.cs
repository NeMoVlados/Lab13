using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab13.DBContext;

namespace Lab13
{
    public partial class FormAddUsers : Form
    {
        public FormAddUsers()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void FormAddUsers_Load(object sender, EventArgs e)
        {
            bindingSourceRole.DataSource = model.Roles.ToList();
        }
        

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            Regex reg = new Regex(@"^[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,6}$",RegexOptions.IgnoreCase);
            if (!reg.IsMatch(emailtextBox.Text))
            {
                MessageBox.Show("Почта не соотвествует требованиям!");
                return;
            }
            if (!passwordtextbox.Text.Equals(paasswordtextBox2.Text))
            {
                MessageBox.Show("Пароли не равны!");
                return;
            }
            if (String.IsNullOrWhiteSpace(LogintextBox.Text) ||
            String.IsNullOrWhiteSpace(passwordtextbox.Text) ||
            String.IsNullOrWhiteSpace(first_NametextBox.Text) ||
            String.IsNullOrWhiteSpace(second_NametextBox.Text) ||
            !maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            //Заполнение данных о новом пользователе
            Users users = new Users();
            users.ID = 0;
            users.Login = LogintextBox.Text;
            users.Password = passwordtextbox.Text;
            users.Email = emailtextBox.Text;
            users.Phone = maskedTextBox1.Text;
            users.First_Name = first_NametextBox.Text;
            users.Second_Name = second_NametextBox.Text;
            users.RoleID = (int)roleIDcomboBox.SelectedValue;
            users.Gender = radioButtonMen.Checked ? "Мужской" : "Женский";
            try
            {
                //сохранение данных в БД
                model.Users.Add(users);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show(" Данные добавленны!");
            Close();
        }
    }
}

