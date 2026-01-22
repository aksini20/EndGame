using GamingShop.Models;
using System.ComponentModel.DataAnnotations;

namespace GamingShop.ViewModels
{
    public class HomeVm
    {
        public IEnumerable<Product> Products { get; set; }
        public IEnumerable<Category> Categories { get; set; }
    }
}
