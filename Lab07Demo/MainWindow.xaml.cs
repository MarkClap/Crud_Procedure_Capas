using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Business;
using Entity;

namespace Lab07Demo
{
    public partial class MainWindow : Window
    {
        private Product selectedProduct = null;
        private readonly BProduct business = new BProduct();

        public MainWindow()
        {
            InitializeComponent();
            // Cargar la lista al iniciar
            Read_Click(null, null);
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ItemsDataGrid.ItemsSource = null;
                ItemsDataGrid.ItemsSource = business.Read();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer productos: {ex.Message}");
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name es requerido.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            var product = new Product
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Stock = stock
            };

            try
            {
                business.Create(product);
                MessageBox.Show("Producto creado.");
                ClearForm();
                Read_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creando producto: {ex.Message}");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!(ItemsDataGrid.SelectedItem is Product product))
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
                return;
            }

            var result = MessageBox.Show(
                $"¿Seguro que deseas eliminar el producto {product.Name}?",
                "Confirmación", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    business.Delete(product.ProductID);
                    MessageBox.Show("Producto eliminado (lógico).");
                    ClearForm();
                    Read_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error eliminando producto: {ex.Message}");
                }
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Seleccione un producto primero.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name es requerido.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            selectedProduct.Name = txtName.Text.Trim();
            selectedProduct.Price = price;
            selectedProduct.Stock = stock;

            try
            {
                business.Update(selectedProduct);
                MessageBox.Show("Producto actualizado.");
                ClearForm();
                Read_Click(null, null);
                selectedProduct = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error actualizando producto: {ex.Message}");
            }
        }

        private void ItemsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Product product)
            {
                selectedProduct = product;
                txtName.Text = product.Name;
                txtPrice.Text = product.Price.ToString(CultureInfo.InvariantCulture);
                txtStock.Text = product.Stock.ToString();
            }
            else
            {
                selectedProduct = null;
                ClearForm();
            }
        }

        private void OpenCustomers_Click(object sender, RoutedEventArgs e)
        {
            // Asegúrate de tener CustomersWindow en el proyecto y su namespace = Lab07Demo
            var win = new CustomersWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
        }
    }
}
