using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmbassamentsDB;


//DbContext
public class EmbassamentConquesCtx : DbContext
{
    public DbSet<Embassament> Embassaments {get;set;}
    public DbSet<Medicio> Medicions{get;set;}
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
        .UseNpgsql("Host=database-1.cmsh3s2zzort.us-east-1.rds.amazonaws.com;Port=5432;Database=postgres;Username=postgres;Password=postgres1")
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
        .HasIndex(e => e.Estacio)
        .IsUnique();

        //evitar duplicats
        modelBuilder.Entity<Medicio>()
        .HasIndex(m => m.CsvId)
        .IsUnique();
    }
}