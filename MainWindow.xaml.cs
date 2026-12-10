
using System.Linq;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private aEntitie db = new aEntitie();

        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            ProductsList.ItemsSource = db.pisya
                .ToList()
                .Select(p => new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Description,
                    p.Image,
                    p.Price,

                    Discount = 10,

                    FinalPrice = p.Price * 0.9m
                })
                .ToList();
        }
    }
}