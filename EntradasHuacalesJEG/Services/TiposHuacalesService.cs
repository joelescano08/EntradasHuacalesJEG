using EntradasHuacalesJEG.DAL;
using EntradasHuacalesJEG.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EntradasHuacalesJEG.Services
{
    public class TiposHuacalesService(IDbContextFactory<Contexto> DbFactory)
    {
        public async Task<bool> Existe(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.TiposHuacales.AnyAsync(t => t.TipoId == id);
        }

        public async Task<bool> Insertar(TiposHuacales tipo)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            contexto.TiposHuacales.Add(tipo);

            return await contexto.SaveChangesAsync() > 0;
        }

        public async Task<bool> Modificar(TiposHuacales tipo)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            var entity = await contexto.TiposHuacales.FirstOrDefaultAsync(t => t.TipoId == tipo.TipoId);
            if (entity is null)
            {
                return false;
            }
            contexto.Entry(entity).CurrentValues.SetValues(tipo);
            return await contexto.SaveChangesAsync() > 0;
        }

        public async Task<TiposHuacales?> Buscar(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.TiposHuacales.FirstOrDefaultAsync(t => t.TipoId == id);
        }

        public async Task<bool> Guardar(TiposHuacales tipo)
        {
            if (!await Existe(tipo.TipoId))
            {
                return await Insertar(tipo);
            }
            else
            {
                return await Modificar(tipo);
            }
        }

        public async Task<List<TiposHuacales>> Listar(Expression<Func<TiposHuacales, bool>> criterio)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            return await contexto.TiposHuacales.Where(criterio).AsNoTracking().ToListAsync();
        }
        public async Task<bool> Eliminar(int id)
        {
            await using var contexto = await DbFactory.CreateDbContextAsync();

            var entidad = await contexto.TiposHuacales.FirstOrDefaultAsync(t => t.TipoId == id);
            if (entidad is null)
            {
                return false;
            }

            contexto.TiposHuacales.Remove(entidad);
            return await contexto.SaveChangesAsync() > 0;
        }
    }
}
