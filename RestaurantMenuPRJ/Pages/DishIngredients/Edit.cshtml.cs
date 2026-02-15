using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantMenuPRJ.Data.Models;

namespace RestaurantMenuPRJ.Pages_DishIngredients
{
    [Authorize(Roles = "Manager,Admin")]
    public class EditModel : PageModel
    {
        private readonly RestaurantMenuPRJ.Data.Models.RestaurantMenuContext _context;

        public EditModel(RestaurantMenuPRJ.Data.Models.RestaurantMenuContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DishIngredient DishIngredient { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dishingredient =  await _context.DishIngredients.FirstOrDefaultAsync(m => m.Id == id);
            if (dishingredient == null)
            {
                return NotFound();
            }
            DishIngredient = dishingredient;
           ViewData["DishId"] = new SelectList(_context.Dishes, "Id", "Id");
           ViewData["IngredientId"] = new SelectList(_context.Ingredients, "Id", "Id");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(DishIngredient).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DishIngredientExists(DishIngredient.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool DishIngredientExists(int id)
        {
            return _context.DishIngredients.Any(e => e.Id == id);
        }
    }
}
