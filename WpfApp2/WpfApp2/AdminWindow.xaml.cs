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
using WpfApp2.Class;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadItems();
            LoadProviders();
        }

        void LoadItems()
        {
            var items = DB.db.Товары.ToList();
            dgItems.ItemsSource = items;
        }

        void LoadProviders()
        {
            var providers = DB.db.Товары
                .Where(p => !string.IsNullOrEmpty(p.Поставщик))
                .Select(p => p.Поставщик)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            cmbProviders.ItemsSource = providers;
        }

        private List<Товары> AscSorting()
        {
            var items = DB.db.Товары
                .OrderBy(s => s.Количество)
                .ToList();
            return items;
        }

        private List<Товары> DescSorting()
        {
            var items = DB.db.Товары
                .OrderByDescending(s => s.Количество)
                .ToList();
            return items;
        }

        private void radSortingAsc_Checked(object sender, RoutedEventArgs e)
        {
            dgItems.ItemsSource = AscSorting();
            dgItems.Items.Refresh();
        }

        private void radSortingDesc_Checked(object sender, RoutedEventArgs e)
        {
            dgItems.ItemsSource = DescSorting();
            dgItems.Items.Refresh();
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button.DataContext as Товары;
            AddEditWindow addEdit = new AddEditWindow(item);
            addEdit.ShowDialog();
        }

        void FilterSupplies()
        {
            string selectedProvider = cmbProviders.SelectedItem?.ToString();

            var query = DB.db.Товары.AsEnumerable();

            if (!string.IsNullOrEmpty(selectedProvider))
            {
                query = query.Where(s => s.Поставщик == selectedProvider);
            }

            dgItems.ItemsSource = query;
            dgItems.Items.Refresh();
        }

        private void cmbProviders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterSupplies();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int msgResult = (int)MessageBox.Show("Вы действительно хотите удалить этот товар?",
                "Подтверждение действия", MessageBoxButton.OKCancel, MessageBoxImage.Question);

            if (msgResult == 1)
            {
                var item = dgItems.SelectedItem as Товары;

                try
                {
                    if(item == null)
                    {
                        MessageBox.Show("Значение было null");
                    }
                    DB.db.Товары.Remove(item);
                    DB.db.SaveChanges();
                    LoadItems();
                    MessageBox.Show("Товар успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch(Exception ex) 
                { 
                    MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void dgItems_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = dgItems.SelectedItem as Товары;

            AddEditWindow addEdit = new AddEditWindow(item);
            addEdit.ShowDialog();
        }
    }
}
