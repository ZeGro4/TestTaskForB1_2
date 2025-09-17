using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestTask2.Models;
using Spire.Xls;

namespace TestTask2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private List<string> _items = new List<string>();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.ListFiles = _items;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public  IActionResult Upload(IFormFile uploads)
        {
            string filename = uploads.FileName;


            if(filename.Contains(".xls") || filename.Contains(".xlsx"))
            {
                Workbook workbook = new Workbook(); 
                workbook.LoadFromStream(uploads.OpenReadStream());
                Worksheet worksheet = workbook.Worksheets[0];

                _items.Add(uploads.FileName); // сохранение файла, который мы записываем
                ViewBag.ListFiles = _items;
                CellRange locatedRange = worksheet.AllocatedRange; 

                using(var dbcontext = new ApplicationDbContext()) // работа в рамках подключения бд
                {


                    for (int i = 9; i <= locatedRange.LastRow; i++) // Проходим до последней строки с данными
                    {
                        string cellValue = locatedRange[i, 1].Value.ToString(); // читаем данные из слота

                        if (cellValue.StartsWith("КЛАСС", StringComparison.OrdinalIgnoreCase) && cellValue.Length > "КЛАСС".Length) // проверяем является ли Классом
                        {
                            // Извлекаем точное имя класса
                            string className = cellValue;
                            
                                dbcontext.Classes.Add(new Classes() { NameClass = className }); // добавляем новый класс
                            
                        }
                    }
                    dbcontext.SaveChanges(); // сохраняем в бд

                    string nameclass = "";
                    for (int i = 9; i < locatedRange.LastRow; i++) // Проходим до последней строки с данными
                    {                       
                        if (locatedRange[i, 1].Value.ToString().StartsWith("КЛАСС", StringComparison.OrdinalIgnoreCase))  // проверяем, класс ли эта строка
                        {
                            nameclass = locatedRange[i, 1].Value.ToString(); // сохраняем текущий класс
                        }

                        if (int.TryParse(locatedRange[i, 1].Value.ToString(), out int num)) // проверяем, значение ли в слоте
                            {

                           
                                                            
                                dbcontext.Account.Add(new Account() { NumAccount = num, NameClass = nameclass }); // Добавляем новый счет
                                dbcontext.OpeningBalance.Add(new OpeningBalance() { NumAccount = num, Active = float.Parse(locatedRange[i, 2].Value), Passive = float.Parse(locatedRange[i, 3].Value) }); // добавляем входящее сальдо
                                dbcontext.TurnOver.Add(new TurnOver() { NumAccount = num, Credit = float.Parse(locatedRange[i, 4].Value), Debit = float.Parse(locatedRange[i, 5].Value) }); // добавление оборот

                                dbcontext.ClosingBalance.Add(new ClosingBalance() { NumAccount = num, Active = float.Parse(locatedRange[i, 6].Value), Passive = float.Parse(locatedRange[i, 7].Value) }); // добавление исходящее сальдо
                               
                                 dbcontext.SaveChanges(); // сохранение данных в бд
                            }
                            
                    }
                }
                
            }


            return View("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
