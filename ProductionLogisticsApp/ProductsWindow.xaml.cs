using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ProductionLogisticsApp.Model;

namespace ProductionLogisticsApp
{
    public partial class ProductsWindow : Window
    {
        private ProductionLogisticsDBEntities _db;

        public ProductsWindow()
        {
            InitializeComponent();
            Load();
            Closed += (s, e) => _db?.Dispose();
        }

        private void Load()
        {
            _db?.Dispose();
            _db = new ProductionLogisticsDBEntities();
            _db.Set<Product>().Load();
            Grid.ItemsSource = _db.Set<Product>().Local;
        }

        private void Grid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            var propType = e.PropertyType;
            if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
            {
                e.Cancel = true;
                return;
            }
            if (e.PropertyName == "ProductID") e.Column.IsReadOnly = true;
        }

        private void Grid_AddingNewItem(object sender, AddingNewItemEventArgs e)
        {
            e.NewItem = new Product
            {
                UnitOfMeasure = "шт",
                Status = "Active"
            };
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Grid.CommitEdit(DataGridEditingUnit.Cell, true);
                Grid.CommitEdit(DataGridEditingUnit.Row, true);
                _db.SaveChanges();
                MessageBox.Show("Сохранено");
            }
            catch (DbEntityValidationException ex)
            {
                var msg = string.Join("\n", ex.EntityValidationErrors
                    .SelectMany(v => v.ValidationErrors.Select(er => er.PropertyName + ": " + er.ErrorMessage)));
                MessageBox.Show("Ошибка валидации:\n" + msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => Load();
    }
}