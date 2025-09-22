using Bibliotheque.Adapter.EntityFramework.Schema;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Adapter.EntityFramework;

internal class BibliothequeDbContext : DbContext
{
    public DbSet<LivreDto> Livres { get; [UsedImplicitly] init; }

    public BibliothequeDbContext(DbContextOptions<BibliothequeDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LivreDto>();
    }
}