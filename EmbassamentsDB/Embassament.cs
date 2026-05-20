using System.ComponentModel.DataAnnotations;

namespace EmbassamentsDB;

//Entitat Embassament
//Representa un embassament
public class Embassament
{
    [Key] //clau primaria
    public int Id{get;set;}

    //nom unic de l'embassament
    public required string Estacio{get;set;}

    //relacio 1:N, un embassament te moltes medicions
    public List<Medicio> Medicions {get;set;} = new();
}
