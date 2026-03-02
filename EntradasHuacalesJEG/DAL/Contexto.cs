using EntradasHuacalesJEG.Models;
using Microsoft.EntityFrameworkCore;

namespace EntradasHuacalesJEG.DAL;


public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public DbSet<EntradasHuacales> EntradasHuacales { get; set; }

    public DbSet<EntradasHuacalesDetalle> EntradasHuacalesDetalle { get; set; }

    public DbSet<TiposHuacales> TiposHuacales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed de TiposHuacales para que existan algunos tipos desde el inicio.
        // Los IDs deben ser fijos para que EF pueda rastrear estos registros.
        modelBuilder.Entity<TiposHuacales>().HasData(
            new TiposHuacales { TipoId = 1, Descripcion = "Huacal Rojo", Existencia = 50 },
            new TiposHuacales { TipoId = 2, Descripcion = "Huacal Verde", Existencia = 50 },
            new TiposHuacales { TipoId = 3, Descripcion = "Huacal Azul", Existencia = 50 }
        );
    }


}
