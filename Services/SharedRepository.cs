using FarmStar.Data;
using HolixCMSDynamic.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Audit360Pro.Services.Implements
{
    public class SharedRepository<TEntity> : ISharedRepository<TEntity> where TEntity : class
    {
        private readonly ApplicationDbContext _context;

        public SharedRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private DbSet<TEntity> DbSet => _context.Set<TEntity>();


        // ===================== CREATE =======================
        public async Task CreateAsync(TEntity entity)
        {
            await DbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }


        // ===================== UPDATE =======================
        public async Task UpdateAsync(TEntity entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }


        // ===================== DELETE =======================
        public async Task DeleteAsync(int id)
        {
            var entity = await DbSet.FindAsync(id);
            if (entity == null)
                return;

            DbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }


        // ===================== FIND BY =======================
        public async Task<TEntity?> FindByAsync(
            Expression<Func<TEntity, bool>> predicate, // Category != "Farm"
            params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = DbSet;

            // handle includes
            if(includes != null)
            {
                if (includes.Any())
                {
                    foreach (var include in includes) // 4 tables
                    {
                        query = query.Include(include);
                    }
                }
            }

            return await query.FirstOrDefaultAsync(predicate);
        }


        // ===================== LIST (Filters + Order + Projection) =======================
        public async Task<IEnumerable<TResult>> ListAsync<TResult>(
            IEnumerable<Expression<Func<TEntity, bool>>>? filters = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            //Expression<Func<TEntity, TResult>>? selector = null,
            params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = DbSet.AsQueryable();

            if(includes != null)
            {
                // includes
                if (includes.Any())
                {
                    foreach (var include in includes) // List of include
                    {
                        query = query.Include(include);
                    }
                }
            }


            // filters
            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    query = query.Where(filter);
                }
            }

            // ordering
            if (orderBy != null)
            {
                query = orderBy(query);
            }

            //// projection
            //if (selector != null)
            //{
            //    return await query.Select(selector).ToListAsync();
            //}

            // if selector == null → TEntity must equal TResult
            if (typeof(TResult) != typeof(TEntity))
            {
                throw new InvalidOperationException(
                    "selector is required when TResult is not the same as TEntity."
                );
            }

            // Cast from TEntity → TResult
            var list = await query.ToListAsync();
            return list.Cast<TResult>();
        }
    }
}
