using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using MVCEmbassaments.Models;

namespace MVCEmbassaments.Controllers;

public class DashboardController : Controller
{
    private readonly HttpClient _httpClient;

    public DashboardController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
    }


    public async Task<IActionResult> Index()
    {
        var estacions = await _httpClient.GetFromJsonAsync<List<Embassament>>
        (
            "http://localhost:5148/estacions"
        );

        var dashboard = await _httpClient.GetFromJsonAsync<DashboardViewModel>
        (
            "http://localhost:5148/dashboard"
        );

        if (dashboard == null)
        {
            dashboard = new DashboardViewModel();
        }

        dashboard.Estacions = estacions ?? new();

        return View(dashboard);
    }
}