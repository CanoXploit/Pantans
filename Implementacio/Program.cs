using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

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

//Entitat Medicio
//Representa una medicio d'un embas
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


//DbContext
class EmbassamentConquesCtx : DbContext
{
    public DbSet<Embassament> Embassaments {get;set;}
    public DbSet<Medicio> Medicions{get;set;}
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
        .UseNpgsql("Host=localhost;Port=5432;Database=db;Username=jose;Password=jose")
        .LogTo(System.Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging();
    }

    //configuracio del model, relacions i restriccions
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //relacio 1:N embassament a medicio
        modelBuilder.Entity<Medicio>()
            .HasOne(m => m.Embassament)
            .WithMany(e => e.Medicions)
            .HasForeignKey(m => m.EmbassamentId);
        
        //evitar duplicats
        modelBuilder.Entity<Embassament>()
        .HasIndex(e => e.estacio)
        .IsUnique();

        //evitar duplicats
        modelBuilder.Entity<Medicio>()
        .HasIndex(m => m.CsvId)
        .IsUnique();
    }
}
class Program
{
    static void Main(string[] args)
    {
        using var db = new EmbassamentConquesCtx();
        db.Database.EnsureCreated();

        //llegeix csv
        var lineas = File.ReadAllLines("../datos.csv");

        //cache en memoria dels ids inserits
        var csvIdsExistentes = db.Medicions
        .Select(m => m.CsvId)
        .ToHashSet();

        //llegeix el csv i salta la primera linia del encapçalament
        foreach (var linea in lineas.Skip(1))
        {
            var c = linea.Split(',');

            //id unic del csv
            var csvId = c[5]; 

            //si existeix es salta per evitar duplicats
            if (csvIdsExistentes.Contains(csvId))
            {
                continue;
            }

            //parseja nomes els numeros pel percentatge
            double? porcentaje = double.TryParse(c[0], NumberStyles.Any, CultureInfo.InvariantCulture, out var p) ? p : null;
           
            //parseig de data
            DateTime fecha;
            if (!DateTime.TryParse(c[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                fecha = DateTime.UtcNow;
            }

            //Forçem Kind pel UTC 
            fecha = DateTime.SpecifyKind(fecha, DateTimeKind.Utc);

            double? volumen = double.TryParse(c[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
            var nombreEmbalse = c[3].Trim();
            double? nivel = double.TryParse(c[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : null;

            //busquem si l'embassament existeix
            var embalse = db.Embassaments.FirstOrDefault(e => e.estacio == nombreEmbalse);

            //si no existeix el creem
            if (embalse == null)
            {
                embalse = new Embassament
                {
                    estacio = nombreEmbalse
                };

                db.Embassaments.Add(embalse);
                db.SaveChanges();
            }

            //Creem la medicio
            var medicion = new Medicio
            {
                dia = fecha,
                volum_embassat = volumen,
                percentatge_volum_embassat = porcentaje,
                nivell_absolut = nivel,
                EmbassamentId = embalse.id,
                CsvId = csvId
            };
            db.Medicions.Add(medicion);
            csvIdsExistentes.Add(csvId);
        }

        db.SaveChanges();

        Console.WriteLine("Importación completada ");
    }
}