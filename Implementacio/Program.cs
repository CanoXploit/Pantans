using System.Globalization;
using CsvHelper;
using EmbassamentsDB;

namespace Implementacio;

class Program
{
    static void Main(string[] args)
    {
        //Creem el context de la bdd
        using var db = new EmbassamentConquesCtx();

        //Comprova que la base de dades existeixi
        db.Database.EnsureCreated();

        //Importem el csv
        ImportarCsv(db);

        Console.WriteLine("Importación completada");
    }

    //Metode principal per importar el csv
    private static void ImportarCsv(EmbassamentConquesCtx db)
    {
        //Cache ids existents per evitar duplicats
        var csvIdsExistentes =
            db.Medicions
            .Select(m => m.CsvId)
            .ToHashSet();

        //Cache embassaments en memoria
        var embassamentsCache =
            db.Embassaments
            .ToDictionary(e => e.Estacio, e => e);

        //Obrim el fitxer csv
        using var reader = new StreamReader("datos.csv");

        //Creem lector csv
        using var csv =
            new CsvReader(
                reader,
                CultureInfo.InvariantCulture);

        //Llegim registres
        var registros = csv.GetRecords<DadesCsv>();

        int contador = 0;

        //Recorrem el csv
        foreach (var r in registros)
        {
            ProcesarRegistro(
                db,
                r,
                csvIdsExistentes,
                embassamentsCache);

            contador++;

            //Guardem cada 1000 registres
            if (contador % 1000 == 0)
            {
                db.SaveChanges();

                Console.WriteLine(
                    $"Guardados {contador} registros...");
            }
        }

        //Guardar canvis pendents
        db.SaveChanges();
    }

    //Procesa una fila del csv
    private static void ProcesarRegistro(
        EmbassamentConquesCtx db,
        DadesCsv r,
        HashSet<string> csvIdsExistentes,
        Dictionary<string, Embassament> embassamentsCache)
    {
        //Evitar duplicats
        if (csvIdsExistentes.Contains(r.CsvId))
        {
            return;
        }

        //Buscar o crear embassament
        var embalse =
            BuscaOcreaEmbalse(
                db,
                r.Estacio.Trim(),
                embassamentsCache);

        //Crear medicio
        var medicion =
    CrearMedicio(
        r,
        embalse);

        //Afegir medicio
        db.Medicions.Add(medicion);

        //Guardar id al cache
        csvIdsExistentes.Add(r.CsvId);
    }

    //Crear objecte Medicio
    private static Medicio CrearMedicio(
        DadesCsv r,
        Embassament embassament)
    {
        return new Medicio
        {
            Dia = DateTime.SpecifyKind(
                r.Dia,
                DateTimeKind.Utc),

            Volum_embassat = r.Volum,

            Percentatge_volum_embassat = r.Percentatge,

            Nivell_absolut = r.Nivell,

            Embassament = embassament,

            CsvId = r.CsvId
        };
    }

    //Buscar o crear embassament
    private static Embassament BuscaOcreaEmbalse(
        EmbassamentConquesCtx db,
        string nombreEmbalse,
        Dictionary<string, Embassament> embassamentsCache)
    {
        //Buscar al cache
        if (embassamentsCache.TryGetValue(
            nombreEmbalse,
            out var embalse))
        {
            return embalse;
        }

        //Crear nou embassament
        embalse = new Embassament
        {
            Estacio = nombreEmbalse
        };

        //Afegir al context
        db.Embassaments.Add(embalse);

        //Guardar al cache
        embassamentsCache[nombreEmbalse] = embalse;

        return embalse;
    }
}