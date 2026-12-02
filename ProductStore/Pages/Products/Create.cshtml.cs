using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductStore.Data;
using ProductStore.Models;
using ProductStore.Services;

namespace ProductStore.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ProductRepository _repository;
        private readonly ProductImageService _imageService;

        public CreateModel(ProductRepository repository, ProductImageService imageService)
        {
            _repository = repository;
            _imageService = imageService;
        }

        [BindProperty]
        public Product NewProduct { get; set; } = new();

        [BindProperty]
        public IFormFile? Photo { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string? imageError = _imageService.Validate(Photo);
            if (imageError != null)
            {
                ModelState.AddModelError("Photo", imageError);
            }
            if (!ModelState.IsValid)
            {
                return Page();
            }

            NewProduct.ImagePath = await _imageService.SaveAsync(Photo!);
            await _repository.AddAsync(NewProduct);
            return RedirectToPage("Index");
        }
    }
}
