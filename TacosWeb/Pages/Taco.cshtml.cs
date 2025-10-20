// TacoModel.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json; // <-- ¡Añade este using para poder deserializar!
using TacosWeb.DTO;

namespace TacosWeb.Pages
{
    public class TacoModel : PageModel
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TacoModel> _logger;

        public Order? Order { get; set; }
        public Flavor? Flavor { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public TacoModel(IHttpClientFactory httpClientFactory, ILogger<TacoModel> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _logger = logger;
        }

        // En TacosWeb/Pages/Taco.cshtml.cs

        public async Task OnGetAsync()
        {
            try
            {
                string orderUrl = $"https://localhost:7287/api/Orders/{Id}";
                Order = await _httpClient.GetFromJsonAsync<Order>(orderUrl);

                if (Order != null)
                {
                    string flavorUrl = $"https://localhost:7287/flavors/{Order.flavorId}";

                    Flavor = await _httpClient.GetFromJsonAsync<Flavor>(flavorUrl);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los detalles del taco por Id");
                Order = null;
                Flavor = null;
            }
        }
    }
    }