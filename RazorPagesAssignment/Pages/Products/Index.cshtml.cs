using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesAssignment.Models;

namespace RazorPagesAssignment.Pages.Products
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; }

        public static List<Product> ProductList
            = new List<Product>();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            ProductList.Add(Product);

            return RedirectToPage();
        }
    }
}