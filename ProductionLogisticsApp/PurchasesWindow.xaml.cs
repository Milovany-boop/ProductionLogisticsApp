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
    public partial class PurchasesWindow : Window
    {
        private ProductionLogisticsDBEntities _db;

        public PurchasesWindow()
        {
            InitializeComponent();
            Load();
            Closed += (s, e) => _db?.Dispose();
        }

        private void Load()
        {
            _db?.Dispose();
            _db = new ProductionLogisticsDBEntities();
            _db.Set<PurchaseOrder>().Load();
            _db.Set<Warehouse>().Load();
            _db.Set<Material>().Load();
            _db.Set<StockBalance>().Load();

            Grid.ItemsSource = _db.Set<PurchaseOrder>().Local;
            WarehouseBox.ItemsSource = _db.Set<Warehouse>().Local;
            MaterialBox.ItemsSource = _db.Set<Material>().Local;
        }

        private void Grid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            var propType = e.PropertyType;
            if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(ICollection<>))
            {
                e.Cancel = true;
                return;
            }
            if (e.PropertyName == "PurchaseOrderID") e.Column.IsReadOnly = true;
        }

        private void Grid_AddingNewItem(object sender, AddingNewItemEventArgs e)
        {
            int supplierId = _db.Set<Supplier>().Select(s => s.SupplierID).FirstOrDefault();
            e.NewItem = new PurchaseOrder
            {
                OrderDate = DateTime.Today,
                Status = "Created",
                SupplierID = supplierId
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

        private void Receive_Click(object sender, RoutedEventArgs e)
        {
            var order = Grid.SelectedItem as PurchaseOrder;
            var wh = WarehouseBox.SelectedItem as Warehouse;
            var mat = MaterialBox.SelectedItem as Material;

            if (order == null || wh == null || mat == null)
            {
                MessageBox.Show("Выберите заказ в таблице, склад и материал");
                return;
            }
            if (!decimal.TryParse(ReceivedBox.Text, out var received) ||
                !decimal.TryParse(DefectBox.Text, out var defect))
            {
                MessageBox.Show("Некорректные числа");
                return;
            }

            try
            {
                decimal good = received - defect;
                if (good < 0) good = 0;

                _db.Set<PurchaseReceipt>().Add(new PurchaseReceipt
                {
                    PurchaseOrderID = order.PurchaseOrderID,
                    ReceiptDate = DateTime.Today,
                    ReceivedQuantity = received,
                    DefectQuantity = defect,
                    WarehouseID = wh.WarehouseID,
                    MaterialID = mat.MaterialID
                });

                order.Status = "PartiallyReceived";

                var balance = _db.Set<StockBalance>().FirstOrDefault(b =>
                    b.WarehouseID == wh.WarehouseID && b.MaterialID == mat.MaterialID);

                if (balance != null)
                {
                    balance.Quantity += good;
                }
                else
                {
                    _db.Set<StockBalance>().Add(new StockBalance
                    {
                        WarehouseID = wh.WarehouseID,
                        MaterialID = mat.MaterialID,
                        Quantity = good,
                        ReservedQuantity = 0
                    });
                }

                _db.SaveChanges();
                Grid.Items.Refresh();
                MessageBox.Show("Приёмка оформлена, остатки обновлены");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка приёмки: " + ex.Message);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => Load();
    }
}