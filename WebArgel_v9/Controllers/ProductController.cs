using Microsoft.AspNetCore.Mvc;
using WebArgel_v9.Helpers;
using WebArgel_v9.Interfaces;
using WebArgel_v9.Models;

namespace WebArgel_v9.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult AddProduct() => View();

        [HttpPost]
        public async Task<IActionResult> AddProduct(Argel_Produit argelProduit)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Veuillez corriger les erreurs du formulaire.";
                return View("AddProduct",argelProduit);
            }

            try
            {
                bool saved = await _productService.AddProduct(argelProduit);
                if(saved)
                    ViewBag.Success = "Produit ajouté avec succès.";
                else
                    ViewBag.Error = "clé Produit doublant !";
                return View("AddProduct", new Argel_Produit());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Erreur lors de l'ajout du produit : " + ex.Message;
                return View("AddProduct", argelProduit);
            }
        }

        [HttpGet]
        public async Task<IActionResult> AllProducts(int page = 1)
        {
            const int pageSize = 10;
            var produits = await _productService.getAll();
            var paginated = new PaginationResult<Argel_Produit>(produits, page, pageSize);
            return View(paginated);
        }

        [HttpGet]
        public async Task<IActionResult> ParRef(string refId, string cdp, int page = 1)
        {
            const int pageSize = 50;

            var produits = await _productService.FilterTable(refId, cdp);
            var paginated = new PaginationResult<Argel_Produit>(produits, page, pageSize);

            ViewBag.RefId = refId;
            ViewBag.Cdp = cdp;

            return View(paginated);
        }

        [HttpGet]
        public async Task<IActionResult> FilterTableProduct(string refId, string cdp, int page = 1)
        {
            var filtred = await _productService.FilterTable(refId?.ToLower(), cdp?.ToLower());
            var paginated = new PaginationResult<Argel_Produit>(filtred, page, 10);
            return View("AllProducts", paginated);
        }
        [HttpGet]
        public async Task<IActionResult> ParCategorie(string categorie)
        {
            var byCategorie = await _productService.GetByCategorie(categorie);
            return View(byCategorie);
        }
        [HttpGet]
        public async Task<IActionResult> EditProduct(string refId, string cdp, int annee)
        {
            var product = await _productService.GetByIdAsync(refId, cdp, annee);
            if (product == null)
                return NotFound();

            return View(product);
        }
        [HttpPost]
        public async Task<IActionResult> EditProduct(Argel_Produit argelProduit)
        {
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    Console.WriteLine($"Champ: {modelState.Key}, Erreur: {error.ErrorMessage}");
                }
            }
            if (!ModelState.IsValid)
                return View("EditProduct");
            await _productService.EditProduct(argelProduit);
            return RedirectToAction("AllProducts");
        }
    }

}
