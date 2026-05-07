namespace EmbassamentClassLib;
using System.ComponentModel.DataAnnotations;

//Fem una ClassLib per afegir totes les clases o les entitats, i les referenciem amb l'api per poder-les utiliztarles juntes

public class Embassament
{
    [Key] //clau primaria
    public int id{get;set;}

    //nom unic de l'embassament
    public required string estacio{get;set;}

    //relacio 1:N, un embassament te moltes medicions
    public List<Medicio> Medicions {get;set;} = new();
}
public class Medicio
{
    [Key] //Clau primaria
    public int id {get;set;}

    //data medicio
    public DateTime dia {get;set;}

    //valors
    public double? volum_embassat { get; set; }
    public double? percentatge_volum_embassat { get; set; }
    public double? nivell_absolut { get; set; }

    //Clau forana, referencia de l'embassament
    public int EmbassamentId {get;set;}

    //navegacio
    public Embassament? Embassament {get;set;}

    //id original del csv (per evitar duplicats)
    public string CsvId { get; set; } = null!;
}