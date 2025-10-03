using Business;
using Entity;
using Entity.Entity;
using System.Windows;
using System.Windows.Controls;

namespace Lab07Demo
{
    public partial class CustomersWindow : Window
    {
        private Customer selectedCustomer = null;

        public CustomersWindow()
        {
            InitializeComponent();
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            var business = new BCustomer();
            ItemsDataGrid.ItemsSource = business.Read();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            var customer = new Customer
            {
                Name = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            var business = new BCustomer();
            business.Create(customer);
            MessageBox.Show("Cliente creado.");
            Read_Click(null, null);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Customer customer)
            {
                var business = new BCustomer();
                business.Delete(customer.CustomerID);
                MessageBox.Show("Cliente eliminado.");
                Read_Click(null, null);
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Seleccione un cliente antes de actualizar.");
                return;
            }

            selectedCustomer.Name = txtName.Text.Trim();
            selectedCustomer.Address = txtAddress.Text.Trim();
            selectedCustomer.Phone = txtPhone.Text.Trim();

            var business = new BCustomer();
            business.Update(selectedCustomer);
            MessageBox.Show("Cliente actualizado.");
            Read_Click(null, null);
        }

        private void ItemsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Customer customer)
            {
                selectedCustomer = customer;
                txtName.Text = customer.Name;
                txtAddress.Text = customer.Address;
                txtPhone.Text = customer.Phone;
            }
        }
    }
}
