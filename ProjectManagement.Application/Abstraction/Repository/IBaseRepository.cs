using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ProjectManagement.Application.Abstraction.Repository
{
    public interface IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        #region asyncversion
        Task<int> AddAsync( TEntity model );
        Task<int> UpdateAsync( TEntity model );
        Task<int> DeleteAsync( TEntity model );
        Task<int> DeleteByIdAsync( Guid id );
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync( Guid id );
        Task<IEnumerable<TEntity>> FindByAsync( Expression<Func<TEntity, bool>> expression );
        Task<IEnumerable<TModel>> SqlQuery<TModel>( FormattableString query ) where TModel : class;
        Task<TModel?> FirstOrDefaultAsync<TModel>( FormattableString query ) where TModel : class;
        //Task<TModel?> FirstOrDefaultAsync<TModel>( Expression<Func<TModel, bool>> expression ) where TModel : class;
        Task<TEntity?> FirstOrDefaultAsync( Expression<Func<TEntity, bool>> expression );
        Task<TModel?> LastOrDefaultAsync<TModel>( FormattableString query ) where TModel : class;
        //Task<TModel?> LastOrDefaultAsync<TModel>( Expression<Func<TModel, bool>> expression ) where TModel : class;
        Task<TEntity?> LastOrDefaultAsync( Expression<Func<TEntity, bool>> expression );
        Task<int> ExecuteSqlAsync( FormattableString query );
        Task<bool> ExistsAsync( Expression<Func<TEntity, bool>> expression );
        #endregion

        #region nonasync
        //Task<int> Add()
        #endregion
    }
}
