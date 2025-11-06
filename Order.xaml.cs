using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace BorisinObuv
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class Order : Page
    {
        private Product _currentProduct;
        private User _currentUser;

        public Order(Product product = null, User user = null)
        {
            InitializeComponent();

            _currentProduct = product;
            _currentUser = user;

            // Установка видимости в зависимости от роли пользователя
            if (_currentUser != null)
            {
                SetVisibilityByRole(_currentUser.Role);
            }

            LoadTitle();
            UpdateOrders();
        }

        private void SetVisibilityByRole(int role)
        {
            switch (role)
            {
                case 1: // Администратор
                    AddButton.Visibility = Visibility.Visible;
                    break;
                case 2: // Менеджер
                    AddButton.Visibility = Visibility.Visible;
                    break;
                case 3: // Клиент
                    AddButton.Visibility = Visibility.Hidden;
                    break;
                default:
                    AddButton.Visibility = Visibility.Hidden;
                    break;
            }
        }

        private void LoadTitle()
        {
            if (_currentProduct != null)
            {
                Title.Text = $"Заказы товара: {_currentProduct.Name_Product}";
            }
            else if (_currentUser != null && _currentUser.Role == 3)
            {
                Title.Text = $"Мои заказы";
            }
            else
            {
                Title.Text = "Все заказы";
            }
        }

        private void UpdateOrders()
        {
            try
            {
                var context = Борисин_ОбувьEntities1.GetContext();
                IQueryable<Order> ordersQuery = context.Order;

                // Фильтрация по товару, если указан
                if (_currentProduct != null)
                {
                    var productArticles = context.Order_Product
                        .Where(op => op.Product_Article == _currentProduct.Product_Article)
                        .Select(op => op.Order_ID)
                        .ToList();

                    ordersQuery = ordersQuery.Where(o => productArticles.Contains(o.Order_ID));
                }

                // Фильтрация по пользователю, если это клиент
                if (_currentUser != null && _currentUser.Role == 3)
                {
                    ordersQuery = ordersQuery.Where(o => o.Client_ID == _currentUser.User_ID);
                }

                var orders = ordersQuery.OrderByDescending(o => o.Order_Date).ToList();
                OrdersList.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).DataContext is Order selectedOrder)
            {
                // Открываем окно вместо перехода на страницу
                var editWindow = new AddEditOrders(selectedOrder);
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                {
                    UpdateOrders(); // Обновляем список после редактирования
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить заказ?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var currentOrder = (sender as Button).DataContext as Order;
                var context = Борисин_ОбувьEntities1.GetContext();

                // Загружаем заказ с связанными данными
                var orderToDelete = context.Order
                    .Include("Order_Product")
                    .FirstOrDefault(o => o.Order_ID == currentOrder.Order_ID);

                if (orderToDelete != null)
                {
                    // Исправленная строка - удаляем через цикл
                    var orderProducts = orderToDelete.Order_Product.ToList();
                    foreach (var orderProduct in orderProducts)
                    {
                        context.Order_Product.Remove(orderProduct);
                    }

                    // Удаляем сам заказ
                    context.Order.Remove(orderToDelete);
                    context.SaveChanges();

                    MessageBox.Show("Заказ успешно удален", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    UpdateOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно вместо перехода на страницу
            var addWindow = new AddEditOrders(null);
            addWindow.Owner = Window.GetWindow(this);
            if (addWindow.ShowDialog() == true)
            {
                UpdateOrders(); // Обновляем список после добавления
            }
        }


    }
}