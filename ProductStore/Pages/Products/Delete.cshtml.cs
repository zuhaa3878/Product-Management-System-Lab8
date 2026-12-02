using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductStore.Data;
using ProductStore.Models;
using ProductStore.Services;

namespace ProductStore.Pages.Products
{
    public class DeleteModel : PageModel
    {
        private readonly ProductRepository _repository;
        private readonly ProductImageService _imageService;

        public DeleteModel(ProductRepository repository, ProductImageService imageService)
        {
            _repository = repository;
            _imageService = imageService;
        }

        [BindProperty]
        public Product ProductToDelete { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ProductToDelete = product;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _imageService.Delete(ProductToDelete.ImagePath);
            await _repository.DeleteAsync(ProductToDelete.Id);
            return RedirectToPage("Index");
        }
    }
}
