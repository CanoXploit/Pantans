using CsvHelper.Configuration.Attributes;

namespace EmbassamentsDB;

//Clase auxiliar per representar les dades del csv,
//cada propietat es una columna del fitxer de les dades
public class DadesCsv
{
    [Index(0)]
    public double? Percentatge { get; set; }

    [Index(1)]
    public DateTime Dia { get; set; }

    [Index(2)]
    public double? Volum { get; set; }

    [Index(3)]
    public string Estacio { get; set; } = "";

    [Index(4)]
    public double? Nivell { get; set; }

    [Index(5)]
    public string CsvId { get; set; } = "";
}