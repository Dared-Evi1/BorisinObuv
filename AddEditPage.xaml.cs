using Microsoft.Win32;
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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Product _currentProduct = new Product();

        public AddEditPage(Product SelectedProduct)
        {
            InitializeComponent();

            if (SelectedProduct != null)
            {
                _currentProduct = SelectedProduct;
            }
            else
            {
                // Для нового товара устанавливаем значения по умолчанию
                _currentProduct.Unit = "шт.";
                _currentProduct.Discount = 0;
                _currentProduct.Quantity = 0;
            }

            DataContext = _currentProduct;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Проверка обязательных полей (остается без изменений)
            if (string.IsNullOrWhiteSpace(_currentProduct.Product_Article))
                errors.AppendLine("Укажите артикул товара");

            if (string.IsNullOrWhiteSpace(_currentProduct.Name_Product))
                errors.AppendLine("Укажите название товара");

            if (string.IsNullOrWhiteSpace(_currentProduct.Unit))
                errors.AppendLine("Укажите единицу измерения");

            if (_currentProduct.Cost <= 0)
                errors.AppendLine("Укажите корректную цену товара");

            if (string.IsNullOrWhiteSpace(_currentProduct.Importer))
                errors.AppendLine("Укажите поставщика");

            if (string.IsNullOrWhiteSpace(_currentProduct.Manufacturer))
                errors.AppendLine("Укажите производителя");

            if (string.IsNullOrWhiteSpace(_currentProduct.Category))
                errors.AppendLine("Укажите категорию товара");

            if (_currentProduct.Discount < 0 || _currentProduct.Discount > 100)
                errors.AppendLine("Скидка должна быть в диапазоне от 0 до 100%");

            if (_currentProduct.Quantity < 0)
                errors.AppendLine("Количество не может быть отрицательным");

            if (string.IsNullOrWhiteSpace(_currentProduct.Description))
                errors.AppendLine("Укажите описание товара");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var context = Борисин_ОбувьEntities1.GetContext();

                // Проверяем, новый это товар или существующий
                var existingProduct = context.Product.Find(_currentProduct.Product_Article);

                if (existingProduct != null)
                {
                    // Обновляем существующий товар
                    context.Entry(existingProduct).CurrentValues.SetValues(_currentProduct);
                }
                else
                {
                    // Новый товар - добавляем
                    context.Product.Add(_currentProduct);
                }

                context.SaveChanges();

                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();

            // Настройка диалога выбора файла
            myOpenFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp|All files (*.*)|*.*";
            myOpenFileDialog.FilterIndex = 1;
            myOpenFileDialog.RestoreDirectory = true;

            if (myOpenFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Сохраняем только имя файла, так как путь будет Res/ + имя файла
                    string fileName = System.IO.Path.GetFileName(myOpenFileDialog.FileName);
                    _currentProduct.Photo = fileName;

                    // Обновляем изображение в интерфейсе
                    ImageCurrent.Source = new BitmapImage(new Uri(myOpenFileDialog.FileName));

                    // Принудительно обновляем привязку
                    var binding = ImageCurrent.GetBindingExpression(Image.SourceProperty);
                    binding?.UpdateTarget();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Обработчик нажатия кнопки "Удалить" (если нужно добавить в разметку)
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProduct.Product_Article != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Проверяем, есть ли связанные заказы
                        if (_currentProduct.Order_Product != null && _currentProduct.Order_Product.Any())
                        {
                            MessageBox.Show("Невозможно удалить товар, так как с ним связаны заказы.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        Борисин_ОбувьEntities1.GetContext().Product.Remove(_currentProduct);
                        Борисин_ОбувьEntities1.GetContext().SaveChanges();

                        MessageBox.Show("Товар успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService.GoBack();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Обработчик нажатия кнопки "Отмена" (если нужно добавить в разметку)
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Все несохраненные изменения будут потеряны. Продолжить?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.GoBack();
            }
        }
    }
}