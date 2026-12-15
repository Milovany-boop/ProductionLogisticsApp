using System.Windows;

namespace ProductionLogisticsApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UserInfoText.Text = $"{Session.FullName} ({Session.Role})";

            if (Session.HasRole("Storekeeper"))
                OrdersMenu.Visibility = Visibility.Collapsed;

            if (Session.HasRole("Planner"))
            {
                PurchasesMenu.Visibility = Visibility.Collapsed;
                SuppliersMenu.Visibility = Visibility.Collapsed;
            }
        }

        private void ProductsMenu_Click(object s, RoutedEventArgs e)
            => new ProductsWindow().ShowDialog();

        private void MaterialsMenu_Click(object s, RoutedEventArgs e)
            => new MaterialsWindow().ShowDialog();

        private void SuppliersMenu_Click(object s, RoutedEventArgs e)
            => new SuppliersWindow().ShowDialog();

        private void EmployeesMenu_Click(object s, RoutedEventArgs e)
            => new EmployeesWindow().ShowDialog();

        private void EquipmentMenu_Click(object s, RoutedEventArgs e)
            => new EquipmentWindow().ShowDialog();

        private void PurchasesMenu_Click(object s, RoutedEventArgs e)
            => new PurchasesWindow().ShowDialog();

        private void OrdersMenu_Click(object s, RoutedEventArgs e)
            => new ProductionOrdersWindow().ShowDialog();

        private void Exit_Click(object s, RoutedEventArgs e) => Close();
    }
}