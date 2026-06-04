using LINQ.Models;

namespace LINQ
{
    public class ReportService
    {
        private readonly MyDbContext _context;

        public ReportService(MyDbContext context)
        {
            _context = context;
        }

        public void ShowElectronics()
        {
            var products = _context.Products
                .Where(p => p.Category.Name == "Elektronik")
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    CategoryName = p.Category.Name
                })
                .OrderByDescending(p => p.Price)
                .ToList();

            if (!products.Any())
            {
                Console.WriteLine("Inga elektronikprodukter hittades.");
                return;
            }

            foreach (var product in products)
            {
                Console.WriteLine($"Id: {product.Id}, Namn: {product.Name}, Pris: {product.Price}, Kategori: {product.CategoryName}");
            }
        }
        public void ShowSuppliersWithLowStockProducts()
        {
            var suppliers = _context.Suppliers
                .Select(s => new
                {
                    s.Name,
                    LowStockProducts = s.Products
                        .Where(p => p.StockQuantity < 10)
                        .Select(p => new
                        {
                            p.Name,
                            p.StockQuantity
                        })
                        .ToList()
                })
                .Where(s => s.LowStockProducts.Any())
                .ToList();

            if (!suppliers.Any())
            {
                Console.WriteLine("Inga leverantörer hittades med produkter under 10 i lager.");
                return;
            }

            foreach (var supplier in suppliers)
            {
                Console.WriteLine($"Leverantör: {supplier.Name}");

                foreach (var product in supplier.LowStockProducts)
                {
                    Console.WriteLine($"   Produkt: {product.Name}, Lager: {product.StockQuantity}");
                }

                Console.WriteLine();
            }
        }
        public void ShowTotalOrderValueLastMonth()
        {
            var fromDate = DateTime.Now.AddDays(-30);

            var totalOrderValue = _context.Orders
                .Where(o => o.OrderDate >= fromDate)
                .Sum(o => (double?)o.TotalAmount) ?? 0;

            Console.WriteLine($"Totalt ordervärde för de senaste 30 dagarna: {totalOrderValue} kr");
        }
        public void ShowTop3MostSoldProducts()
        {
            var topProducts = _context.OrderDetails
                .GroupBy(od => od.Product.Name)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(od => od.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(3)
                .ToList();

            if (!topProducts.Any())
            {
                Console.WriteLine("Inga orderrader hittades.");
                return;
            }

            Console.WriteLine("Topp 3 mest sålda produkter:");
            foreach (var item in topProducts)
            {
                Console.WriteLine($"Produkt: {item.ProductName}, Totalt sålt: {item.TotalQuantity}");
            }
        }
        public void ShowCategoryProductCounts()
        {
            var categoryCounts = _context.Categories
                .Select(c => new
                {
                    CategoryName = c.Name,
                    ProductCount = c.Products.Count()
                })
                .ToList();

            if (!categoryCounts.Any())
            {
                Console.WriteLine("Inga kategorier hittades.");
                return;
            }

            Console.WriteLine("Kategorier och produktantal:");
            foreach (var item in categoryCounts)
            {
                Console.WriteLine($"Kategori: {item.CategoryName}, Produkter: {item.ProductCount}");
            }
        }
        public void ShowHighValueOrders()
        {
            var orders = _context.Orders
                .Where(o => o.TotalAmount > 1000)
                .Select(o => new
                {
                    o.Id,
                    o.OrderDate,
                    CustomerName = o.Customer.Name,
                    o.TotalAmount,
                    o.Status,
                    Details = o.OrderDetails.Select(od => new
                    {
                        ProductName = od.Product.Name,
                        od.Quantity,
                        od.UnitPrice
                    }).ToList()
                })
                .ToList();

            if (!orders.Any())
            {
                Console.WriteLine("Inga beställningar över 1000 kr hittades.");
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"Order ID: {order.Id}, Datum: {order.OrderDate:yyyy-MM-dd}, Kund: {order.CustomerName}, Totalt: {order.TotalAmount} kr, Status: {order.Status}");

                foreach (var detail in order.Details)
                {
                    Console.WriteLine($"   Produkt: {detail.ProductName}, Mängd: {detail.Quantity}, A-pris: {detail.UnitPrice} kr");
                }

                Console.WriteLine();
            }
        }
    }
}