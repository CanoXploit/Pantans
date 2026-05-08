namespace MVCEmbassaments.Models;
public class Medicio
{
    //Clau primaria
    public int id {get;set;}

    //data medicio
    public DateTime dia {get;set;}

    //valors
    public double? volum_embassat { get; set; }
    public double? percentatge_volum_embassat { get; set; }
    public double? nivell_absolut { get; set; }

    //Clau forana, referencia de l'embassament
    public string Embassament {get;set;} = "";

    //id original del csv (per evitar duplicats)

}