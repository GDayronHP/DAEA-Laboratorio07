using Business;
using Data;
using Entity;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laboratorio07
{
    public partial class CustomersWindow : Window
    {
        private BCustomer _bCustomer = new BCustomer();
        private Customer selectedCustomer;

        public CustomersWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        // Cargar clientes en el DataGrid
        private void LoadCustomers()
        {
            dgCustomers.ItemsSource = null;
            dgCustomers.ItemsSource = _bCustomer.Read();
        }

        // Limpiar campos
        private void ClearFields()
        {
            txtCustomerID.Text = string.Empty;
            txtName.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtPhone.Text = string.Empty;
        }

        // Al seleccionar un cliente en el DataGrid
        private void dgCustomers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer customer)
            {
                txtCustomerID.Text = customer.CustomerID.ToString();
                txtName.Text = customer.Name;
                txtAddress.Text = customer.Address;
                txtPhone.Text = customer.Phone;
            }
        }

        // Botón Nuevo
        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        // Botón Guardar
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var customer = new Customer
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text,
                    Active = true
                };

                _bCustomer.Create(customer);

                MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Botón Actualizar
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
                {
                    MessageBox.Show("Seleccione un cliente primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var customer = new Customer
                {
                    CustomerID = int.Parse(txtCustomerID.Text),
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text,
                    Active = true
                };

                _bCustomer.Update(customer);

                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Botón Eliminar (lógica = Active = 0)
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
                {
                    MessageBox.Show("Seleccione un cliente primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var customer = new Customer
                {
                    CustomerID = int.Parse(txtCustomerID.Text)
                };

                var result = MessageBox.Show("¿Seguro que desea eliminar este cliente?",
                                             "Confirmación",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _bCustomer.Delete(customer);

                    MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCustomers();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}