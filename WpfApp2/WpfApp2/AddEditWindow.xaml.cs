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
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        private Товары item;
        bool isAdd = false;
        public AddEditWindow(Товары item)
        {
            InitializeComponent();
            this.item = item;

            if(item == null )
            {
                item = new Товары();
                isAdd = true;
                this.item = item;
            }
            else
            {
                txtArt.Text = item.Артикул.ToString();
                txtName.Text = item.Наименование.ToString();
                txtMeasure.Text = item.Единица_измерения.ToString();
                txtPrice.Text = item.Цена.ToString();
                cmbSupplies.SelectedValue = item.Поставщик;
                cmbCategory.SelectedValue = item.Категория;
                cmbProducers.SelectedValue = item.Производитель;
                txtDiscount.Text = item.Действующая_скидка.ToString();
                txtAmount.Text = item.Количество.ToString();
                txtDescription.Text = item.Описание.ToString();
            }

                LoadCategory();
            LoadSupplies();
            LoadProducers();

        }

        void LoadSupplies()
        {
            var supplies = DB.db.Товары
                .Where(p => !string.IsNullOrEmpty(p.Поставщик))
                .Select(p => p.Поставщик)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            cmbSupplies.ItemsSource = supplies;
        }

        void LoadCategory()
        {
            var categories = DB.db.Товары
                .Where(p => !string.IsNullOrEmpty(p.Категория))
                .Select(p => p.Категория)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            cmbCategory.ItemsSource = categories;
        }

        void LoadProducers()
        {
            var producers = DB.db.Товары
                .Where(p => !string.IsNullOrEmpty(p.Производитель))
                .Select(p => p.Производитель)
                .Distinct()
                .OrderBy(s => s)
                .ToList();
            cmbProducers.ItemsSource = producers;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            decimal price = 0;
            if (!string.IsNullOrEmpty(txtPrice.Text))
            {
                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Введите числовое значение в поле Цена!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (price < 0)
                {
                    MessageBox.Show("Цена не может быть отрицательной!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            int amount = 0;
            if(!string.IsNullOrEmpty(txtAmount.Text))
            {
                if(!int.TryParse(txtAmount.Text, out amount))
                {
                    MessageBox.Show("Введите числовое значение в поле Количество!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (amount < 0)
                {
                    MessageBox.Show("Количество не может быть отрицательной!", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            this.item.Артикул = txtArt.Text;
            this.item.Наименование = txtName.Text;
            this.item.Единица_измерения = txtMeasure.Text;
            this.item.Цена = price;
            this.item.Поставщик = cmbSupplies.SelectedValue?.ToString();
            this.item.Категория = cmbCategory.SelectedValue?.ToString();
            this.item.Производитель = cmbProducers.SelectedValue?.ToString();
            this.item.Количество = amount;
            this.item.Описание = txtDescription.Text;

            if (isAdd)
            {
                DB.db.Товары.Add(this.item);
            }
            DB.db.SaveChanges();

            MessageBox.Show("Товар успешно добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}
