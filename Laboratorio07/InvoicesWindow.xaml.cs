using Business;
using Data;
using Entity;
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
using System.Windows.Shapes;

namespace Laboratorio07
{
    /// <summary>
    /// Lógica de interacción para InvoicesWindow.xaml
    /// </summary>
    public partial class InvoicesWindow : Window
    {
        private readonly BInvoice _bInvoice = new BInvoice();
        private readonly BCustomer _bCustomer = new BCustomer();

        public InvoicesWindow()
        {
            InitializeComponent();
            LoadInvoices();
            LoadCustomers();
        }

        private void LoadInvoices()
        {
            dgInvoices.ItemsSource = null;
            dgInvoices.ItemsSource = _bInvoice.Read();
        }

        private void LoadCustomers()
        {
            cbCustomers.ItemsSource = _bCustomer.Read();
        }

        private void ClearFields()
        {
            txtInvoiceID.Text = string.Empty;
            cbCustomers.SelectedIndex = -1;
            dpDate.SelectedDate = null;
            txtTotal.Text = string.Empty;
        }

        private void dgInvoices_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgInvoices.SelectedItem is Invoice invoice)
            {
                txtInvoiceID.Text = invoice.InvoiceID.ToString();
                cbCustomers.SelectedValue = invoice.CustomerID;
                dpDate.SelectedDate = invoice.Date;
                txtTotal.Text = invoice.Total.ToString("F2");
            }
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var invoice = new Invoice
                {
                    CustomerID = (int?)cbCustomers.SelectedValue,
                    Date = dpDate.SelectedDate ?? DateTime.Now,
                    Total = decimal.Parse(txtTotal.Text),
                    Active = true
                };

                _bInvoice.Create(invoice);
                MessageBox.Show("Factura agregada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadInvoices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
                {
                    MessageBox.Show("Seleccione una factura primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var invoice = new Invoice
                {
                    InvoiceID = int.Parse(txtInvoiceID.Text),
                    CustomerID = (int?)cbCustomers.SelectedValue,
                    Date = dpDate.SelectedDate ?? DateTime.Now,
                    Total = decimal.Parse(txtTotal.Text),
                    Active = true
                };

                _bInvoice.Update(invoice);
                MessageBox.Show("Factura actualizada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadInvoices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
                {
                    MessageBox.Show("Seleccione una factura primero.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var invoice = new Invoice
                {
                    InvoiceID = int.Parse(txtInvoiceID.Text)
                };

                var result = MessageBox.Show("¿Seguro que desea eliminar esta factura?",
                                             "Confirmación",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _bInvoice.Delete(invoice);
                    MessageBox.Show("Factura eliminada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadInvoices();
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
