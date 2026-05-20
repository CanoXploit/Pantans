using Microsoft.AspNetCore.Mvc;
using EmbassamentsDB;
using MVCEmbassaments.Models;

namespace MVCEmbassaments.Controllers;

public class EstacionsController : Controller
{
    public IActionResult Index()
    {
        using var ctx = new EmbassamentConquesCtx();

        //Agafem l'id i el nom dels embassaments
        var estacions =
            ctx.Embassaments
            .Select(e => new EmbassamentViewModel
            {
                Id = e.Id,
                Estacio = e.Estacio
            })
            .ToList();

        //Ho retornem
        return View(estacions);
    }

    public IActionResult Details(int id)
    {
        using var ctx = new EmbassamentConquesCtx();

        //Intentem trobar l'embassament amb l'id que passem
        var embassament =
            ctx.Embassaments
            .FirstOrDefault(e => e.Id == id);

        //Si no el troba retorna error
        if (embassament == null)
            return NotFound();

        //Agafem totes les medicions de l'embassament ordenades de les mes noves
        var medicions =
            ctx.Medicions
            .Where(m => m.EmbassamentId == id)
            .OrderByDescending(m => m.Dia)
            .ToList();

        //Guardem al nou model el nom de l'estacio, el seu estat i la llista
        //de les seves medicions
        var model = new EstacioDetallViewModel
        {
            Estacio = embassament.Estacio,

            EstatActual = medicions.FirstOrDefault(),

            Medicions = medicions
        };

        return View(model);
    }

}