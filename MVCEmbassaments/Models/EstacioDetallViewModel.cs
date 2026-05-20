using EmbassamentsDB;

namespace MVCEmbassaments.Models;

public class EstacioDetallViewModel
{
    //nom de l'embassament
    public string Estacio { get; set; } = "";

    //ultima medició de l'embassament
    public Medicio? EstatActual { get; set; }

    //historic de dades
    public List<Medicio> Medicions { get; set; } = new();
}