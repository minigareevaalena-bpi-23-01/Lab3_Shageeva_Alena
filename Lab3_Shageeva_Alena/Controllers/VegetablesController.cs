using Lab3_Shageeva_Alena.Models;
using Microsoft.AspNetCore.Mvc;


namespace Lab3_Shageeva_Alena.Controllers
{
    public class VegetablesController : Controller
    {
        public ActionResult Index()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };

            return View(veggies);
        }

        public ActionResult FirstViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };

            return View(veggies);
        }


        public ActionResult SecondViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
             {
             new Vegetable { Id = 1, Name = "Картофель" },
             new Vegetable { Id = 2, Name = "Морковь" },
             new Vegetable { Id = 3, Name = "Лук" },
             new Vegetable { Id = 4, Name = "Капуста" },
             new Vegetable { Id = 5, Name = "Свекла" }
             };

            var sorted = veggies.OrderBy(v => v.Name).ToList();
            return View(sorted);
        }


        public ActionResult ThirdViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };

            var groupedVeggies = veggies.GroupBy(v => v.Name[0].ToString())
                                       .OrderBy(g => g.Key);
            return View(groupedVeggies);
        }
    }
}