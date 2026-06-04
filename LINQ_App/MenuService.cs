namespace LINQ
{
    public class MenuService
    {
        private readonly ReportService _reportService;

        public MenuService(ReportService reportService)
        {
            _reportService = reportService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Visa elektronik");
                Console.WriteLine("2. Visa leverantörer med lågt lager");
                Console.WriteLine("3. Visa total ordervärde för den senaste månaden");
                Console.WriteLine("4. Visa topp 3 bästsäljande produkter");
                Console.WriteLine("5. Visa kategorier och produktantal");
                Console.WriteLine("6. Visa beställningar över 1000 kr");
                Console.WriteLine("0. Avsluta");
                Console.Write("Välj ett alternativ: ");

                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        _reportService.ShowElectronics();
                        Pause();
                        break;
                    case "2":
                        _reportService.ShowSuppliersWithLowStockProducts();
                        Pause();
                        break;
                    case "3":
                        _reportService.ShowTotalOrderValueLastMonth();
                        Pause();
                        break;
                    case "4":
                        _reportService.ShowTop3MostSoldProducts();
                        Pause();
                        break;
                    case "5":
                        _reportService.ShowCategoryProductCounts();
                        Pause();
                        break;
                    case "6":
                        _reportService.ShowHighValueOrders();
                        Pause();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ogiltigt val.");
                        Pause();
                        break;
                }
            }
        }

        private void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }
    }
}