using Microsoft.EntityFrameworkCore;

namespace MySite.Models
{
    public class PokemonContext : DbContext
    {
        public PokemonContext(DbContextOptions<PokemonContext> options) : base(options) { }

        public DbSet<Pokemon> Pokemons { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pokemon>().HasData(
                new Pokemon { Id = 1, Name = "Pikachu", Type = "Electric", Level = 5, PokedexNumber = 25 },
                new Pokemon { Id = 2, Name = "Bulbasaur", Type = "Grass", Level = 5, PokedexNumber = 1 }
            );
        }
    }
}
