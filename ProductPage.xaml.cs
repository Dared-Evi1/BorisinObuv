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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public User _user;
        public string logi;
        public string rol;
        private Product _selectedProduct;

        public ProductPage(User user)
        {
            InitializeComponent();
            var currentProducts = Борисин_ОбувьEntities1.GetContext().Product.ToList();
            ProductListView.ItemsSource = currentProducts;
            _user = user;

            if (user != null)
            {
                logi = user.Surname + " " + user.Name + " " + user.Patronymic;
                ima.Text = logi;
                switch (user.Role)
                {
                    case 1:
                        rol = "Администратор";
                        zakaz.Visibility = Visibility.Visible;
                        PoiskPanel.Visibility = Visibility.Visible;
                        SortPanel.Visibility = Visibility.Visible;
                        FilterPanel.Visibility = Visibility.Visible;
                        Button.Visibility = Visibility.Visible;
                        break;
                    case 2:
                        rol = "Менеджер";
                        zakaz.Visibility = Visibility.Visible;
                        PoiskPanel.Visibility = Visibility.Visible;
                        SortPanel.Visibility = Visibility.Visible;
                        FilterPanel.Visibility = Visibility.Visible;
                        Button.Visibility = Visibility.Hidden;
                        break;
                    case 3:
                        rol = "Авторизированный клиент";
                        zakaz.Visibility = Visibility.Hidden;
                        PoiskPanel.Visibility = Visibility.Hidden;
                        SortPanel.Visibility = Visibility.Hidden;
                        FilterPanel.Visibility = Visibility.Hidden;
                        Button.Visibility = Visibility.Hidden;
                        break;
                    default:
                        rol = "Гость";
                        zakaz.Visibility = Visibility.Hidden;
                        PoiskPanel.Visibility = Visibility.Hidden;
                        SortPanel.Visibility = Visibility.Hidden;
                        FilterPanel.Visibility = Visibility.Hidden;
                        Button.Visibility = Visibility.Hidden;
                        break;
                }
            }
            else
            {
                rol = "Гость";
                zakaz.Visibility = Visibility.Hidden;
                PoiskPanel.Visibility = Visibility.Hidden;
                SortPanel.Visibility = Visibility.Hidden;
                FilterPanel.Visibility = Visibility.Hidden;
                Button.Visibility = Visibility.Hidden;
            }
            role.Text = rol;


            UpdateProducts();
        }

        private void UpdateProducts()
        {
            var currentProducts = Борисин_ОбувьEntities1.GetContext().Product.ToList();
            if (FiltrSkidka.SelectedIndex == 0)
            {
                currentProducts = currentProducts.Where(p => (Convert.ToDouble(p.Discount) >= 0 && Convert.ToDouble(p.Discount) <= 100)).ToList();
            }
            if (FiltrSkidka.SelectedIndex == 1)
            {
                currentProducts = currentProducts.Where(p => (Convert.ToDouble(p.Discount) >= 0 && Convert.ToDouble(p.Discount) < 10)).ToList();
            }
            if (FiltrSkidka.SelectedIndex == 2)
            {
                currentProducts = currentProducts.Where(p => (Convert.ToDouble(p.Discount) >= 10 && Convert.ToDouble(p.Discount) < 15)).ToList();
            }
            if (FiltrSkidka.SelectedIndex == 3)
            {
                currentProducts = currentProducts.Where(p => (Convert.ToDouble(p.Discount) >= 15)).ToList();
            }

            currentProducts = currentProducts.Where(p => p.Name_Product.ToLower().Contains(PoiskPoNaim.Text.ToLower())).ToList();

            if (Ubiv.IsChecked.Value)
            {
                currentProducts = currentProducts.OrderByDescending(p => p.NewCost).ToList();
            }
            if (Vozrast.IsChecked.Value)
            {
                currentProducts = currentProducts.OrderBy(p => p.NewCost).ToList();
            }

            ProductListView.ItemsSource = currentProducts.ToList();
        }

        private void FiltrSkidka_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void Ubiv_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProducts();
        }

        private void Vozrast_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProducts();
        }

        private void PoiskPoNaim_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts(); 
        }

        private void zakaz_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new Order(null));
            UpdateProducts();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // Редактирование выбранного продукта
            if (_selectedProduct != null)
            {
                Manager.MainFrame.Navigate(new AddEditPage(_selectedProduct));
                UpdateProducts();
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                UpdateProducts();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Добавление нового продукта
            Manager.MainFrame.Navigate(new AddEditPage(null));
            UpdateProducts();
        }

        private void ProductListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Получаем выбранный продукт
            _selectedProduct = ProductListView.SelectedItem as Product;
            UpdateProducts();
        }
    }
}