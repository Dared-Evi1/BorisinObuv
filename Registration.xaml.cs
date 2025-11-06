using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BorisinObuv
{
    /// <summary>
    /// Логика взаимодействия для Registration.xaml
    /// </summary>
    public partial class Registration : Page
    {
        public User user;
        public List<User> currentUsers;

        public Registration()
        {
            InitializeComponent();
        }


        private void Welcome_Click(object sender, RoutedEventArgs e)
        {
            string login = Login.Text;
            string password = Password.Text;
            if (login == "" || password == "")
            {
                MessageBox.Show("Есть пустые поля");
                return;
            }

            user = Борисин_ОбувьEntities1.GetContext().User.ToList().Find(p => p.Login == login && p.Password == password);
            if (user != null)
            {
                Manager.MainFrame.Navigate(new ProductPage(user));
                Login.Text = "";
                Password.Text = "";
            }
            else
            {
                MessageBox.Show("Введены неверные данные");
            }
        }

        private void Gost_Click(object sender, RoutedEventArgs e)
        {
            user = null;
            Manager.MainFrame.Navigate(new ProductPage(user));
            Login.Text = "";
            Password.Text = "";
        }

    }
}
