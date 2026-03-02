using EntradasHuacalesJEG.DAL;
using EntradasHuacalesJEG.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EntradasHuacalesJEG.Services
{
    public class EntradasHuacalesService(IDbContextFactory<Contexto> DbFactory)
    {
        public async Task<bool> Existe(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.EntradasHuacales.AnyAsync(e => e.EntradaId == id);
        }

        public async Task<bool> Insertar(EntradasHuacales entrada)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            contexto.EntradasHuacales.Add(entrada);

            return await contexto.SaveChangesAsync() > 0;
        }

        public async Task<bool> Modificar(EntradasHuacales entrada)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            var entity = await contexto.EntradasHuacales.FirstOrDefaultAsync(e => e.EntradaId == entrada.EntradaId);
            if (entity is null)
                return false;

            contexto.Entry(entity).CurrentValues.SetValues(entrada);
            return await contexto.SaveChangesAsync() > 0;
        }

        public async Task<EntradasHuacales?> Buscar(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.EntradasHuacales.FirstOrDefaultAsync(e => e.EntradaId == id);
        }

        public async Task<bool> Guardar(EntradasHuacales entrada)
        {
            if (!await Existe(entrada.EntradaId))
            {
                return await Insertar(entrada);
            }
            else
            {
                return await Modificar(entrada);
            }
        }

        public async Task<List<EntradasHuacales>> Listar(Expression<Func<EntradasHuacales, bool>> criterio)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.EntradasHuacales.Where(criterio).AsNoTracking().ToListAsync();
        }

        public async Task<bool> Eliminar(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            var entidad = await contexto.EntradasHuacales.FirstOrDefaultAsync(e => e.EntradaId == id);
            if (entidad is null)
            {
                return false;
            }

            contexto.EntradasHuacales.Remove(entidad);
            return await contexto.SaveChangesAsync() > 0;
        }
    }
}
