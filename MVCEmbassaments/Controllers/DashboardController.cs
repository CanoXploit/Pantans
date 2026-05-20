using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using MVCEmbassaments.Models;
using EmbassamentsDB;
using System.Data.Common;

namespace MVCEmbassaments.Controllers;

public class DashboardController : Controller
{
    private readonly HttpClient _httpClient;

    public DashboardController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

// Aquest controlador carga la informacio principal del dashboard,
// Llegeix els embassaments, calcula el volum total, calcula el porcentatge mig total
    public async Task<IActionResult> Index()
    {
        using var ctx = new EmbassamentConquesCtx();

        //Obtenim tots els embassaments i els convertuim a EmbassamentViewModel
        var embassaments = ctx.Embassaments.Select(embassament => new EmbassamentViewModel()
            {
                Id = embassament.Id,
                Estacio = embassament.Estacio
            }
        ).ToList();

        //Per cada embassament, busquem la medicio mes recient i agafem el volum embassat,
        // i despres es suma tot
        var total_volum = 
            ctx
            .Embassaments
            .Sum( embassament => 
                    embassament
                    .Medicions
                    .OrderByDescending(m => m.Dia)
                    .Where(m=> m.Volum_embassat != null)
                    .First()
                    .Volum_embassat
            );

        //Fem el mateix que abans pero ara fem la mitga del percentatge
        var percentatge_mitja = 
            ctx
            .Embassaments
            .Average( embassament => 
                    embassament
                    .Medicions
                    .OrderByDescending(m => m.Dia)
                    .Where(m=> m.Percentatge_volum_embassat != null)
                    .First()
                    .Percentatge_volum_embassat
            );

        //Aqui gaurdem tota la informacio que necesita la visa
        DashboardViewModel dashboard = new()
        {
            TotalVolum = total_volum ?? 0,
            PercentatgeMitja = percentatge_mitja ?? 0,
            Estacions=embassaments
        };
        return View(dashboard);
    }
}