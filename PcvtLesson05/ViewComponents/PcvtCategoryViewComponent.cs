using Microsoft.AspNetCore.Mvc;
using PcvtLesson05.Models;

namespace PcvtLesson05.ViewComponents
{
    public class PcvtCategoryViewComponent:ViewComponent
    {
         public IViewComponentResult Invoke(bool? active)
        {
            var categories = new List<PcvtCategory>
            {
                new PcvtCategory { CategoryId = 1, CategoryName = "Electronics", IsActive = true },
                new PcvtCategory { CategoryId = 2, CategoryName = "Books", IsActive = true },
                new PcvtCategory { CategoryId = 3, CategoryName = "Clothing", IsActive = false },
                new PcvtCategory { CategoryId = 4, CategoryName = "Home & Kitchen", IsActive = true },
                new PcvtCategory { CategoryId = 5, CategoryName = "Sports & Outdoors", IsActive = true },
                new PcvtCategory { CategoryId = 6, CategoryName = "Toys & Games", IsActive = false },

            };
            active = active ?? true;
            categories = categories.Where(c => c.IsActive==active.Value).ToList();
            
            return View(categories);
        }
    }
}
