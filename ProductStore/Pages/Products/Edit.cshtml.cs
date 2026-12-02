using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductStore.Data;
using ProductStore.Models;
using ProductStore.Services;

namespace ProductStore.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ProductRepository _repository;
        private readonly ProductImageService _imageService;

        public EditModel(ProductRepository repository, ProductImageService imageService)
        {
            _repository = repository;
            _imageService = imageService;
        }

        [BindProperty]
        public Product ProductToEdit { get; set; } = new();

        [BindProperty]
        public IFormFile? NewPhoto { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product? product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ProductToEdit = product;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // A new photo is optional in edit: when one is selected it must be valid.
            if (NewPhoto != null && NewPhoto.Length > 0)
            {
                string? imageError = _imageService.Validate(NewPhoto);
                if (imageError != null)
                {
                    ModelState.AddModelError("NewPhoto", imageError);
                }
            }
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (NewPhoto != null && NewPhoto.Length > 0)
            {
                string oldPath = ProductToEdit.ImagePath;
                ProductToEdit.ImagePath = await _imageService.SaveAsync(NewPhoto);
                _imageService.Delete(oldPath);
            }

            await _repository.UpdateAsync(ProductToEdit);
            return RedirectToPage("Index");
        }
    }
}
