using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TacosWeb.DTO;
using TacosWeb.Models;

namespace TacosWeb.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly HttpClient _httpClient;

        public List<Order>? Orders {  get; set; }
        public List<Flavor>? Flavors { get; set; }
        public IndexModel(ILogger<IndexModel> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task OnGetAsync()
        {
            try
            {
                string ordersUrl = "https://localhost:7287/api/Orders/";

                string flavorsUrl = "https://localhost:7287/flavors";

                var ordersTask = _httpClient.GetFromJsonAsync<List<Order>>(ordersUrl);
                var flavorsTask = _httpClient.GetFromJsonAsync<List<Flavor>>(flavorsUrl);

                Orders = await ordersTask;
                Flavors = await flavorsTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en la peticion");
                Orders = new List<Order>();
                Flavors = new List<Flavor>();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                string deleteUrl = $"https://localhost:7287/api/Orders/{id}";

                var response = await _httpClient.DeleteAsync(deleteUrl);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("No se pudo borrar la orden con ID {OrderId}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al intentar borrar la orden con ID {OrderId}", id);
            }
            return RedirectToPage();
        }
    }
}
