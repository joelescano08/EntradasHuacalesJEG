using EntradasHuacalesJEG.Models;
using Microsoft.EntityFrameworkCore;

namespace EntradasHuacalesJEG.DAL;


public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public DbSet<EntradasHuacales> EntradasHuacales { get; set;}


}
