using System.ComponentModel.DataAnnotations;

namespace EmbassamentsDB;

//Entitat Medicio
//Representa una medicio d'un embas
public class Medicio
{
    [Key] //Clau primaria
    public int Id {get;set;}

    //data medicio
    public DateTime Dia {get;set;}

    //valors
    public double? Volum_embassat { get; set; }
    public double? Percentatge_volum_embassat { get; set; }
    public double? Nivell_absolut { get; set; }

    //Clau forana, referencia de l'embassament
    public int EmbassamentId {get;set;}

    //navegacio
    public Embassament Embassament {get;set;} = default!;

    //id original del csv (per evitar duplicats)
    public string CsvId { get; set; } = null!;
}
