using System.ComponentModel.DataAnnotations;

namespace Implementacio;

//Entitat Embassament
//Representa un embassament
public class Embassament
{
    [Key] //clau primaria
    public int id{get;set;}

    //nom unic de l'embassament
    public required string estacio{get;set;}

    //relacio 1:N, un embassament te moltes medicions
    public List<Medicio> Medicions {get;set;} = new();
}
