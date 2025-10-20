using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TacosWeb.DTO;
using TacosWeb.Models;

namespace TacosWeb.Pages
{
    public class AgregarModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly HttpClient _httpClient;

        [BindProperty]
        public OrderInputDTO Input { get; set; } = new();

        public Order? OrderCreated { get; set; }

        public List<Flavor> Flavors { get; set; }

        public AgregarModel(ILogger<IndexModel> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task OnGetAsync()
        {
            try
            {
                string flavorsUrl = "https://localhost:7287/flavors";
                var flavorsTask = _httpClient.GetFromJsonAsync<List<Flavor>>(flavorsUrl);

                Flavors = await flavorsTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en la peticion");
                Flavors = new List<Flavor>();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                string url = "https://localhost:7287/api/Orders/";
                var response = await _httpClient.PostAsJsonAsync(url, Input);

                if (response.IsSuccessStatusCode)
                {
                    OrderCreated = await response.Content.ReadFromJsonAsync<Order>();
                    TempData["Success"] = $"Taco '{OrderCreated?.CustomerName}' creado correctamente";
                }
                else
                {
                    TempData["Error"] = "Error al crear el taco ";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar taco a la API");
                TempData["Error"] = "Error al conectar con la API.";
            }
            try
            {
                Flavors = await _httpClient.GetFromJsonAsync<List<Flavor>>("https://localhost:7287/flavors");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al recargar sabores en POST");
                Flavors = new List<Flavor>(); // Aseguramos que no sea null
            }
            return Page();
        }


    }
}
