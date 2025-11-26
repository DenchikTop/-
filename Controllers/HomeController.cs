using Microsoft.AspNetCore.Mvc;
using HandMadeMarket.Models;

namespace HandMadeMarket.Controllers
{
    public class HomeController : Controller
    {
        private static readonly List<Product> _products = new()
        {
            new Product
            {
                Id = 1,
                Title = "Ручная керамика",
                Description = "Уникальная керамика, созданная вручную",
                Price = 2500,
                Rating = 4.8,
                Reviews = 24,
                ImageUrl = "https://i.pinimg.com/736x/9f/ce/3a/9fce3ab716ee4a9b35f782ff563d5af5.jpg=Керамика",
                Seller = "Мария К.",
                Category = "Керамика",
                Location = "Москва",
                Delivery = "3-5 дней"
            },
            new Product
            {
                Id = 2,
                Title = "Вязаный свитер",
                Description = "Теплый свитер ручной вязки из натуральной шерсти",
                Price = 4200,
                Rating = 4.9,
                Reviews = 42,
                ImageUrl = "https://placehold.co/300x300/4ECDC4/FFFFFF?text=Свитер",
                Seller = "Анна В.",
                Category = "Одежда",
                Location = "Санкт-Петербург",
                Delivery = "2-4 дня"
            },
            new Product
            {
                Id = 3,
                Title = "Деревянная шкатулка",
                Description = "Изящная шкатулка из дуба с ручной резьбой",
                Price = 3800,
                Rating = 4.7,
                Reviews = 18,
                ImageUrl = "https://placehold.co/300x300/45B7D1/FFFFFF?text=Шкатулка",
                Seller = "Иван С.",
                Category = "Дерево",
                Location = "Екатеринбург",
                Delivery = "4-7 дней"
            },
            new Product
            {
                Id = 4,
                Title = "Свечи ручной работы",
                Description = "Ароматические свечи из соевого воска",
                Price = 850,
                Rating = 4.6,
                Reviews = 67,
                ImageUrl = "https://placehold.co/300x300/96CEB4/FFFFFF?text=Свечи",
                Seller = "Елена К.",
                Category = "Свечи",
                Location = "Новосибирск",
                Delivery = "1-3 дня"
            },
            new Product
            {
                Id = 5,
                Title = "Серебряные серьги",
                Description = "Элегантные серьги ручной работы из стерлингового серебра",
                Price = 5600,
                Rating = 4.9,
                Reviews = 31,
                ImageUrl = "https://placehold.co/300x300/FFEAA7/333333?text=Серьги",
                Seller = "Дмитрий П.",
                Category = "Ювелирные изделия",
                Location = "Казань",
                Delivery = "2-5 дней"
            },
            new Product
            {
                Id = 6,
                Title = "Текстильная игрушка",
                Description = "Мягкая игрушка ручной работы из натуральных тканей",
                Price = 1200,
                Rating = 4.8,
                Reviews = 53,
                ImageUrl = "https://placehold.co/300x300/DDA0DD/FFFFFF?text=Игрушка",
                Seller = "Ольга М.",
                Category = "Игрушки",
                Location = "Ростов-на-Дону",
                Delivery = "3-6 дней"
            }
        };

        public IActionResult Index(string searchQuery)
        {
            var model = new HomeIndexViewModel
            {
                Products = string.IsNullOrEmpty(searchQuery)
                    ? _products
                    : _products.Where(p =>
                        p.Title.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                        p.Description.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                        p.Seller.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)
                    ).ToList(),
                SearchQuery = searchQuery ?? ""
            };

            return View(model);
        }

        public IActionResult Profile()
        {
            var model = new ProfileViewModel
            {
                User = new User { Name = "Анна Иванова", Role = "Мастер по керамике" },
                Products = _products.Take(6).ToList()
            };
            return View(model);
        }
    }

    public class HomeIndexViewModel
    {
        public List<Product> Products { get; set; } = new();
        public string SearchQuery { get; set; } = "";
    }

    public class ProfileViewModel
    {
        public User User { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }

    public class User
    {
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";
    }
}