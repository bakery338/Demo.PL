using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BL.Repositery
{
    public interface IGenaricRepositery<TEntity> where TEntity : class
    {
        //Get All
        public Task<IEnumerable<TEntity>> GetAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            int? page = null,
            int pageSize = 10,
            bool noTrack = false,
            List<Expression<Func<TEntity, object>>>? includeproperties = null);

        //Get by Id
        public Task<TEntity> GetById(
            Expression<Func<TEntity,bool>>? filter=null,
            bool notrack=false,
            List<Expression<Func<TEntity, object>>>?[] includeproperties = null);

        //creat 

        public void Create(TEntity entity);
        public void Update(TEntity entity);
        public void Delete(TEntity entity);


    }
}
