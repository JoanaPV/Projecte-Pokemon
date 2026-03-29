using Microsoft.EntityFrameworkCore;

public class PokemonContext : DbContext
{
    public PokemonContext()
    {
        Database.EnsureCreated();
    }

    public DbSet<Pokemon> Pokemons { get; set; }
    public DbSet<Entrenador> Entrenadors { get; set; }
    public DbSet<Moviment> Moviments { get; set; }
    public DbSet<Combat> Combats { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=pokemon;User Id=root;Password=super3;Trusted_Connection=True;")
                .UseLazyLoadingProxies(); // AIXÒ ACTIVA EL LAZY LOADING AUTOMÀTIC com EF6  
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // MANY TO MANY: Entrenadors <-> Combats
        modelBuilder.Entity<Combat>()
            .HasMany(c => c.Entrenadors)
            .WithMany(e => e.combats)
            .UsingEntity(j => j.ToTable("CombatEntrenadors"));

        // MANY TO ONE: Combat -> Guanyador
        modelBuilder.Entity<Combat>()
            .HasOne(c => c.Guanyador)
            .WithMany(e => e.combatsGuanyats)
            .HasForeignKey("GuanyadorId")   
            .OnDelete(DeleteBehavior.Restrict);

        // CONFIGURAR RECURSIVAS
        modelBuilder.Entity<Pokemon>()
            .HasMany(t => t.evolucioPrevia)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "EvolucionsPrevies", // Nom de la taula
                r => r // RIGHT
                    .HasOne<Pokemon>()
                    .WithMany()
                    .HasForeignKey("IdEvolucioPrevia"),

                l => l // LEFT
                    .HasOne<Pokemon>()
                    .WithMany()
                    .HasForeignKey("IdPokemon")
            );
        modelBuilder.Entity<Pokemon>()
            .HasMany(t => t.evolucioSeguent)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "EvolucionsSeguents", // Nom de la taula
                r => r // RIGHT
                    .HasOne<Pokemon>()
                    .WithMany()
                    .HasForeignKey("IdEvolucioSeguents"),

                l => l // LEFT
                    .HasOne<Pokemon>()
                    .WithMany()
                    .HasForeignKey("IdPokemon")
            );



    }
}
