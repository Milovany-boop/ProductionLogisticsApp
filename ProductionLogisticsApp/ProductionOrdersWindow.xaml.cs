using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ProductionLogisticsApp.Model;

namespace ProductionLogisticsApp
{
    public partial class ProductionOrdersWindow : Window
    {
        private ProductionLogisticsDBEntities _db;

        private static readonly Dictionary<string, string> NextStatus =
            new Dictionary<string, string>
            {
                { "Planned",        "InProgress" },
                { "InProgress",     "QualityControl" },
                { "QualityControl", "ReadyToShip" },
                { "ReadyToShip",    "Shipped" },
                { "Rework",         "InProgress" },
                { "Paused",         "InProgress" }
            };

        public ProductionOrdersWindow()
        {
            InitializeComponent();
            Load();
            Closed += (s, e) => _db?.Dispose();
        }

        private void Load()
        {
            _db?.Dispose();
            _db = new ProductionLogisticsDBEntities();
            _db.Set<ProductionOrder>().Load();
            Grid.ItemsSource = _db.Set<ProductionOrder>().Local;
        }

        private void Grid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            var propType = e.PropertyType;
            if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
            {
                e.Cancel = true;
                return;
            }
            if (e.PropertyName == "ProductionOrderID") e.Column.IsReadOnly = true;
        }

        private void Grid_AddingNewItem(object sender, AddingNewItemEventArgs e)
        {
            int productId = _db.Set<Product>().Select(p => p.ProductID).FirstOrDefault();
            e.NewItem = new ProductionOrder
            {
                ProductID = productId,
                Quantity = 1,
                Priority = "Normal",
                Deadline = DateTime.Today.AddDays(7),
                Status = "Planned",
                CreatedAt = DateTime.Now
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

        private void Advance_Click(object sender, RoutedEventArgs e)
        {
            var order = Grid.SelectedItem as ProductionOrder;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице");
                return;
            }

            if (!NextStatus.TryGetValue(order.Status, out var next))
            {
                MessageBox.Show($"Из статуса «{order.Status}» следующий не предусмотрен");
                return;
            }

            try
            {
                order.Status = next;
                _db.SaveChanges();
                Grid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var order = Grid.SelectedItem as ProductionOrder;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице");
                return;
            }

            try
            {
                order.Status = "Cancelled";
                _db.SaveChanges();
                Grid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddDefect_Click(object sender, RoutedEventArgs e)
        {
            var order = Grid.SelectedItem as ProductionOrder;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице");
                return;
            }

            string desc = DefectDescBox.Text.Trim();
            if (string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Введите описание дефекта");
                return;
            }
            if (!int.TryParse(DefectQtyBox.Text, out var qty) || qty <= 0)
            {
                MessageBox.Show("Количество брака должно быть положительным числом");
                return;
            }

            try
            {
                _db.Set<QualityDefect>().Add(new QualityDefect
                {
                    ProductionOrderID = order.ProductionOrderID,
                    ProductionStageID = null,
                    DefectDescription = desc,
                    DetectedAt = DateTime.Now,
                    QuantityDefective = qty
                });

                order.Status = "Rework";
                _db.SaveChanges();
                Grid.Items.Refresh();
                MessageBox.Show("Брак зафиксирован, заказ отправлен на доработку");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => Load();
    }
}