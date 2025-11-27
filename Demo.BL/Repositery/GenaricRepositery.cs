using Demo.DAL.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Repositery
{
    public class GenaricRepositery<TEntity> : IGenaricRepositery<TEntity> where TEntity : class
    {
      
        private readonly ApplicationContext _context;

        public GenaricRepositery(ApplicationContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TEntity>> GetAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            int? page = null,
            int pageSize = 10,
            bool noTrack = false,
            List<Expression<Func<TEntity, object>>>? includeproperties=null)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            if(filter != null)
            {
                query = query.Where(filter);
            }
            if (page.HasValue && page> 0)
            {
                query = query.Skip((page.Value-1)*pageSize).Take(pageSize);
            }
            if (noTrack)
            {
                query= query.AsNoTracking();
            }
            if (includeproperties != null) 
            {
              foreach(var property in includeproperties)
                {
                    query=query.Include(property);
                }
            }

            return await query.ToListAsync();
        }
        //=============================

        public async Task<TEntity> GetById(Expression<Func<TEntity, bool>>? filter = null,
            bool notrack = false,
            List<Expression<Func<TEntity, object>>>?[] includeproperties = null)

        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (includeproperties != null)
            {
                foreach (var incloudproperty in includeproperties)
                {
                    query = query.Include(incloudproperty.ToString());
                }
            }
            if (notrack)
            {
                query = query.AsNoTracking();
            }
            return await query.FirstOrDefaultAsync();
        }
        //=======================
        //public async Task<TEntity> GetById(Expression<Func<TEntity,
        //    bool>>? filter = null,
        //    bool notrack = false,
        //    params Expression<Func<TEntity, object>>?[] inculdproperties)
        //{
        //    IQueryable<TEntity> query= _context.Set<TEntity>();
        //    if (filter !=null)
        //    {
        //        query = query.Where(filter);
        //    }
        //    if (inculdproperties !=null)
        //    {
        //        foreach (var incloudproperty in inculdproperties)
        //        {
        //            query = query.Include(incloudproperty);
        //        }
        //    }
        //    if (notrack)
        //    {
        //        query = query.AsNoTracking();
        //    }
        //    return await query.FirstOrDefaultAsync();
        //}
        ////==========================
        public void Create(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
            _context.SaveChanges();
        }
        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            _context.SaveChanges();
        }
      

        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
            _context.SaveChanges();
        }

        
    }
}
