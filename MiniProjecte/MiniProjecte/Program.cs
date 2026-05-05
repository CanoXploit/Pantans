using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace MiniProjecte;

public class Embassament
{
    [Key]
    public int id{get;set;}
    public required string estacio{get;set;}
    public List<Medicio> Medicions {get;set;} = new();
}
public class Medicio
{
    [Key]
    public int id {get;set;}
    public DateTime dia {get;set;}
    public double? volum_embassat { get; set; }
    public double? percentatge_volum_embassat { get; set; }
    public double? nivell_absolut { get; set; }
    public int EmbassamentId {get;set;}
    public Embassament? Embassament {get;set;}

    public string CsvId { get; set; } = null!;
}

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
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicio>()
            .HasOne(m => m.Embassament)
            .WithMany(e => e.Medicions)
            .HasForeignKey(m => m.EmbassamentId);

        modelBuilder.Entity<Embassament>()
            .HasIndex(e => e.estacio)
            .IsUnique();
    }
}
class Program
{
    static void Main(string[] args)
    {
        using var db = new EmbassamentConquesCtx();
        db.Database.EnsureCreated();

        var lineas = File.ReadAllLines("../datos.csv");
        var csvIdsExistentes = db.Medicions
        .Select(m => m.CsvId)
        .ToHashSet();

        foreach (var linea in lineas.Skip(1))
        {
            var c = linea.Split(',');

            var csvId = c[5]; 
            double? porcentaje = double.TryParse(c[0], NumberStyles.Any, CultureInfo.InvariantCulture, out var p) ? p : null;
            DateTime fecha;
            if (!DateTime.TryParse(c[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                fecha = DateTime.UtcNow;
            }

            fecha = DateTime.SpecifyKind(fecha, DateTimeKind.Utc);
            double? volumen = double.TryParse(c[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
            var nombreEmbalse = c[3].Trim();
            double? nivel = double.TryParse(c[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : null;
            var embalse = db.Embassaments.FirstOrDefault(e => e.estacio == nombreEmbalse);
           if (csvIdsExistentes.Contains(csvId))
            {
                continue;
            }
            if (embalse == null)
            {
                embalse = new Embassament
                {
                    estacio = nombreEmbalse
                };

                db.Embassaments.Add(embalse);
                db.SaveChanges();
            }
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