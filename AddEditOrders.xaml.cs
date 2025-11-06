using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BorisinObuv
{
    public partial class AddEditOrders : Window
    {
        private Order _currentOrder;
        private ObservableCollection<Product> _availableProducts;
        private ObservableCollection<OrderProductWrapper> _selectedProducts;

        public AddEditOrders(Order order = null)
        {
            InitializeComponent();

            if (order != null)
            {
                // Редактирование существующего заказа
                _currentOrder = order;
            }
            else
            {
                // Создание нового заказа с правильным ID
                _currentOrder = CreateNewOrderWithId();
            }

            _selectedProducts = new ObservableCollection<OrderProductWrapper>();
            LoadData();
            DataContext = _currentOrder;
        }

        private Order CreateNewOrderWithId()
        {
            var context = Борисин_ОбувьEntities1.GetContext();

            // Получаем максимальный ID и генерируем следующий
            int nextId = 1;
            if (context.Order.Any())
            {
                nextId = context.Order.Max(o => o.Order_ID) + 1;
            }

            // Создаем новый заказ с правильным ID
            var newOrder = new Order
            {
                Order_ID = nextId, // Устанавливаем ID вручную
                Order_Date = DateTime.Now,
                Deliviry_Date = DateTime.Now.AddDays(7),
                Status = "Новый"
            };

            // Генерируем код заказа
            GenerateOrderCode(newOrder);

            return newOrder;
        }

        // Вспомогательный класс для отображения продуктов в заказе
        public class OrderProductWrapper
        {
            public Product Product { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPrice => Product != null ? Product.NewCost * Quantity : 0;
        }

        private void LoadData()
        {
            try
            {
                var context = Борисин_ОбувьEntities1.GetContext();

                // Загрузка пунктов выдачи
                PickUpPointsBox.ItemsSource = context.Pick_Up_Point.ToList();

                // Загрузка пользователей (клиентов)
                ClientBox.ItemsSource = context.User.ToList();

                // Загрузка доступных продуктов
                _availableProducts = new ObservableCollection<Product>(context.Product.ToList());
                AvailableProductsList.ItemsSource = _availableProducts;

                // Если редактируем существующий заказ
                if (_currentOrder.Order_ID != 0 && IsExistingOrder(_currentOrder.Order_ID))
                {
                    // Загружаем товары существующего заказа
                    var existingOrderProducts = context.Order_Product
                        .Where(op => op.Order_ID == _currentOrder.Order_ID)
                        .ToList();

                    foreach (var orderProduct in existingOrderProducts)
                    {
                        var product = context.Product.FirstOrDefault(p => p.Product_Article == orderProduct.Product_Article);
                        if (product != null)
                        {
                            _selectedProducts.Add(new OrderProductWrapper
                            {
                                Product = product,
                                Quantity = orderProduct.Product_Count
                            });

                            // Удаляем из доступных
                            var availableProduct = _availableProducts.FirstOrDefault(p => p.Product_Article == product.Product_Article);
                            if (availableProduct != null)
                                _availableProducts.Remove(availableProduct);
                        }
                    }

                    // Устанавливаем выбранные значения для существующего заказа
                    PickUpPointsBox.SelectedValue = _currentOrder.Pick_Up_Point;
                    ClientBox.SelectedValue = _currentOrder.Client_ID;

                    // Устанавливаем статус для существующего заказа
                    SetStatusSelection();
                }
                else
                {
                    // Для нового заказа устанавливаем статус "Новый" по умолчанию
                    StatusBox.SelectedIndex = 0;
                }

                SelectedProductsList.ItemsSource = _selectedProducts;
                UpdateTotalPrice();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private bool IsExistingOrder(int orderId)
        {
            var context = Борисин_ОбувьEntities1.GetContext();
            return context.Order.Any(o => o.Order_ID == orderId);
        }

        private void GenerateOrderCode(Order order)
        {
            var context = Борисин_ОбувьEntities1.GetContext();

            // Генерация кода заказа на основе максимального кода + 1
            if (context.Order.Any())
            {
                var maxCode = context.Order.Max(o => o.Code);
                order.Code = maxCode + 1;
            }
            else
            {
                order.Code = 1000; // Начальный код
            }
        }

        private void SetStatusSelection()
        {
            if (string.IsNullOrEmpty(_currentOrder.Status))
                return;

            // Находим соответствующий ComboBoxItem по содержанию
            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content.ToString() == _currentOrder.Status)
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableProductsList.SelectedItem is Product selectedProduct)
            {
                if (!_selectedProducts.Any(op => op.Product.Product_Article == selectedProduct.Product_Article))
                {
                    var productOrder = new OrderProductWrapper
                    {
                        Product = selectedProduct,
                        Quantity = 1
                    };

                    _selectedProducts.Add(productOrder);
                    _availableProducts.Remove(selectedProduct);
                    UpdateTotalPrice();
                }
                else
                {
                    MessageBox.Show("Этот продукт уже добавлен в заказ");
                }
            }
            else
            {
                MessageBox.Show("Выберите продукт для добавления");
            }
        }

        private void RemoveProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProductsList.SelectedItem is OrderProductWrapper selectedProductOrder)
            {
                var product = selectedProductOrder.Product;
                _selectedProducts.Remove(selectedProductOrder);
                _availableProducts.Add(product);
                UpdateTotalPrice();
            }
            else
            {
                MessageBox.Show("Выберите продукт для удаления");
            }
        }

        private void UpdateTotalPrice()
        {
            decimal total = _selectedProducts.Sum(op => op.TotalPrice);
            TotalPriceTextBlock.Text = $"Общая стоимость: {total:C}";
        }

        private void AvailableProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AddProductButton.IsEnabled = AvailableProductsList.SelectedItem != null;
        }

        private void SelectedProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RemoveProductButton.IsEnabled = SelectedProductsList.SelectedItem != null;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация данных
            if (PickUpPointsBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи");
                return;
            }
            if (ClientBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента");
                return;
            }
            if (StatusBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа");
                return;
            }
            if (_selectedProducts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в заказ");
                return;
            }

            try
            {
                var context = Борисин_ОбувьEntities1.GetContext();

                // Обновляем статус из выбранного элемента
                if (StatusBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    _currentOrder.Status = selectedItem.Content.ToString();
                }

                // Устанавливаем значения из ComboBox
                _currentOrder.Pick_Up_Point = ((Pick_Up_Point)PickUpPointsBox.SelectedItem).PickUpPointID;
                _currentOrder.Client_ID = ((User)ClientBox.SelectedItem).User_ID;

                bool isNewOrder = !IsExistingOrder(_currentOrder.Order_ID);

                if (isNewOrder)
                {
                    // НОВЫЙ ЗАКАЗ - добавляем в базу
                    context.Order.Add(_currentOrder);

                    // Добавляем товары в заказ
                    foreach (var selectedProduct in _selectedProducts)
                    {
                        var newOrderProduct = new Order_Product
                        {
                            Order_ID = _currentOrder.Order_ID,
                            Product_Article = selectedProduct.Product.Product_Article,
                            Product_Count = selectedProduct.Quantity
                        };
                        context.Order_Product.Add(newOrderProduct);
                    }

                    context.SaveChanges();
                    MessageBox.Show($"Новый заказ успешно создан! ID заказа: {_currentOrder.Order_ID}, Код: {_currentOrder.Code}");
                }
                else
                {
                    // СУЩЕСТВУЮЩИЙ ЗАКАЗ
                    var existingOrder = context.Order.Find(_currentOrder.Order_ID);
                    if (existingOrder != null)
                    {
                        // Обновляем поля заказа
                        existingOrder.Order_Date = _currentOrder.Order_Date;
                        existingOrder.Deliviry_Date = _currentOrder.Deliviry_Date;
                        existingOrder.Pick_Up_Point = _currentOrder.Pick_Up_Point;
                        existingOrder.Client_ID = _currentOrder.Client_ID;
                        existingOrder.Status = _currentOrder.Status;

                        // Получаем текущие товары в заказе
                        var existingOrderProducts = context.Order_Product
                            .Where(op => op.Order_ID == _currentOrder.Order_ID)
                            .ToList();

                        // Удаляем старые записи
                        foreach (var existingOp in existingOrderProducts)
                        {
                            if (!_selectedProducts.Any(sp => sp.Product.Product_Article == existingOp.Product_Article))
                            {
                                context.Order_Product.Remove(existingOp);
                            }
                        }

                        // Добавляем/обновляем новые записи
                        foreach (var selectedProduct in _selectedProducts)
                        {
                            var existingOp = existingOrderProducts
                                .FirstOrDefault(op => op.Product_Article == selectedProduct.Product.Product_Article);

                            if (existingOp != null)
                            {
                                existingOp.Product_Count = selectedProduct.Quantity;
                            }
                            else
                            {
                                var newOrderProduct = new Order_Product
                                {
                                    Order_ID = _currentOrder.Order_ID,
                                    Product_Article = selectedProduct.Product.Product_Article,
                                    Product_Count = selectedProduct.Quantity
                                };
                                context.Order_Product.Add(newOrderProduct);
                            }
                        }

                        context.SaveChanges();
                        MessageBox.Show($"Заказ успешно обновлен! ID заказа: {_currentOrder.Order_ID}, Код: {_currentOrder.Code}");
                    }
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при сохранении заказа: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nВнутренняя ошибка: {ex.InnerException.Message}";
                }
                MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.DataContext is OrderProductWrapper productWrapper)
            {
                if (int.TryParse(textBox.Text, out int quantity) && quantity > 0)
                {
                    productWrapper.Quantity = quantity;
                    UpdateTotalPrice();
                }
                else if (string.IsNullOrEmpty(textBox.Text))
                {
                    productWrapper.Quantity = 0;
                    UpdateTotalPrice();
                }
            }
        }
    }
}