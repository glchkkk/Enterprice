using EnterpriceManagement.Model;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EnterpriceManagement.Screens
{
    /// <summary>
    /// Логика взаимодействия для StockPage.xaml
    /// </summary>
    public partial class StockPage : Page
    {
        private EnterpriceManagementEntities _context;

        public StockPage()
        {
            InitializeComponent();
            _context = new EnterpriceManagementEntities();
            LoadStockData();
        }

        private void LoadStockData()
        {
            var materials = _context.Material.ToList();
            var purchases = _context.Purchase.ToList();
            var orders = _context.ProductionOrder.ToList();
            var bom = _context.BillOfMaterials.ToList();

            var stockList = new List<StockItem>();

            foreach (var m in materials)
            {
                var income = purchases
                    .Where(p => p.MaterialId == m.Id)
                    .Sum(p => p.Cost);


                var used = (
                    from order in orders
                    join spec in bom on order.ProductId equals spec.ProductId
                    where spec.MaterialId == m.Id
                    select order.Cost * spec.CostToUnit
                ).Sum();

                stockList.Add(new StockItem
                {
                    MaterialName = m.Name,
                    Unit = m.UnitOfMeasurement,
                    Income = income,
                    Used = used,
                    MinBalance = m.MinBalance
                });
            }

            dgStock.ItemsSource = stockList;
        }

        private void OnBackToPurchases(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this) as MainWindow;
            parentWindow?.MainFrame.Navigate(new PurchasesPage());
        }
    }
}
