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

namespace UP01_523_Zasetsky_Delivery.Pages
{
    public partial class AddPaymentPage : Page
    {
        private order _currentOrder = new order();

        public AddPaymentPage(order selectedOrder)
        {
            InitializeComponent();

            CBClient.ItemsSource = Core.context.clients.ToList();
            CBClient.DisplayMemberPath = "company_name"; 

            CBMenu.ItemsSource = Core.context.menus.ToList();
            CBMenu.DisplayMemberPath = "name";

            if (selectedOrder != null)
            {
                _currentOrder = selectedOrder;
            }
            else
            {
                _currentOrder.order_date = DateTime.Now;
                _currentOrder.status = "Новый";
                _currentOrder.total = 0;
            }

            DataContext = _currentOrder;
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (CBClient.SelectedValue == null) errors.AppendLine("Выберите клиента!");
            if (CBMenu.SelectedValue == null) errors.AppendLine("Выберите меню!");
            if (string.IsNullOrWhiteSpace(_currentOrder.address)) errors.AppendLine("Укажите адрес доставки!");
            if (string.IsNullOrWhiteSpace(_currentOrder.status)) errors.AppendLine("Укажите статус!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentOrder.id == 0)
            {
                Core.context.orders.Add(_currentOrder);
            }

            try
            {
                Core.context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
